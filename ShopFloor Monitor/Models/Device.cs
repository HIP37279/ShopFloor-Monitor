namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 设备模型，表示一台受监控的车间设备，包含设备标识、名称、当前运行状态及该设备所具备的参数定义集合。
    /// </summary>
    public sealed class Device
    {
        /// <summary>设备名称。</summary>
        public string Name { get; init; } = string.Empty;
        /// <summary>设备唯一标识（编号）。</summary>
        public string Id { get; init; } = string.Empty;
        /// <summary>设备当前运行状态，默认值为 <see cref="DeviceState.Idle"/>（空闲）。</summary>
        public DeviceState State { get; init; } = DeviceState.Idle;
        /// <summary>该设备对应的参数定义集合，用于描述可采集/显示的参数；默认为空集合。</summary>
        public IReadOnlyList<ParameterDef> Parameters { get; init; } = Array.Empty<ParameterDef>();
    }
}
