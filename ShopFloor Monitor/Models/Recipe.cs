namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 配方模型，表示一个具体的生产配方，包含配方模型：配方名称、适用设备编号、参数目标设定值字典。
    /// </summary>
    public sealed class Recipe
    {
        /// <summary>配方名称。</summary>
        public string Name { get; init; } = string.Empty;
        /// <summary>该配方所属设备的标识（设备编号）。</summary>
        public string DeviceId { get; init; } = string.Empty;
        /// <summary>配方中各参数的设定值集合，键为参数名称、值为目标设定值；默认为空字典。</summary>
        public Dictionary<string, double> Setpoints { get; init; } = new();
    }
}
