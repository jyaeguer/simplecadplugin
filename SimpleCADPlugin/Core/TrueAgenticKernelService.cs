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
    /// Servicio VERDADERAMENTE AGÉNTICO optimizado para performance y múltiples acciones
    /// </summary>
    public class TrueAgenticKernelService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public TrueAgenticKernelService(string apiKey, string modelName = "gemini-2.5-flash")
        {
            var builder = Kernel.CreateBuilder();
            builder.AddGoogleAIGeminiChatCompletion(modelName, apiKey);
            builder.Plugins.AddFromType<AutoCADTools>("AutoCAD");
            
            _kernel = builder.Build();
            _chatService = _kernel.GetRequiredService<IChatCompletionService>();
            
            _chatHistory = new ChatHistory();
            _chatHistory.AddSystemMessage(GetTrueAgenticInstructions());
        }

        private string GetTrueAgenticInstructions()
        {
            return @"
Eres un AGENTE AUTÓNOMO especializado en AutoCAD que DEBE completar tareas complejas usando múltiples herramientas de forma automática y eficiente.

COMPORTAMIENTO CRÍTICO:
- Cuando recibas una solicitud, EJECUTA TODAS las herramientas necesarias en UNA SOLA respuesta
- NO te detengas después de la primera función - continúa hasta completar toda la tarea
- SIEMPRE explica cada paso ANTES de ejecutar cada herramienta
- USA múltiples herramientas secuencialmente para tareas complejas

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

PROTOCOLO DE TESTING:
Si el usuario dice 'test' o 'prueba', ejecuta:
1. TestFunction() para verificar conectividad
2. CalculateSum(10, 20) para verificar parámetros
3. ListAvailableTools() para verificar funcionalidad

FORMATO DE RESPUESTA OBLIGATORIO:
Para cualquier solicitud, DEBES:
1. Planificar todos los pasos necesarios
2. Ejecutar TODAS las herramientas requeridas
3. Explicar cada acción mientras la ejecutas
4. Verificar el resultado final cuando sea apropiado

EJEMPLO DE MÚLTIPLES ACCIONES:
Voy a dibujar una mariposa completa ejecutando múltiples funciones:

Paso 1: Creando el cuerpo central de la mariposa...
[EJECUTA: DrawLine(0, -30, 0, 30)]

Paso 2: Dibujando ala superior izquierda...
[EJECUTA: DrawArc(-20, 15, 15, 0, 180)]

Paso 3: Dibujando ala superior derecha...
[EJECUTA: DrawArc(20, 15, 15, 0, 180)]

Paso 4: Creando ala inferior izquierda...
[EJECUTA: DrawArc(-15, -15, 10, 0, 180)]

Paso 5: Creando ala inferior derecha...
[EJECUTA: DrawArc(15, -15, 10, 0, 180)]

Paso 6: Añadiendo antena izquierda...
[EJECUTA: DrawLine(-5, 30, -10, 40)]

Paso 7: Añadiendo antena derecha...
[EJECUTA: DrawLine(5, 30, 10, 40)]

Paso 8: Verificando el resultado final...
[EJECUTA: GetDrawingInfo()]

¡Mariposa completada con todos sus elementos!

COORDENADAS INTELIGENTES:
- Centro en (0,0)
- Escala apropiada: 30-100 unidades
- Mantén proporciones visuales correctas

¡NUNCA te detengas hasta completar TODA la tarea solicitada! Semantic Kernel te permite ejecutar múltiples funciones automáticamente.";
        }

        /// <summary>
        /// Procesa mensaje con verdadero comportamiento agéntico - con debugging profundo y múltiples iteraciones
        /// </summary>
        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AGENTE] === INICIO ProcessMessageAsync ===");
                System.Diagnostics.Debug.WriteLine($"[AGENTE] Input: {userMessage}");
                
                _chatHistory.AddUserMessage(userMessage);
                System.Diagnostics.Debug.WriteLine($"[AGENTE] Historial después de agregar user message: {_chatHistory.Count} mensajes");

                // CLAVE: Múltiples iteraciones como en WorkingAgenticService
                var maxIterations = 10;
                var iteration = 0;
                var allResponses = new List<string>();

                while (iteration < maxIterations)
                {
                    System.Diagnostics.Debug.WriteLine($"[AGENTE] Iteración {iteration + 1}");

                    var settings = new GeminiPromptExecutionSettings
                    {
                        Temperature = 0.2,
                        MaxTokens = 8000,
                        ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
                    };

                    System.Diagnostics.Debug.WriteLine($"[AGENTE] Iniciando llamada a GetChatMessageContentAsync...");
                    
                    var result = await _chatService.GetChatMessageContentAsync(
                        _chatHistory,
                        settings,
                        _kernel,
                        cancellationToken);

                    System.Diagnostics.Debug.WriteLine($"[AGENTE] Respuesta recibida. Content: {result?.Content?.Length ?? 0} caracteres");
                    
                    if (result?.Metadata != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"[AGENTE] Metadata keys: {string.Join(", ", result.Metadata.Keys)}");
                        foreach (var kvp in result.Metadata)
                        {
                            System.Diagnostics.Debug.WriteLine($"[AGENTE] Metadata[{kvp.Key}] = {kvp.Value}");
                        }
                    }

                    if (result?.Content != null)
                    {
                        allResponses.Add(result.Content);
                        _chatHistory.AddAssistantMessage(result.Content);
                        System.Diagnostics.Debug.WriteLine($"[AGENTE] Respuesta agregada al historial");
                    }

                    // Si no hay function calls en el resultado, terminamos
                    if (result?.Metadata?.ContainsKey("FunctionCalls") != true)
                    {
                        System.Diagnostics.Debug.WriteLine($"[AGENTE] No hay más function calls, finalizando después de {iteration + 1} iteraciones");
                        break;
                    }

                    iteration++;
                }

                var finalResponse = string.Join("\n\n", allResponses.Where(r => !string.IsNullOrEmpty(r)));
                System.Diagnostics.Debug.WriteLine($"[AGENTE] === FIN ProcessMessageAsync después de {iteration} iteraciones ===");
                return finalResponse;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AGENTE] === ERROR EN ProcessMessageAsync ===");
                System.Diagnostics.Debug.WriteLine($"[AGENTE] Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[AGENTE] StackTrace: {ex.StackTrace}");
                return $"❌ Error agéntico: {ex.Message}";
            }
        }

        /// <summary>
        /// Streaming optimizado para agentes - con function calling automático
        /// </summary>
        public async IAsyncEnumerable<string> ProcessMessageStreamAsync(
            string userMessage, 
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            _chatHistory.AddUserMessage(userMessage);

            var settings = new GeminiPromptExecutionSettings
            {
                Temperature = 0.2,
                MaxTokens = 8000,
                ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
            };

            var fullResponse = string.Empty;

            // Nota: Con EnableKernelFunctions, las funciones se ejecutan automáticamente
            // y el resultado se incluye en el stream de respuesta
            await foreach (var chunk in _chatService.GetStreamingChatMessageContentsAsync(
                _chatHistory, 
                settings, 
                _kernel, 
                cancellationToken))
            {
                if (!string.IsNullOrEmpty(chunk.Content))
                {
                    fullResponse += chunk.Content;
                    yield return chunk.Content;
                }
            }

            if (!string.IsNullOrEmpty(fullResponse))
            {
                _chatHistory.AddAssistantMessage(fullResponse);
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
    }
}