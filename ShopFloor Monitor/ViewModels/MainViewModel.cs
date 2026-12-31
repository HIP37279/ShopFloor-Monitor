using ShopFloor_Monitor.Models;
using System.Collections.ObjectModel;
using ShopFloor_Monitor.Services;
using System.Threading;
using System.Linq;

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
        private readonly SynchronizationContext _uiContext;

        /// <summary>
        /// 构造主 ViewModel：接收模拟服务，加载设备并订阅数据更新
        /// </summary>
        public MainViewModel(ISimulationService service)
        {
            // ① 抓取UI线程的同步上下文（邮箱），存到我们刚才写的 _uiContext
            _uiContext = SynchronizationContext.Current
                ?? throw new InvalidOperationException("MainViewModel 必须在 UI 线程上构造");

            // ② 从模拟服务里面拿到设备清单，包装成DeviceViewModel
            Devices = new ObservableCollection<DeviceViewModel>(
                service.Devices.Select(d => new DeviceViewModel(d)));

            // ③ 订阅服务的数据更新事件，服务出新数据就调用 OnDataUpdated
            service.DataUpdated += OnDataUpdated;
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
        private void OnDataUpdated(object? sender, SimulationDataEventArgs e)
        {
            _uiContext.Post(_ => ApplyData(e), null);
        }

        private void ApplyData(SimulationDataEventArgs data)   // 这个方法在 UI 线程上运行
        {
            // 处理数据更新逻辑
            foreach (var s in data.Samples)
            {
                var dev = Devices.FirstOrDefault(d => d.Id == s.DeviceId);
                if (dev is null) continue;

                var p = dev.Parameters.FirstOrDefault(x => x.Name == s.ParameterName);
                if (p is null) continue;

                p.Value = s.Value;

            }
            foreach (var kv in data.States)
            {
                var dev = Devices.FirstOrDefault(d => d.Id == kv.Key);
                if (dev is not null)
                {
                    dev.State = kv.Value;
                }
            }

        }
    }
}