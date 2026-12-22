using ShopFloor_Monitor.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
namespace ShopFloor_Monitor.ViewModels
{
    public sealed class DeviceViewModel : ViewModelBase
    { 
        private readonly Device _device;
        private DeviceState _state;
        public DeviceViewModel(Device device)
        {
            _device = device;
            _state = device.State;
            Parameters = new ObservableCollection<ParameterViewModel>(device.Parameters.Select(p => new ParameterViewModel(p)));

        }
    }
}
