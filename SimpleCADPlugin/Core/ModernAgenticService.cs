#pragma warning disable SKEXP0070
#pragma warning disable SKEXP0001 
#pragma warning disable SKEXP0010

using System;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Servicio MODERNO con FunctionChoiceBehavior.Auto() que SÍ funciona con Gemini
    /// Basado en la nueva arquitectura de Semantic Kernel 2024-2025
    /// </summary>
    public class ModernAgenticService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public ModernAgenticService(string apiKey, string modelName = "gemini-2.5-flash")
        {
            var builder = Kernel.CreateBuilder();
            builder.AddGoogleAIGeminiChatCompletion(modelName, apiKey);
            builder.Plugins.AddFromType<AutoCADTools>("AutoCAD");
            
            _kernel = builder.Build();
            _chatService = _kernel.GetRequiredService<IChatCompletionService>();
            
            _chatHistory = new ChatHistory();
            
            // Mensaje de sistema optimizado para Gemini
            _chatHistory.AddSystemMessage(
                "Eres un asistente de AutoCAD experto. Puedes dibujar líneas, círculos, rectángulos y más usando las funciones disponibles. " +
                "IMPORTANTE: Siempre usa las funciones disponibles para dibujar. No describas cómo dibujar, simplemente usa las funciones. " +
                "Para tareas complejas, descompón el dibujo en múltiples llamadas a funciones. " +
                "Coordenadas en formato: punto1_x,punto1_y,punto2_x,punto2_y para líneas."
            );
        }

        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[MODERN] ===== PROCESANDO MENSAJE =====");
                System.Diagnostics.Debug.WriteLine($"[MODERN] Usuario: {userMessage}");
                
                _chatHistory.AddUserMessage(userMessage);

                // USAR EL NUEVO MODELO DE FUNCTION CALLING
                var settings = new PromptExecutionSettings
                {
                    // CLAVE: Usar FunctionChoiceBehavior.Auto() en lugar de ToolCallBehavior
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                };

                System.Diagnostics.Debug.WriteLine($"[MODERN] Configuración: FunctionChoiceBehavior.Auto()");
                System.Diagnostics.Debug.WriteLine($"[MODERN] Funciones disponibles en kernel: {_kernel.Plugins.Count()} plugins");
                
                foreach (var plugin in _kernel.Plugins)
                {
                    System.Diagnostics.Debug.WriteLine($"[MODERN]   Plugin: {plugin.Name} con {plugin.Count()} funciones");
                    foreach (var function in plugin)
                    {
                        System.Diagnostics.Debug.WriteLine($"[MODERN]     - {function.Name}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"[MODERN] Llamando a GetChatMessageContentAsync...");
                
                // CON FunctionChoiceBehavior.Auto(), Semantic Kernel automáticamente:
                // 1. Envía las funciones al modelo
                // 2. Si el modelo quiere llamar funciones, las ejecuta automáticamente
                // 3. Envía los resultados de vuelta al modelo
                // 4. Repite hasta que el modelo devuelve una respuesta final
                var result = await _chatService.GetChatMessageContentAsync(
                    _chatHistory,
                    settings,
                    _kernel,
                    cancellationToken);

                System.Diagnostics.Debug.WriteLine($"[MODERN] ===== RESPUESTA RECIBIDA =====");
                System.Diagnostics.Debug.WriteLine($"[MODERN] Content: '{result?.Content}'");
                System.Diagnostics.Debug.WriteLine($"[MODERN] Role: {result?.Role}");

                if (result?.Items != null && result.Items.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"[MODERN] Items en respuesta: {result.Items.Count()}");
                    foreach (var item in result.Items)
                    {
                        System.Diagnostics.Debug.WriteLine($"[MODERN]   - {item.GetType().Name}: {item}");
                    }
                }

                // Agregar la respuesta al historial
                if (result != null)
                {
                    _chatHistory.AddMessage(result.Role, result.Content ?? "");
                }

                var response = result?.Content ?? "Error: No se recibió respuesta del modelo.";
                
                System.Diagnostics.Debug.WriteLine($"[MODERN] ===== PROCESAMIENTO COMPLETADO =====");
                
                return response;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MODERN] ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[MODERN] Stack: {ex.StackTrace}");
                return $"Error procesando mensaje: {ex.Message}";
            }
        }

        public async Task<string> ProcessComplexTaskAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[MODERN] ===== TAREA COMPLEJA =====");
                
                _chatHistory.AddUserMessage(userMessage);

                var maxIterations = 10;
                var iteration = 0;
                string finalResponse = "";

                while (iteration < maxIterations)
                {
                    iteration++;
                    System.Diagnostics.Debug.WriteLine($"[MODERN] --- Iteración {iteration} ---");

                    var settings = new PromptExecutionSettings
                    {
                        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                    };

                    var result = await _chatService.GetChatMessageContentAsync(
                        _chatHistory,
                        settings,
                        _kernel,
                        cancellationToken);

                    System.Diagnostics.Debug.WriteLine($"[MODERN] Respuesta iteración {iteration}: '{result?.Content}'");

                    if (result != null)
                    {
                        _chatHistory.AddMessage(result.Role, result.Content ?? "");
                        finalResponse = result.Content ?? "";
                        
                        // Si la respuesta no contiene indicación de más acciones, terminar
                        if (!string.IsNullOrEmpty(finalResponse) && 
                            !finalResponse.ToLower().Contains("continuando") &&
                            !finalResponse.ToLower().Contains("siguiente"))
                        {
                            break;
                        }
                    }
                }

                System.Diagnostics.Debug.WriteLine($"[MODERN] Tarea compleja completada en {iteration} iteraciones");
                return finalResponse;
            }
            catch (Exception ex)
            {
                return $"Error en tarea compleja: {ex.Message}";
            }
        }

        public void ClearHistory()
        {
            _chatHistory.Clear();
            _chatHistory.AddSystemMessage(
                "Eres un asistente de AutoCAD experto. Puedes dibujar líneas, círculos, rectángulos y más usando las funciones disponibles. " +
                "IMPORTANTE: Siempre usa las funciones disponibles para dibujar. No describas cómo dibujar, simplemente usa las funciones."
            );
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }
    }
}
