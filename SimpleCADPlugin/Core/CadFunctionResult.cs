using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Resultado estructurado para funciones CAD siguiendo el patrón del informe de arquitectura
    /// </summary>
    public class CadFunctionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
        public List<string> Errors { get; set; } = new();
        public ObjectId? EntityId { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool RequiresAdjustment { get; set; } = false;
        public string? SuggestedAction { get; set; }

        public static CadFunctionResult CreateSuccess(string message, object? data = null, ObjectId? entityId = null)
        {
            return new CadFunctionResult
            {
                Success = true,
                Message = message,
                Data = data,
                EntityId = entityId
            };
        }

        public static CadFunctionResult CreateError(string message, Exception? ex = null)
        {
            var result = new CadFunctionResult
            {
                Success = false,
                Message = message
            };

            if (ex != null)
            {
                result.Errors.Add(ex.Message);
                if (ex.InnerException != null)
                {
                    result.Errors.Add($"Inner: {ex.InnerException.Message}");
                }
            }

            return result;
        }

        public static CadFunctionResult CreateWarning(string message, object? data = null)
        {
            return new CadFunctionResult
            {
                Success = true,
                Message = message,
                Data = data,
                RequiresAdjustment = true,
                SuggestedAction = "Review parameters or context"
            };
        }

        public void AddMetadata(string key, object value)
        {
            Metadata[key] = value;
        }

        public T? GetMetadata<T>(string key)
        {
            if (Metadata.TryGetValue(key, out var value) && value is T typedValue)
            {
                return typedValue;
            }
            return default;
        }

        public override string ToString()
        {
            var status = Success ? "✅" : "❌";
            var errorInfo = Errors.Count > 0 ? $" (Errors: {Errors.Count})" : "";
            return $"{status} {Message}{errorInfo}";
        }
    }
}
