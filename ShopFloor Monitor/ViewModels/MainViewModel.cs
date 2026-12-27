using ShopFloor_Monitor.Models;
using System.Collections.ObjectModel;

namespace ShopFloor_Monitor.ViewModels
{
    /// <summary>
    /// 主 ViewModel，界面的总入口。
    /// 负责持有设备 ViewModel 集合（左侧列表的数据源）以及当前选中的设备；
    /// 不负责设备数据从哪来、如何采集或是否报警。
    /// </summary>
    public sealed class MainViewModel : ViewModelBase
    {
        private DeviceViewModel? _selectedDevice;

        /// <summary>
        /// 构造主 ViewModel：把调用方给的一组设备档案逐个包装成设备 ViewModel。
        /// </summary>
        public MainViewModel(IEnumerable<Device> devices)
        {
            Devices = new ObservableCollection<DeviceViewModel>(
                devices.Select(d => new DeviceViewModel(d)));
        }

        /// <summary>
        /// 设备列表（左侧列表绑定此集合），整张列表不能被替换，但内容可观察变化。
        /// </summary>
        public ObservableCollection<DeviceViewModel> Devices { get; }

        /// <summary>
        /// 当前选中的设备；为 null 表示尚未选择任何设备。
        /// 会随用户点选变化，故通过 SetProperty 发出变更通知。
        /// </summary>
        public DeviceViewModel? SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }
    }
}