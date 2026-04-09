using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace TaiXuDaLu.Logging
{
    /// <summary>
    /// 控制台日志输出
    /// </summary>
    public class ConsoleSink : ILogSink
    {
        private readonly object _lock = new();
        private readonly bool _useColors;

        public ConsoleSink(bool useColors = true)
        {
            _useColors = useColors;
        }

        public void Write(LogEntry entry, string formattedMessage)
        {
            lock (_lock)
            {
                if (_useColors)
                {
                    var originalColor = Console.ForegroundColor;
                    Console.ForegroundColor = GetLogColor(entry.Level);
                    Console.WriteLine(formattedMessage);
                    Console.ForegroundColor = originalColor;
                }
                else
                {
                    Console.WriteLine(formattedMessage);
                }
            }
        }

        public void Flush() { }

        public void Dispose() { }

        private static ConsoleColor GetLogColor(LogLevel level) => level switch
        {
            LogLevel.Trace => ConsoleColor.DarkGray,
            LogLevel.Debug => ConsoleColor.Gray,
            LogLevel.Info => ConsoleColor.White,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            LogLevel.Fatal => ConsoleColor.DarkRed,
            _ => ConsoleColor.White
        };
    }

    /// <summary>
    /// 文件日志输出（支持轮转）
    /// </summary>
    public class FileSink : ILogSink
    {
        private readonly string _basePath;
        private readonly long _maxFileSize;
        private readonly int _maxFiles;
        private readonly object _lock = new();
        private StreamWriter? _writer;
        private string _currentFilePath;
        private long _currentFileSize;

        public FileSink(string filePath, long maxFileSize = 10 * 1024 * 1024, int maxFiles = 5)
        {
            _basePath = filePath;
            _maxFileSize = maxFileSize;
            _maxFiles = maxFiles;
            _currentFilePath = filePath;
            _currentFileSize = 0;
            
            InitializeWriter();
        }

        private void InitializeWriter()
        {
            var directory = Path.GetDirectoryName(_basePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(_currentFilePath))
            {
                _currentFileSize = new FileInfo(_currentFilePath).Length;
            }

            _writer = new StreamWriter(_currentFilePath, append: true) { AutoFlush = true };
        }

        public void Write(LogEntry entry, string formattedMessage)
        {
            lock (_lock)
            {
                if (_writer == null) return;

                var messageBytes = System.Text.Encoding.UTF8.GetByteCount(formattedMessage + Environment.NewLine);
                
                if (_currentFileSize + messageBytes > _maxFileSize)
                {
                    RotateFiles();
                }

                _writer.WriteLine(formattedMessage);
                _currentFileSize += messageBytes;
            }
        }

        private void RotateFiles()
        {
            _writer?.Close();
            _writer = null;

            // 删除最旧的文件
            var oldestFile = $"{_basePath}.{_maxFiles}";
            if (File.Exists(oldestFile))
            {
                File.Delete(oldestFile);
            }

            // 重命名现有文件
            for (int i = _maxFiles - 1; i >= 1; i--)
            {
                var source = i == 1 ? _basePath : $"{_basePath}.{i}";
                var dest = $"{_basePath}.{i + 1}";
                if (File.Exists(source))
                {
                    File.Move(source, dest);
                }
            }

            // 创建新文件
            _currentFileSize = 0;
            _writer = new StreamWriter(_basePath, append: false) { AutoFlush = true };
        }

        public void Flush()
        {
            lock (_lock)
            {
                _writer?.Flush();
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _writer?.Dispose();
                _writer = null;
            }
        }
    }

    /// <summary>
    /// 异步文件日志输出
    /// </summary>
    public class AsyncFileSink : ILogSink
    {
        private readonly FileSink _innerSink;
        private readonly BlockingCollection<(LogEntry, string)> _queue;
        private readonly Task _writerTask;
        private readonly CancellationTokenSource _cts;

        public AsyncFileSink(string filePath, long maxFileSize = 10 * 1024 * 1024, int maxFiles = 5)
        {
            _innerSink = new FileSink(filePath, maxFileSize, maxFiles);
            _queue = new BlockingCollection<(LogEntry, string)>(1000);
            _cts = new CancellationTokenSource();
            _writerTask = Task.Run(ProcessQueue);
        }

        public void Write(LogEntry entry, string formattedMessage)
        {
            if (!_queue.IsAddingCompleted)
            {
                _queue.TryAdd((entry, formattedMessage));
            }
        }

        private void ProcessQueue()
        {
            try
            {
                foreach (var (entry, message) in _queue.GetConsumingEnumerable(_cts.Token))
                {
                    _innerSink.Write(entry, message);
                }
            }
            catch (OperationCanceledException) { }
        }

        public void Flush()
        {
            // 等待队列清空
            while (_queue.Count > 0)
            {
                Thread.Sleep(10);
            }
            _innerSink.Flush();
        }

        public void Dispose()
        {
            _queue.CompleteAdding();
            _cts.Cancel();
            try { _writerTask.Wait(TimeSpan.FromSeconds(5)); } catch { }
            _innerSink.Dispose();
            _queue.Dispose();
            _cts.Dispose();
        }
    }
}
