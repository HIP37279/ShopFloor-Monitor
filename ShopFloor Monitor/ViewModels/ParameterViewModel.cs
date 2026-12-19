using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.ViewModels
{
    public sealed class ParameterViewModel:ViewModelBase
    {
        private readonly ParameterDef _def;
        private double _value;
        public ParameterViewModel(ParameterDef def)
        {
            _def = def;

        }
    }
}
