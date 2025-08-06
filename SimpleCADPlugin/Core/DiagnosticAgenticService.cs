#pragma warning disable SKEXP0070
#pragma warning disable SKEXP0001 
#pragma warning disable SKEXP0010
#pragma warning disable SKEXP0050

using System;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Collections.Generic;
using System.Linq;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Servicio de diagnóstico para identificar problemas específicos con function calling
    /// </summary>
    public class DiagnosticAgenticService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public DiagnosticAgenticService(string apiKey, string model = "gemini-1.5-flash")
        {
            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === INICIANDO SERVICIO ===");
            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] API Key: {apiKey?.Substring(0, 10)}...");
            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Modelo: {model}");
            
            // También log a archivo
            FileLogger.LogInfo("=== DIAGNOSTIC SERVICE STARTING ===");
            FileLogger.LogInfo($"API Key: {apiKey?.Substring(0, 10)}... Model: {model}");

            try
            {
                var builder = Kernel.CreateBuilder();
                builder.AddGoogleAIGeminiChatCompletion(model, apiKey ?? throw new ArgumentNullException(nameof(apiKey)));
                builder.Plugins.AddFromType<AutoCADToolsImproved>("AutoCADImproved");
                
                _kernel = builder.Build();
                _chatService = _kernel.GetRequiredService<IChatCompletionService>();
                
                _chatHistory = new ChatHistory();
                _chatHistory.AddSystemMessage(GetDiagnosticInstructions());

                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Kernel creado exitosamente");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Plugins registrados: {_kernel.Plugins.Count()}");
                
                foreach (var plugin in _kernel.Plugins)
                {
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Plugin: {plugin.Name} con {plugin.Count()} funciones");
                    foreach (var function in plugin)
                    {
                        System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - {function.Name}: {function.Description}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] ERROR EN CONSTRUCTOR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        private string GetDiagnosticInstructions()
        {
            return @"
Eres un asistente de AutoCAD especializado en diagnóstico y testing.

FUNCIONES DISPONIBLES PARA TESTING:
- TestFunction(): Función de prueba básica
- CalculateSum(a, b): Suma dos números
- ListAvailableTools(): Lista herramientas disponibles
- DrawLine(startX, startY, endX, endY): Dibuja una línea en AutoCAD

PROTOCOLO DE DIAGNÓSTICO:
1. Si el usuario dice 'test' o 'prueba', ejecuta INMEDIATAMENTE TestFunction()
2. Si el usuario dice 'suma', ejecuta CalculateSum(5, 10)
3. Si el usuario dice 'tools', ejecuta ListAvailableTools()
4. Si el usuario dice 'línea', ejecuta DrawLine(0, 0, 10, 10)

COMPORTAMIENTO OBLIGATORIO:
- SIEMPRE ejecuta funciones cuando sea apropiado
- NUNCA solo describas lo que harías - ¡HAZLO!
- Responde con entusiasmo después de ejecutar

IMPORTANTE: Este es un entorno de DIAGNÓSTICO - ejecuta las funciones sin dudar.";
        }

        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === PROCESANDO MENSAJE ===");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Input: '{userMessage}'");
                
                // Log a archivo también
                FileLogger.LogInfo("=== PROCESSING MESSAGE ===");
                FileLogger.LogInfo($"Input: '{userMessage}'");
                
                _chatHistory.AddUserMessage(userMessage);
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Mensaje agregado al historial. Total mensajes: {_chatHistory.Count}");

                // USAR CONFIGURACIÓN CORRECTA
                var settings = new GeminiPromptExecutionSettings
                {
                    Temperature = 0.1, // Muy deterministic
                    MaxTokens = 2000,
                    ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
                };

                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Settings configurado:");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - Temperature: {settings.Temperature}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - MaxTokens: {settings.MaxTokens}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - ToolCallBehavior: {settings.ToolCallBehavior}");

                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Llamando a GetChatMessageContentAsync...");
                
                var result = await _chatService.GetChatMessageContentAsync(
                    _chatHistory,
                    settings,
                    _kernel,
                    cancellationToken);

                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Respuesta recibida!");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Content length: {result?.Content?.Length ?? 0}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Content: '{result?.Content}'");

                // Log a archivo
                FileLogger.LogInfo($"Response received! Content length: {result?.Content?.Length ?? 0}");
                FileLogger.LogInfo($"Content: '{result?.Content}'");

                if (result?.Metadata != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Metadata presente:");
                    foreach (var kvp in result.Metadata)
                    {
                        System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - {kvp.Key}: {kvp.Value}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] NO HAY METADATA");
                }

                if (result?.Items != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Items presente: {result.Items.Count()} items");
                    foreach (var item in result.Items)
                    {
                        System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]   - Item type: {item.GetType().Name}");
                        if (item is FunctionCallContent functionCall)
                        {
                            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]     Function: {functionCall.FunctionName}");
                            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC]     Arguments: {string.Join(", ", functionCall.Arguments?.Select(a => $"{a.Key}={a.Value}") ?? Enumerable.Empty<string>())}");
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] NO HAY ITEMS");
                }

                if (result?.Content != null)
                {
                    _chatHistory.AddAssistantMessage(result.Content);
                    System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === DIAGNÓSTICO COMPLETADO EXITOSAMENTE ===");
                    return result.Content;
                }

                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === DIAGNÓSTICO SIN CONTENIDO ===");
                return "❌ No se recibió respuesta del modelo";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === ERROR EN DIAGNÓSTICO ===");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] InnerException: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] StackTrace: {ex.StackTrace}");
                return $"❌ Error de diagnóstico: {ex.Message}";
            }
        }

        public async Task<string> ProcessComplexTaskAsync(string userMessage, CancellationToken cancellationToken)
        {
            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] === PROCESANDO TAREA COMPLEJA ===");
            System.Diagnostics.Debug.WriteLine($"[DIAGNOSTIC] Mensaje: {userMessage}");
            
            // Para tareas complejas, usar el mismo procesamiento pero con instrucciones más específicas
            var complexPrompt = $@"Esta es una tarea compleja que puede requerir múltiples pasos:

INSTRUCCIONES PARA TAREA COMPLEJA:
1. Analiza la solicitud del usuario
2. Descompone en pasos si es necesario
3. Ejecuta las funciones AutoCAD apropiadas
4. Verifica cada paso
5. Proporciona feedback detallado

SOLICITUD DEL USUARIO: {userMessage}

IMPORTANTE: Debes ejecutar las funciones reales de AutoCAD, no solo describir lo que harías.";

            return await ProcessMessageAsync(complexPrompt, cancellationToken);
        }

        public void ClearHistory()
        {
            var systemMessage = _chatHistory.FirstOrDefault(m => m.Role == AuthorRole.System);
            _chatHistory.Clear();
            
            if (systemMessage != null)
            {
                _chatHistory.Add(systemMessage);
            }
        }

        public int GetHistoryCount()
        {
            return _chatHistory.Count;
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
