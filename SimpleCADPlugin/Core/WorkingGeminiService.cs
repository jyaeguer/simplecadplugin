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
using System.Text.Json;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Servicio que SÍ FUNCIONA con Gemini usando ToolCallBehavior + Manual Function Calling
    /// Basado en la documentación oficial y ejemplos funcionando
    /// </summary>
    public class WorkingGeminiService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public WorkingGeminiService(string apiKey, string modelName = "gemini-2.5-flash")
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
                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] ===== PROCESANDO MENSAJE =====");
                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Usuario: {userMessage}");
                
                _chatHistory.AddUserMessage(userMessage);

                // USAR GEMINI-SPECIFIC SETTINGS con ToolCallBehavior.EnableKernelFunctions
                var settings = new GeminiPromptExecutionSettings
                {
                    Temperature = 0.1,
                    MaxTokens = 2000,
                    // CLAVE: Usar ToolCallBehavior.EnableKernelFunctions para Gemini
                    ToolCallBehavior = GeminiToolCallBehavior.EnableKernelFunctions
                };

                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Configuración: GeminiToolCallBehavior.EnableKernelFunctions");
                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Funciones disponibles en kernel: {_kernel.Plugins.Count()} plugins");
                
                foreach (var plugin in _kernel.Plugins)
                {
                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI]   Plugin: {plugin.Name} con {plugin.Count()} funciones");
                    foreach (var function in plugin)
                    {
                        System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI]     - {function.Name}");
                    }
                }

                // CON ToolCallBehavior.EnableKernelFunctions, necesitamos MANUAL FUNCTION CALLING
                // El modelo devuelve function calls pero NOSOTROS tenemos que ejecutarlos
                
                var maxIterations = 10;
                var iteration = 0;
                
                while (iteration < maxIterations)
                {
                    iteration++;
                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] --- Iteración {iteration} ---");

                    var result = await _chatService.GetChatMessageContentAsync(
                        _chatHistory,
                        settings,
                        _kernel,
                        cancellationToken);

                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] ===== RESPUESTA RECIBIDA =====");
                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Content: '{result?.Content}'");
                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Role: {result?.Role}");

                    // Agregar respuesta del modelo al historial
                    if (result != null)
                    {
                        _chatHistory.AddMessage(result.Role, result.Content ?? "");
                    }

                    // PASO CRÍTICO: Extraer y ejecutar function calls manualmente
                    var functionCalls = result != null ? FunctionCallContent.GetFunctionCalls(result).ToArray() : Array.Empty<FunctionCallContent>();
                    
                    System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Function calls encontrados: {functionCalls.Length}");
                    
                    if (functionCalls.Length == 0)
                    {
                        // No hay más function calls, devolver respuesta final
                        System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] No hay más function calls - Respuesta final");
                        return result?.Content ?? "No se recibió respuesta del modelo.";
                    }

                    // EJECUTAR FUNCTION CALLS MANUALMENTE
                    foreach (var functionCall in functionCalls)
                    {
                        System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Ejecutando function call: {functionCall.FunctionName}");
                        System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Argumentos: {JsonSerializer.Serialize(functionCall.Arguments)}");
                        
                        try
                        {
                            // Invocar la función
                            var functionResult = await functionCall.InvokeAsync(_kernel, cancellationToken);
                            
                            System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Resultado de función: {functionResult}");
                            
                            // Agregar resultado al historial
                            _chatHistory.Add(functionResult.ToChatMessage());
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Error ejecutando función: {ex.Message}");
                            
                            // Agregar mensaje de error al historial
                            _chatHistory.AddAssistantMessage($"Error ejecutando {functionCall.FunctionName}: {ex.Message}");
                        }
                    }
                    
                    // Continuar el loop para obtener la respuesta final del modelo
                }

                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] ===== PROCESAMIENTO COMPLETADO =====");
                return "Proceso completado después de múltiples iteraciones.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[WORKING-GEMINI] Stack: {ex.StackTrace}");
                return $"Error procesando mensaje: {ex.Message}";
            }
        }

        public async Task<string> ProcessComplexTaskAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            // Para tareas complejas, usar el mismo método ya que maneja múltiples iteraciones
            return await ProcessMessageAsync(userMessage, cancellationToken);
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
