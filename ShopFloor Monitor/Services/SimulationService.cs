using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 模拟数据服务：持有模拟车间的一组设备档案，并记录每个参数的当前值、每台设备的当前状态。
    /// 本步骤只完成状态字段与初始化；事件发布、启停与数值生成在后续步骤补充。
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
        private readonly Random _random = new();
        private long _tickCount;
    }
}