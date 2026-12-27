using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.Services
{
    /// <summary>
    /// 数据模拟服务接口。
    /// 负责提供设备档案列表，并在运行期间持续产生模拟采样数据、通过事件对外发布；
    /// 上层（ViewModel）只依赖本接口，不关心数据是模拟的还是以后接真实设备的。
    /// </summary>
    public interface ISimulationService
    {
        /// <summary>
        /// 当前服务所管理的设备档案列表（只读）。
        /// 主 ViewModel 构造时从这里取设备，包装成设备 ViewModel 供界面绑定。
        /// </summary>
        IReadOnlyList<Device> Devices { get; }

        /// <summary>
        /// 有新采样数据时触发。
        /// 订阅方可在事件参数中拿到本次产生的数据；若服务在后台线程产生数据，
        /// 界面相关的订阅方需自行切回 UI 线程再更新绑定。
        /// </summary>
        event EventHandler<SimulationDataEventArgs>? DataUpdated;

        /// <summary>
        /// 启动模拟：开始按周期产生数据并触发 <see cref="DataUpdated"/>。
        /// 重复调用应保持幂等，不应重复启动。
        /// </summary>
        void Start();

        /// <summary>
        /// 停止模拟：停止产生数据，不再触发 <see cref="DataUpdated"/>。
        /// 未启动时调用应安全无副作用。
        /// </summary>
        void Stop();
    }
}