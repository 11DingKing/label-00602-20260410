using System;
using System.Collections.Generic;
using TaiXuDaLu;

namespace TaiXuDaLu.Tests
{
    /// <summary>
    /// 测试用的日志记录器，用于验证日志调用
    /// </summary>
    public class TestLogger : ILogger
    {
        public List<TestLogEntry> Logs { get; } = new List<TestLogEntry>();
        public LogLevel MinimumLevel { get; set; } = LogLevel.Trace;

        public void Log(LogLevel level, string message)
        {
            if (level < MinimumLevel) return;
            Logs.Add(new TestLogEntry(level, message));
        }

        public void Log(LogLevel level, string message, Exception exception)
        {
            if (level < MinimumLevel) return;
            Logs.Add(new TestLogEntry(level, message) { Exception = exception });
        }

        public void Log(LogEntry entry)
        {
            if (entry.Level < MinimumLevel) return;
            Logs.Add(new TestLogEntry(entry.Level, entry.Message) { Exception = entry.Exception });
        }

        public void LogTrace(string message) => Log(LogLevel.Trace, message);
        public void LogDebug(string message) => Log(LogLevel.Debug, message);
        public void LogInfo(string message) => Log(LogLevel.Info, message);
        public void LogWarning(string message) => Log(LogLevel.Warning, message);
        public void LogError(string message) => Log(LogLevel.Error, message);
        public void LogError(string message, Exception exception) => Log(LogLevel.Error, message, exception);
        public void LogFatal(string message) => Log(LogLevel.Fatal, message);
        public void LogFatal(string message, Exception exception) => Log(LogLevel.Fatal, message, exception);

        public ILogger ForCategory(string category) => this;

        public bool HasLog(LogLevel level, string messageContains)
        {
            return Logs.Exists(log => log.Level == level && log.Message.Contains(messageContains));
        }

        public void Clear() => Logs.Clear();
    }

    public class TestLogEntry
    {
        public LogLevel Level { get; }
        public string Message { get; }
        public DateTime Timestamp { get; }
        public Exception? Exception { get; set; }

        public TestLogEntry(LogLevel level, string message)
        {
            Level = level;
            Message = message;
            Timestamp = DateTime.Now;
        }
    }
}
