using ShopFloor_Monitor.Models;

namespace ShopFloor_Monitor.ViewModels
{
    /// <summary>
    /// 单个参数的视图模型。包装 <see cref="ParameterDef"/> 提供的只读元数据
    /// （名称、单位、上下限、小数位数），维护当前值 <see cref="Value"/>，
    /// 并对外暴露实时计算得到的超限状态 <see cref="IsOutOfRange"/>。
    /// </summary>
    public sealed class ParameterViewModel : ViewModelBase
    {
        private readonly ParameterDef _def;
        private double _value;

        public ParameterViewModel(ParameterDef def)
        {
            _def = def;
        }

        // 五个只读透传属性
        public string Name => _def.Name;
        public string Unit => _def.Unit;
        public double LowerLimit => _def.LowerLimit;
        public double UpperLimit => _def.UpperLimit;
        public int Decimals => _def.Decimals;

        public double Value
        {
            get => _value;
            set
            {
                if (SetProperty(ref _value, value))
                {
                    // SetProperty 只通知了 Value；IsOutOfRange 是从 Value 算出来的，要手动补发
                    OnPropertyChanged(nameof(IsOutOfRange));
                }
            }
        }

        /// <summary>
        /// 当前值是否超出 [LowerLimit, UpperLimit] 范围；边界值视为正常。
        /// </summary>
        public bool IsOutOfRange => _value < LowerLimit || _value > UpperLimit;
    }
}