namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 设备运行状态，用于描述车间设备当前所处的工作状态。
    /// </summary>
    public enum DeviceState
    {
        /// <summary>运行中。</summary>
        Running,
        /// <summary>待机。</summary>
        Idle,
        /// <summary>故障。</summary>
        Fault,
        /// <summary>离线。</summary>
        Offline, 
    }
    /// <summary>
    /// 报警级别，用于区分提示性报警与严重报警。
    /// </summary>
    public enum AlarmLevel
        {
            /// <summary>警告。</summary>
            Warning,
            /// <summary>严重。</summary>
            Critical,
    }
    /// <summary>
    /// 日志级别，用于区分日志条目的重要程度。
    /// </summary>
    public enum LogLevel
    {
        /// <summary>信息。</summary>
        Info,
        /// <summary>警告。</summary>
        Warning,
        /// <summary>错误。</summary>
        Error,

    }
}