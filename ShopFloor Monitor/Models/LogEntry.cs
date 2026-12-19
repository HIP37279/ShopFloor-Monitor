namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 日志条目模型，表示一条运行日志记录，包含时间戳、日志消息内容与日志级别。
    /// </summary>
    public sealed class LogEntry
    {
        /// <summary>日志产生的时间，默认为当前时间（DateTime.Now）。</summary>
        public DateTime Timestamp { get; init; }= DateTime.Now;
        /// <summary>日志的具体内容文本。</summary>
        public string Message { get; init; } = string.Empty;
        /// <summary>日志级别，默认为 LogLevel.Info（即 "Info"）。</summary>
        public LogLevel Level { get; init; } = LogLevel.Info;
    }
}
