using System;
using System.Collections.Generic;

namespace TaiXuDaLu
{
    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum LogLevel
    {
        Trace = 0,
        Debug = 1,
        Info = 2,
        Warning = 3,
        Error = 4,
        Fatal = 5
    }

    /// <summary>
    /// 日志条目
    /// </summary>
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Category { get; set; }
        public Dictionary<string, object>? Properties { get; set; }
        public Exception? Exception { get; set; }

        public LogEntry() => Timestamp = DateTime.Now;

        public LogEntry(LogLevel level, string message) : this()
        {
            Level = level;
            Message = message;
        }
    }

    /// <summary>
    /// 日志记录器接口
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// 最小日志级别
        /// </summary>
        LogLevel MinimumLevel { get; set; }

        /// <summary>
        /// 记录日志
        /// </summary>
        void Log(LogLevel level, string message);

        /// <summary>
        /// 记录带异常的日志
        /// </summary>
        void Log(LogLevel level, string message, Exception exception);

        /// <summary>
        /// 记录结构化日志
        /// </summary>
        void Log(LogEntry entry);

        void LogTrace(string message);
        void LogDebug(string message);
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message);
        void LogError(string message, Exception exception);
        void LogFatal(string message);
        void LogFatal(string message, Exception exception);

        /// <summary>
        /// 创建带分类的日志记录器
        /// </summary>
        ILogger ForCategory(string category);
    }

    /// <summary>
    /// 日志格式化器接口
    /// </summary>
    public interface ILogFormatter
    {
        string Format(LogEntry entry);
    }

    /// <summary>
    /// 日志输出目标接口
    /// </summary>
    public interface ILogSink : IDisposable
    {
        void Write(LogEntry entry, string formattedMessage);
        void Flush();
    }
}
