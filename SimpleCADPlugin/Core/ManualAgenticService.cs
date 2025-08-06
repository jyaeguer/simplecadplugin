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
using System.Text.Json;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Implementación MANUAL del function calling para Gemini que garantiza múltiples acciones
    /// </summary>
    public class ManualAgenticService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public ManualAgenticService(string apiKey, string model = "gemini-2.5-flash")
        {
            var builder = Kernel.CreateBuilder();
            builder.AddGoogleAIGeminiChatCompletion(model, apiKey);
            builder.Plugins.AddFromType<AutoCADTools>("AutoCAD");
            
            _kernel = builder.Build();
            _chatService = _kernel.GetRequiredService<IChatCompletionService>();
            
            _chatHistory = new ChatHistory();
            _chatHistory.AddSystemMessage(GetManualAgenticInstructions());
        }

        private string GetManualAgenticInstructions()
        {
            return @"
Eres un AGENTE AUTÓNOMO especializado en AutoCAD que DEBE completar tareas complejas usando múltiples herramientas.

HERRAMIENTAS DISPONIBLES:
- DrawLine(startX, startY, endX, endY): Líneas rectas
- DrawCircle(centerX, centerY, radius): Círculos  
- DrawRectangle(x1, y1, x2, y2): Rectángulos
- DrawPolyline(points, closed): Polilíneas ('x1,y1;x2,y2;x3,y3')
- AddText(x, y, text, height): Texto
- DrawArc(centerX, centerY, radius, startAngle, endAngle): Arcos
- GetDrawingInfo(): Verificar estado del dibujo
- TestFunction(): Función de prueba con timestamp
- CalculateSum(a, b): Suma dos números (para pruebas)
- ListAvailableTools(): Lista todas las herramientas disponibles

COMPORTAMIENTO OBLIGATORIO:
- Para tareas complejas como 'mariposa', 'casa', 'robot', DEBES usar MÚLTIPLES function calls
- Planifica todos los pasos y ejecuta cada función necesaria
- Explica lo que estás haciendo mientras lo haces

EJEMPLOS:
Para 'test': Ejecuta TestFunction, CalculateSum(10,20) y ListAvailableTools
Para 'mariposa': Ejecuta al menos 7-8 function calls para crear una mariposa completa
Para 'casa': Ejecuta multiple function calls para base, techo, puerta, ventanas

¡NUNCA te detengas hasta completar TODA la tarea!";
        }

        /// <summary>
        /// Implementación manual del loop de function calling
        /// </summary>
        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[MANUAL] === INICIO ProcessMessageAsync ===");
                System.Diagnostics.Debug.WriteLine($"[MANUAL] Input: {userMessage}");
                
                _chatHistory.AddUserMessage(userMessage);
                
                var responses = new List<string>();
                var maxIterations = 10;
                var iteration = 0;

                // LOOP MANUAL como especifica la documentación de Gemini
                while (iteration < maxIterations)
                {
                    System.Diagnostics.Debug.WriteLine($"[MANUAL] Iteración {iteration + 1}");
                    
                    var settings = new GeminiPromptExecutionSettings
                    {
                        Temperature = 0.2,
                        MaxTokens = 8000,
                        // NO AUTO INVOKE - lo haremos manualmente
                        ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
                    };

                    var result = await _chatService.GetChatMessageContentAsync(
                        _chatHistory,
                        settings,
                        _kernel,
                        cancellationToken);

                    System.Diagnostics.Debug.WriteLine($"[MANUAL] Respuesta recibida: {result?.Content?.Length ?? 0} caracteres");

                    // Verificar si hay function calls en el resultado
                    var functionCalls = ExtractFunctionCalls(result);
                    
                    if (functionCalls.Any())
                    {
                        System.Diagnostics.Debug.WriteLine($"[MANUAL] Encontrados {functionCalls.Count} function calls");
                        
                        // Agregar el mensaje del asistente al historial
                        if (!string.IsNullOrEmpty(result?.Content))
                        {
                            _chatHistory.AddAssistantMessage(result.Content);
                            responses.Add(result.Content);
                        }

                        // Ejecutar cada function call manualmente
                        foreach (var functionCall in functionCalls)
                        {
                            System.Diagnostics.Debug.WriteLine($"[MANUAL] Ejecutando: {functionCall.FunctionName}");
                            
                            var functionResult = await ExecuteFunctionCall(functionCall);
                            
                            System.Diagnostics.Debug.WriteLine($"[MANUAL] Resultado: {functionResult}");
                            
                            // Agregar el resultado de la función al historial
                            _chatHistory.AddUserMessage($"Resultado de {functionCall.FunctionName}: {functionResult}");
                            responses.Add($"🔧 {functionCall.FunctionName}: {functionResult}");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[MANUAL] No hay más function calls, finalizando");
                        
                        if (!string.IsNullOrEmpty(result?.Content))
                        {
                            _chatHistory.AddAssistantMessage(result.Content);
                            responses.Add(result.Content);
                        }
                        break;
                    }

                    iteration++;
                }

                System.Diagnostics.Debug.WriteLine($"[MANUAL] === FIN ProcessMessageAsync después de {iteration} iteraciones ===");
                return string.Join("\n\n", responses.Where(r => !string.IsNullOrEmpty(r)));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MANUAL] === ERROR ===");
                System.Diagnostics.Debug.WriteLine($"[MANUAL] Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[MANUAL] StackTrace: {ex.StackTrace}");
                return $"❌ Error manual: {ex.Message}";
            }
        }

        private List<FunctionCallInfo> ExtractFunctionCalls(ChatMessageContent? result)
        {
            var functionCalls = new List<FunctionCallInfo>();
            
            if (result?.Items != null)
            {
                foreach (var item in result.Items)
                {
                    if (item is FunctionCallContent functionCallContent)
                    {
                        functionCalls.Add(new FunctionCallInfo
                        {
                            FunctionName = functionCallContent.FunctionName,
                            Arguments = functionCallContent.Arguments?.ToDictionary(kvp => kvp.Key, kvp => kvp.Value) ?? new Dictionary<string, object?>()
                        });
                    }
                }
            }
            
            return functionCalls;
        }

        private async Task<string> ExecuteFunctionCall(FunctionCallInfo functionCall)
        {
            try
            {
                var function = _kernel.Plugins.GetFunction("AutoCAD", functionCall.FunctionName);
                var arguments = new KernelArguments();
                
                foreach (var arg in functionCall.Arguments)
                {
                    arguments[arg.Key] = arg.Value;
                }

                var result = await function.InvokeAsync(_kernel, arguments);
                return result.ToString() ?? "✅ Función ejecutada";
            }
            catch (Exception ex)
            {
                return $"❌ Error ejecutando {functionCall.FunctionName}: {ex.Message}";
            }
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

        private class FunctionCallInfo
        {
            public string FunctionName { get; set; } = "";
            public Dictionary<string, object?> Arguments { get; set; } = new();
        }
    }
}
