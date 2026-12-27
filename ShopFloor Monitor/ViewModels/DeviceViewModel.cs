using ShopFloor_Monitor.Models;
using System.Collections.ObjectModel;

namespace ShopFloor_Monitor.ViewModels
{
    /// <summary>
    /// 设备的视图模型。包装 <see cref="Device"/> 提供的只读档案信息（编号、名称），
    /// 持有设备当前运行状态的副本，并把每个参数定义包装成 <see cref="ParameterViewModel"/> 集合。
    /// </summary>
    public sealed class DeviceViewModel : ViewModelBase
    {
        private readonly Device _device; // 设备档案，构造后不变
        private DeviceState _state;     // 实时状态副本，随模拟数据更新

        public DeviceViewModel(Device device)
        {
            _device = device;
            _state = device.State; // 状态初值取自模型
            // 把每个 ParameterDef 包装成 ParameterViewModel，组成支持变更通知的集合
            Parameters = new ObservableCollection<ParameterViewModel>(
                device.Parameters.Select(p => new ParameterViewModel(p)));
        }

        /// <summary>设备名称（档案信息，只读透传）。</summary>
        public string Name => _device.Name;

        /// <summary>设备编号（档案信息，只读透传）。</summary>
        public string Id => _device.Id;

        /// <summary>
        /// 设备当前运行状态。这里是 ViewModel 持有的状态副本，
        /// 后续更新只改这里，不回写 <see cref="Device.State"/>；
        /// 值变化时由 SetProperty 自动发出通知，界面状态灯绑定它。
        /// </summary>
        public DeviceState State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        /// <summary>
        /// 该设备的参数视图模型集合。只有 get，外部不能整体替换参数表；
        /// 集合本身支持增删元素并通知界面刷新。
        /// </summary>
        public ObservableCollection<ParameterViewModel> Parameters { get; }
    }
}