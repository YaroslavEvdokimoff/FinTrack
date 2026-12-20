using System;
using System.IO;
using System.Text;

namespace FinTrack.Diagnostics;

public class FileLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileLogger(string filePath = "fintrack_errors.log")
    {
        _writer = new StreamWriter(filePath, append: true, Encoding.UTF8);
    }

    public void LogError(string operationContext, Exception ex)
    {
        if (_disposed) return;

        string logEntry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [{operationContext}] {ex.GetType().Name}: {ex.Message}";
        _writer.WriteLine(logEntry);
        _writer.Flush(); // Сразу сбрасываем буфер на диск, чтобы запись сохранилась при аварийном закрытии
    }

    public void Dispose()
    {
        if (_disposed) return;

        _writer.Dispose();
        _disposed = true;
    }
}
