namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 一条参数采样记录（不可变）。
    /// 表示某一时刻、某台设备的某个参数采集到的一个数值，是数据链路中传递的最小数据单元。
    /// </summary>
    public sealed class ParameterSample
    {
        /// <summary>
        /// 设备标识（对应 <see cref="Device.Id"/>），用于区分采样属于哪台设备。
        /// </summary>
        public string DeviceId { get; init; } = string.Empty;

        /// <summary>
        /// 参数名（对应参数定义中的名称），用于区分同台设备下的不同参数。
        /// </summary>
        public string ParameterName { get; init; } = string.Empty;

        /// <summary>
        /// 采样值。
        /// </summary>
        public double Value { get; init; }

        /// <summary>
        /// 采样时间戳；未显式传入时默认取对象创建时刻的 <see cref="DateTime.Now"/>。
        /// </summary>
        public DateTime Timestamp { get; init; } = DateTime.Now;
    }
}