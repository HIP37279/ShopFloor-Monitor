namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 参数定义模型（元数据），用于描述单个监控参数的基本属性：
    /// 名称、单位、上下限与显示小数位数。
    /// </summary>
    public sealed class ParameterDef
    {
        /// <summary>参数名称。</summary>
        public string Name { get; init; }=string.Empty;
        /// <summary>参数使用的计量单位。</summary>
        public string Unit { get; init; }= string.Empty;
        /// <summary>参数下限值，用于判断参数是否低于允许范围。</summary>
        public double LowerLimit { get; init; }
        /// <summary>参数上限值，用于判断参数是否超出允许范围。</summary>
        public double UpperLimit { get; init; }
        /// <summary>参数显示时保留的小数位数。</summary>
        public int Decimals { get; init; }
    }
}
