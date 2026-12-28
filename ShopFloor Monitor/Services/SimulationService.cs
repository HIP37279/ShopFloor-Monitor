using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 模拟数据服务：车间数据源，按“正弦波 + 小噪声”逐帧生成各设备参数值与状态，并定时广播。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 设备档案在构造时取自 <see cref="SimulationCatalog.CreateDevices"/>，内部不写死任何设备字面量。
    /// </para>
    /// <para>
    /// <c>_values</c>/<c>_states</c> 是服务自己记住的模拟状态，与 ViewModel 中“界面该显示什么”是两份记录，
    /// 通过 <see cref="DataUpdated"/> 事件同步，不要混用。
    /// </para>
    /// <para>
    /// 不依赖任何界面类型（无 WPF/Dispatcher 引用）；<see cref="Start"/> 后每 500ms 在定时器的线程池线程上
    /// 生成并广播一帧数据，线程调度由订阅方负责。
    /// </para>
    /// </remarks>
    public sealed class SimulationService : ISimulationService
    {
        /// <summary>
        /// 驱动采样的计时器；为 null 表示当前未启动。
        /// </summary>
        /// <remarks>
        /// 用类型全名 <c>System.Timers.Timer</c>，避免与 <c>System.Threading.Timer</c> 产生“引用不明确”。
        /// </remarks>
        private System.Timers.Timer? _timer;

        /// <summary>设备档案列表，构造后只读。</summary>
        private readonly IReadOnlyList<Device> _devices;

        /// <summary>每个参数当前的模拟值，键为 (设备编号, 参数名)。</summary>
        /// <remarks>
        /// 参数名在不同设备间会重复（如两台 CNC 都有“主轴温度”），必须把设备编号一起组成复合键，
        /// 否则会互相覆盖。构造时初始化为量程中点，之后每帧由 <see cref="GenerateSnapshot"/> 写回。
        /// </remarks>
        private readonly Dictionary<(string DeviceId, string ParameterName), double> _values = new();

        /// <summary>每台设备当前的状态，键为 <see cref="Device.Id"/>。</summary>
        /// <remarks>每帧按“本轮是否有任一参数超限”推演为 <see cref="DeviceState.Fault"/> 或 <see cref="DeviceState.Running"/>。</remarks>
        private readonly Dictionary<string, DeviceState> _states = new();

        /// <summary>全服务共用的随机数发生器，用于叠加小噪声。</summary>
        /// <remarks>只创建一次，避免每轮 <c>new Random()</c> 因相近时间种子生成重复序列。</remarks>
        private readonly Random _random = new();

        /// <summary>轮次计数，用于推进正弦相位（<c>_tickCount * 0.12</c>），每生成完一帧自增。</summary>
        /// <remarks>用 <c>long</c> 防止长时间运行溢出；第一帧从 0 开始。</remarks>
        private long _tickCount;

        /// <summary>
        /// 构造服务：取设备档案，初始化各设备状态与各参数当前值。
        /// </summary>
        /// <remarks>
        /// 状态取档案中的 <see cref="Device.State"/>；各参数取量程中点 <c>(LowerLimit + UpperLimit) / 2.0</c>，
        /// 保证启动时全部落在正常范围内（用 <c>2.0</c> 而非 <c>2</c>，避免整数截断）。
        /// </remarks>
        public SimulationService()
        {
            _devices = SimulationCatalog.CreateDevices();

            foreach (var device in _devices)
            {
                _states[device.Id] = device.State;

                foreach (var p in device.Parameters)
                {
                    _values[(device.Id, p.Name)] = (p.LowerLimit + p.UpperLimit) / 2.0;
                }
            }
        }

        /// <summary>对外只读的设备档案列表。</summary>
        public IReadOnlyList<Device> Devices => _devices;

        /// <summary>
        /// 每生成一帧模拟数据时触发。
        /// </summary>
        /// <remarks>
        /// 在定时器的线程池线程上触发（非 UI 线程），订阅方更新界面绑定前需自行切回 UI 线程。
        /// 可空表示此时可能还没有订阅者，用 <c>?.Invoke</c> 安全调用。
        /// </remarks>
        public event EventHandler<SimulationDataEventArgs>? DataUpdated;

        /// <summary>
        /// 启动定时采样：每 500ms 生成一帧数据并触发 <see cref="DataUpdated"/>。
        /// </summary>
        /// <remarks>
        /// 幂等：已在运行（<c>_timer != null</c>）时直接返回，不重复创建计时器。
        /// </remarks>
        public void Start()
        {
            if (_timer != null)
            {
                return;
            }

            _timer = new System.Timers.Timer(500);
            _timer.AutoReset = true;
            _timer.Elapsed += OnTimerElapsed;
            _timer.Start();
        }

        /// <summary>
        /// 停止定时采样并释放计时器资源。
        /// </summary>
        /// <remarks>
        /// 未启动时调用安全无副作用；停止后可再次调用 <see cref="Start"/> 重新开始。
        /// </remarks>
        public void Stop()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Stop();
            _timer.Elapsed -= OnTimerElapsed;
            _timer.Dispose();
            _timer = null;
        }

        /// <summary>
        /// 生成一帧模拟数据，并同步更新内部的当前值与状态记录。
        /// </summary>
        /// <remarks>
        /// <para>
        /// 数值模型：<c>量程中点 + 半量程 × 1.10 × sin(相位) + 小噪声</c>。
        /// 振幅放大到 1.10 倍使波峰波谷略冲出上下限，持续运行后必然出现超限、触发报警；
        /// 相位 <c>_tickCount * 0.12 + deviceIndex * 0.7 + parameterIndex * 0.5</c> 让波形平滑推进，
        /// 并错开各设备/参数的起始相位；噪声为 <c>(NextDouble() - 0.5) * 0.06 * halfRange</c>，
        /// 抖动不超过半量程的 ±3%。
        /// </para>
        /// <para>
        /// 每个值依次经过：按 <see cref="ParameterDef.Decimals"/> 取整、负值截到 0、写回 <c>_values</c>、装入采样；
        /// 超限判断用严格大于/小于，等于边界算正常，与 <c>ParameterViewModel.IsOutOfRange</c> 一致。
        /// </para>
        /// <para>
        /// 设备状态：本轮任一参数超限记为 <see cref="DeviceState.Fault"/>，否则回到 <see cref="DeviceState.Running"/>。
        /// 一帧内所有采样共用同一个时间戳；循环结束后才自增 <c>_tickCount</c>。
        /// </para>
        /// </remarks>
        /// <returns>本帧全部采样（3 台设备 × 3 个参数）与每台设备的当前状态。</returns>
        private SimulationDataEventArgs GenerateSnapshot()
        {
            DateTime now = DateTime.Now;
            var samples = new List<ParameterSample>();
            var states = new Dictionary<string, DeviceState>();

            // 带序号的 for 循环：序号参与相位计算，错开起始相位。
            for (int deviceIndex = 0; deviceIndex < _devices.Count; deviceIndex++)
            {
                Device device = _devices[deviceIndex];
                bool anyOutOfRange = false;

                for (int parameterIndex = 0; parameterIndex < device.Parameters.Count; parameterIndex++)
                {
                    ParameterDef p = device.Parameters[parameterIndex];

                    double center = (p.LowerLimit + p.UpperLimit) / 2.0;
                    double halfRange = (p.UpperLimit - p.LowerLimit) / 2.0;
                    double phase = _tickCount * 0.12 + deviceIndex * 0.7 + parameterIndex * 0.5;
                    double noise = (_random.NextDouble() - 0.5) * 0.06 * halfRange;
                    // 振幅放大 1.10 倍，让波峰波谷略冲出上下限以制造超限。
                    double value = center + halfRange * 1.10 * Math.Sin(phase) + noise;

                    value = Math.Round(value, p.Decimals);
                    // 下限为 0 的参数在谷底可能出现负数，物理上没有意义，统一截断为 0。
                    if (value < 0)
                    {
                        value = 0;
                    }

                    _values[(device.Id, p.Name)] = value;

                    samples.Add(new ParameterSample
                    {
                        DeviceId = device.Id,
                        ParameterName = p.Name,
                        Value = value,
                        Timestamp = now
                    });

                    // 严格大于/小于才算超限，等于边界算正常（与 ParameterViewModel.IsOutOfRange 一致）。
                    if (value < p.LowerLimit || value > p.UpperLimit)
                    {
                        anyOutOfRange = true;
                    }
                }

                // 状态推演：任一参数超限 → Fault，否则回到 Running。
                DeviceState state = anyOutOfRange ? DeviceState.Fault : DeviceState.Running;
                _states[device.Id] = state;
                states[device.Id] = state;
            }

            // 一帧生成完才推进时间轴，下一帧的相位随之前进。
            _tickCount++;
            return new SimulationDataEventArgs { Samples = samples, States = states };
        }

        /// <summary>
        /// 定时器回调：生成一帧数据并广播 <see cref="DataUpdated"/>。
        /// </summary>
        /// <remarks>
        /// 运行在定时器的线程池线程上，只负责“算一帧 → 广播”，不认识任何 ViewModel；
        /// 订阅方自行切回 UI 线程后再更新界面。
        /// </remarks>
        private void OnTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            var args = GenerateSnapshot();
            DataUpdated?.Invoke(this, args);
        }
    }
}