using System;
using System.Collections.Generic;
using TaiXuDaLu.Logging;

namespace TaiXuDaLu
{
    /// <summary>
    /// 增强版日志记录器实现
    /// 支持多输出目标、日志级别过滤、结构化日志
    /// </summary>
    public class ConsoleLogger : ILogger, IDisposable
    {
        private readonly List<ILogSink> _sinks = new();
        private readonly ILogFormatter _formatter;
        private readonly string? _category;
        private bool _disposed;

        public LogLevel MinimumLevel { get; set; } = LogLevel.Debug;

        /// <summary>
        /// 创建默认日志记录器（控制台 + 文件）
        /// </summary>
        public ConsoleLogger(string logFilePath = "game.log", bool enableFileLogging = true)
            : this(new DefaultLogFormatter(), null)
        {
            _sinks.Add(new ConsoleSink(useColors: true));
            
            if (enableFileLogging)
            {
                _sinks.Add(new FileSink(logFilePath));
            }
        }

        /// <summary>
        /// 创建自定义日志记录器
        /// </summary>
        public ConsoleLogger(ILogFormatter formatter, string? category)
        {
            _formatter = formatter ?? new DefaultLogFormatter();
            _category = category;
        }

        /// <summary>
        /// 创建带分类的子日志记录器
        /// </summary>
        private ConsoleLogger(ConsoleLogger parent, string category)
        {
            _formatter = parent._formatter;
            _category = category;
            _sinks = parent._sinks; // 共享输出目标
            MinimumLevel = parent.MinimumLevel;
        }

        /// <summary>
        /// 添加日志输出目标
        /// </summary>
        public ConsoleLogger AddSink(ILogSink sink)
        {
            _sinks.Add(sink);
            return this;
        }

        public void Log(LogLevel level, string message)
        {
            if (level < MinimumLevel) return;
            
            var entry = new LogEntry(level, message) { Category = _category };
            WriteEntry(entry);
        }

        public void Log(LogLevel level, string message, Exception exception)
        {
            if (level < MinimumLevel) return;
            
            var entry = new LogEntry(level, message)
            {
                Category = _category,
                Exception = exception
            };
            WriteEntry(entry);
        }

        public void Log(LogEntry entry)
        {
            if (entry.Level < MinimumLevel) return;
            
            if (string.IsNullOrEmpty(entry.Category))
            {
                entry.Category = _category;
            }
            WriteEntry(entry);
        }

        /// <summary>
        /// 记录带属性的结构化日志
        /// </summary>
        public void LogWithProperties(LogLevel level, string message, Dictionary<string, object> properties)
        {
            if (level < MinimumLevel) return;
            
            var entry = new LogEntry(level, message)
            {
                Category = _category,
                Properties = properties
            };
            WriteEntry(entry);
        }

        private void WriteEntry(LogEntry entry)
        {
            var formatted = _formatter.Format(entry);
            foreach (var sink in _sinks)
            {
                try
                {
                    sink.Write(entry, formatted);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"日志写入失败: {ex.Message}");
                }
            }
        }

        public void LogTrace(string message) => Log(LogLevel.Trace, message);
        public void LogDebug(string message) => Log(LogLevel.Debug, message);
        public void LogInfo(string message) => Log(LogLevel.Info, message);
        public void LogWarning(string message) => Log(LogLevel.Warning, message);
        public void LogError(string message) => Log(LogLevel.Error, message);
        public void LogError(string message, Exception exception) => Log(LogLevel.Error, message, exception);
        public void LogFatal(string message) => Log(LogLevel.Fatal, message);
        public void LogFatal(string message, Exception exception) => Log(LogLevel.Fatal, message, exception);

        public ILogger ForCategory(string category)
        {
            return new ConsoleLogger(this, category);
        }

        /// <summary>
        /// 刷新所有日志缓冲区
        /// </summary>
        public void Flush()
        {
            foreach (var sink in _sinks)
            {
                sink.Flush();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (var sink in _sinks)
            {
                sink.Dispose();
            }
            _sinks.Clear();
        }
    }

    /// <summary>
    /// 日志记录器构建器
    /// </summary>
    public class LoggerBuilder
    {
        private readonly List<ILogSink> _sinks = new();
        private ILogFormatter _formatter = new DefaultLogFormatter();
        private LogLevel _minimumLevel = LogLevel.Debug;

        public LoggerBuilder WithMinimumLevel(LogLevel level)
        {
            _minimumLevel = level;
            return this;
        }

        public LoggerBuilder WithFormatter(ILogFormatter formatter)
        {
            _formatter = formatter;
            return this;
        }

        public LoggerBuilder AddConsole(bool useColors = true)
        {
            _sinks.Add(new ConsoleSink(useColors));
            return this;
        }

        public LoggerBuilder AddFile(string path, long maxSize = 10 * 1024 * 1024, int maxFiles = 5)
        {
            _sinks.Add(new FileSink(path, maxSize, maxFiles));
            return this;
        }

        public LoggerBuilder AddAsyncFile(string path, long maxSize = 10 * 1024 * 1024, int maxFiles = 5)
        {
            _sinks.Add(new AsyncFileSink(path, maxSize, maxFiles));
            return this;
        }

        public LoggerBuilder AddSink(ILogSink sink)
        {
            _sinks.Add(sink);
            return this;
        }

        public ConsoleLogger Build()
        {
            var logger = new ConsoleLogger(_formatter, null)
            {
                MinimumLevel = _minimumLevel
            };

            foreach (var sink in _sinks)
            {
                logger.AddSink(sink);
            }

            return logger;
        }
    }
}
