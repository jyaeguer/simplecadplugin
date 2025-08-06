using System;
using System.IO;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Logger alternativo que escribe a archivo para casos donde VS Debug Output no esté disponible
    /// </summary>
    public static class FileLogger
    {
        private static string? _logFilePath = null;
        private static readonly object _lock = new object();

        /// <summary>
        /// Inicializa el logger con un archivo de log específico (por sesión).
        /// </summary>
        public static void Initialize(string logFilePath)
        {
            lock (_lock)
            {
                _logFilePath = logFilePath;
            }
        }

        /// <summary>
        /// Genera un nombre de archivo único para la sesión en la carpeta de logs.
        /// </summary>
        public static string GenerateSessionLogFile(string logsDir)
        {
            var now = DateTime.Now;
            var fileName = $"react-agent-{now:yyyy-MM-dd_HH-mm-ss}.log";
            return Path.Combine(logsDir, fileName);
        }

        public static void Log(string message)
        {
            try
            {
                lock (_lock)
                {
                    if (string.IsNullOrEmpty(_logFilePath))
                    {
                        // Fallback: si no se inicializó, usar OneDrive Desktop del usuario
                        _logFilePath = Path.Combine(@"C:\Users\jimmy.yaeguer\OneDrive - Convergint\Desktop", "AutoCAD_Agent_Debug.log");
                    }
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    var logEntry = $"[{timestamp}] {message}";
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                    // También enviar a Debug Output (si está disponible)
                    System.Diagnostics.Debug.WriteLine(logEntry);
                }
            }
            catch (Exception ex)
            {
                // Fallback silencioso - no queremos que el logging rompa la aplicación
                System.Diagnostics.Debug.WriteLine($"[LOGGER-ERROR] {ex.Message}");
            }
        }

        public static void LogError(string message, Exception? ex = null)
        {
            var errorMessage = ex != null 
                ? $"ERROR: {message} - Exception: {ex.Message}"
                : $"ERROR: {message}";
            Log(errorMessage);
        }

        public static void LogInfo(string message)
        {
            Log($"INFO: {message}");
        }

        public static void LogDebug(string message)
        {
            Log($"DEBUG: {message}");
        }

        public static void LogFunctionCall(string functionName, object? parameters = null)
        {
            var paramStr = parameters != null 
                ? System.Text.Json.JsonSerializer.Serialize(parameters) 
                : "{}";
            Log($"FUNCTION-CALL: {functionName} with params: {paramStr}");
        }

        public static void LogReActStep(string step, string details)
        {
            Log($"REACT-STEP: {step} - {details}");
        }

        public static string? GetLogFilePath()
        {
            return _logFilePath;
        }

        public static void ClearLog()
        {
            try
            {
                if (!string.IsNullOrEmpty(_logFilePath) && File.Exists(_logFilePath))
                {
                    File.Delete(_logFilePath);
                }
                Log("=== LOG CLEARED ===");
            }
            catch (Exception ex)
            {
                LogError("Failed to clear log", ex);
            }
        }
    }
}
