using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 模拟数据服务：持有模拟车间的一组设备档案，并记录每个参数的当前值、每台设备的当前状态。
    /// 本步骤包含状态字段、构造初始化与单轮数据生成；事件发布、启停与定时驱动在后续步骤补充。
    /// </summary>
    public sealed class SimulationService
    {
        /// <summary>这个服务管理的设备档案（构造时从模拟场景取一次）。</summary>
        private readonly IReadOnlyList<Device> _devices;

        /// <summary>
        /// 每个参数当前的模拟值。
        /// 键为 (设备编号, 参数名)：参数名在不同设备间会重复（例如两台 CNC 都有“主轴温度”），
        /// 单用参数名作键会互相覆盖，因此必须把设备编号一起组成复合键。
        /// </summary>
        private readonly Dictionary<(string DeviceId, string ParameterName), double> _values = new();

        /// <summary>每台设备当前的状态，键为设备 Id。</summary>
        private readonly Dictionary<string, DeviceState> _states = new();

        /// <summary>
        /// 全服务共用的随机数发生器，给模拟值叠加小噪声。
        /// 只创建一次并反复使用：若每轮都 new Random()，相近的时间种子可能导致随机数一轮轮重复。
        /// </summary>
        private readonly Random _random = new();

        /// <summary>
        /// 轮次计数（时间轴），从 0 开始，每生成完一轮自增 1。
        /// 用于推进正弦相位，使波形连续变化。
        /// </summary>
        private long _tickCount;

        /// <summary>
        /// 从模拟场景档案取设备，并初始化各设备状态与各参数当前值。
        /// 参数初始值取上下限中点，保证启动时都在正常范围内，避免默认 0 对下限大于 0 的参数误报超限。
        /// </summary>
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

        /// <summary>对外只读的设备档案列表，对应服务“管哪些设备”。</summary>
        public IReadOnlyList<Device> Devices => _devices;

        /// <summary>
        /// 生成一轮（一帧）模拟数据，并同步更新服务内部的当前值与状态记录。
        /// 数值是“正弦波 + 小噪声”的模拟信号：以量程中点为基准，振幅取半个量程的 1.10 倍，
        /// 因此波峰波谷会略微冲出上下限，持续运行后必然出现超限、触发报警；
        /// 相位由 _tickCount 推进，并按设备序号、参数序号错开起始相位，避免所有参数齐刷刷同步涨跌。
        /// 某台设备本轮只要有任一参数超出上下限（严格大于/小于，等于边界算正常），状态记为 Fault，否则为 Running。
        /// </summary>
        /// <returns>本轮全部采样（3 台设备 × 3 个参数 = 9 条）以及每台设备的当前状态。</returns>
        private SimulationDataEventArgs GenerateSnapshot()
        {
            DateTime now = DateTime.Now;
            var samples = new List<ParameterSample>();
            var states = new Dictionary<string, DeviceState>();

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
                    double value = center + halfRange * 1.10 * Math.Sin(phase) + noise;

                    value = Math.Round(value, p.Decimals);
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

                    if (value < p.LowerLimit || value > p.UpperLimit)
                    {
                        anyOutOfRange = true;
                    }
                }

                DeviceState state = anyOutOfRange ? DeviceState.Fault : DeviceState.Running;
                _states[device.Id] = state;
                states[device.Id] = state;
            }

            _tickCount++;
            return new SimulationDataEventArgs { Samples = samples, States = states };
        }
    }
}