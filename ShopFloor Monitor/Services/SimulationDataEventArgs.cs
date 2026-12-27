using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 模拟服务每次推送数据时携带的事件参数（不可变）。
    /// 表示"这一批"产生的数据：若干条参数采样 + 各设备的当前状态；
    /// 由 <see cref="ISimulationService.DataUpdated"/> 发布，订阅方只读使用，不应修改其中内容。
    /// </summary>
    public sealed class SimulationDataEventArgs : EventArgs
    {
        /// <summary>
        /// 本次产生的参数采样集合；每个元素是某台设备某个参数在这一刻的一个值。
        /// 默认是空数组（本次无采样时也能安全遍历）；创建后集合可被替换为其他实例（对象初始化器），但属性本身不能再改。
        /// </summary>
        public IReadOnlyList<ParameterSample> Samples { get; init; } = Array.Empty<ParameterSample>();

        /// <summary>
        /// 本次各设备的当前状态，键为设备标识（对应 <see cref="Device.Id"/>），值为设备状态。
        /// 默认是空字典，表示本次没有状态更新；通过只读接口暴露，订阅方不应尝试修改。
        /// </summary>
        public IReadOnlyDictionary<string, DeviceState> States { get; init; } = new Dictionary<string, DeviceState>();
    }
}