using System;
using System.Text;

namespace TaiXuDaLu.Logging
{
    /// <summary>
    /// 默认日志格式化器
    /// </summary>
    public class DefaultLogFormatter : ILogFormatter
    {
        public string Format(LogEntry entry)
        {
            var sb = new StringBuilder();
            sb.Append($"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] ");
            sb.Append($"[{entry.Level,-7}] ");
            
            if (!string.IsNullOrEmpty(entry.Category))
            {
                sb.Append($"[{entry.Category}] ");
            }
            
            sb.Append(entry.Message);

            if (entry.Properties != null && entry.Properties.Count > 0)
            {
                sb.Append(" {");
                var first = true;
                foreach (var prop in entry.Properties)
                {
                    if (!first) sb.Append(", ");
                    sb.Append($"{prop.Key}={prop.Value}");
                    first = false;
                }
                sb.Append('}');
            }

            if (entry.Exception != null)
            {
                sb.AppendLine();
                sb.Append($"  Exception: {entry.Exception.GetType().Name}: {entry.Exception.Message}");
                if (entry.Exception.StackTrace != null)
                {
                    sb.AppendLine();
                    sb.Append($"  StackTrace: {entry.Exception.StackTrace}");
                }
            }

            return sb.ToString();
        }
    }

    /// <summary>
    /// JSON 日志格式化器
    /// </summary>
    public class JsonLogFormatter : ILogFormatter
    {
        public string Format(LogEntry entry)
        {
            var sb = new StringBuilder();
            sb.Append('{');
            sb.Append($"\"timestamp\":\"{entry.Timestamp:O}\",");
            sb.Append($"\"level\":\"{entry.Level}\",");
            
            if (!string.IsNullOrEmpty(entry.Category))
            {
                sb.Append($"\"category\":\"{EscapeJson(entry.Category)}\",");
            }
            
            sb.Append($"\"message\":\"{EscapeJson(entry.Message)}\"");

            if (entry.Properties != null && entry.Properties.Count > 0)
            {
                sb.Append(",\"properties\":{");
                var first = true;
                foreach (var prop in entry.Properties)
                {
                    if (!first) sb.Append(',');
                    sb.Append($"\"{EscapeJson(prop.Key)}\":\"{EscapeJson(prop.Value?.ToString() ?? "null")}\"");
                    first = false;
                }
                sb.Append('}');
            }

            if (entry.Exception != null)
            {
                sb.Append($",\"exception\":{{\"type\":\"{entry.Exception.GetType().Name}\",");
                sb.Append($"\"message\":\"{EscapeJson(entry.Exception.Message)}\"}}");
            }

            sb.Append('}');
            return sb.ToString();
        }

        private static string EscapeJson(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}
