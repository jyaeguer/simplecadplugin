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
    /// Servicio que SÍ funciona con function calling automático real
    /// Usando el enfoque correcto de Semantic Kernel con iteraciones múltiples
    /// </summary>
    public class WorkingAgenticService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private bool _disposed = false;

        public WorkingAgenticService(string apiKey, string modelName = "gemini-2.5-flash")
        {
            // Configurar el kernel correctamente
            var builder = Kernel.CreateBuilder();
            builder.AddGoogleAIGeminiChatCompletion(modelName, apiKey);
            
            // Registrar las herramientas como PLUGIN
            builder.Plugins.AddFromType<AutoCADTools>("AutoCAD");
            
            _kernel = builder.Build();
            _chatService = _kernel.GetRequiredService<IChatCompletionService>();
            
            // Inicializar historial con instrucciones MUY ESPECÍFICAS
            _chatHistory = new ChatHistory();
            _chatHistory.AddSystemMessage(GetSpecificInstructions());
        }

        private string GetSpecificInstructions()
        {
            return @"
Eres un especialista en AutoCAD que DEBE usar las herramientas disponibles para ejecutar tareas de dibujo.

HERRAMIENTAS OBLIGATORIAS A USAR:
- DrawLine(startX, startY, endX, endY): Dibuja líneas rectas
- DrawCircle(centerX, centerY, radius): Dibuja círculos  
- DrawRectangle(x1, y1, x2, y2): Dibuja rectángulos
- DrawPolyline(points, closed): Dibuja polilíneas (formato 'x1,y1;x2,y2;x3,y3')
- AddText(x, y, text, height): Añade texto
- DrawArc(centerX, centerY, radius, startAngle, endAngle): Dibuja arcos

COMPORTAMIENTO OBLIGATORIO:
1. SIEMPRE usa las herramientas para cualquier tarea de dibujo
2. Descompón tareas complejas en múltiples llamadas a herramientas
3. Usa coordenadas lógicas: centro (0,0), escala 20-100 unidades
4. Para figuras complejas, usa MÚLTIPLES herramientas en secuencia

EJEMPLOS ESPECÍFICOS:
Usuario: 'Dibuja una mariposa'
TÚ DEBES:
1. Llamar DrawLine(0, -20, 0, 20) para el cuerpo
2. Llamar DrawArc(-15, 10, 12, 0, 180) para ala superior izquierda
3. Llamar DrawArc(15, 10, 12, 0, 180) para ala superior derecha  
4. Llamar DrawArc(-15, -10, 8, 0, 180) para ala inferior izquierda
5. Llamar DrawArc(15, -10, 8, 0, 180) para ala inferior derecha
6. Llamar DrawLine(-3, 20, -8, 30) para antena izquierda
7. Llamar DrawLine(3, 20, 8, 30) para antena derecha

Usuario: 'Crea una casa'
TÚ DEBES:
1. Llamar DrawRectangle(-30, -20, 30, 20) para base
2. Llamar DrawPolyline('-30,20;0,40;30,20;-30,20', true) para techo
3. Llamar DrawRectangle(-5, -20, 5, 0) para puerta
4. Llamar DrawRectangle(-20, 0, -10, 10) para ventana izquierda
5. Llamar DrawRectangle(10, 0, 20, 10) para ventana derecha

¡NUNCA respondas sin usar las herramientas! Siempre ejecuta las acciones requeridas.

Responde en español entusiastamente DESPUÉS de ejecutar las herramientas.";
        }

        /// <summary>
        /// Procesa un mensaje con múltiples iteraciones hasta completar la tarea
        /// </summary>
        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                _chatHistory.AddUserMessage(userMessage);

                // CLAVE: Múltiples iteraciones hasta que no haya más function calls
                var maxIterations = 10;
                var iteration = 0;
                var allResponses = new List<string>();

                while (iteration < maxIterations)
                {
                    // Configurar settings para function calling automático CORRECTO
                    var settings = new GeminiPromptExecutionSettings
                    {
                        Temperature = 0.3,
                        MaxTokens = 2000,
                        ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
                    };

                    // Obtener respuesta
                    var result = await _chatService.GetChatMessageContentAsync(
                        _chatHistory,
                        settings,
                        _kernel,
                        cancellationToken);

                    if (result?.Content != null)
                    {
                        allResponses.Add(result.Content);
                        _chatHistory.AddAssistantMessage(result.Content);
                    }

                    // Si no hay function calls en el resultado, terminamos
                    if (result?.Metadata?.ContainsKey("FunctionCalls") != true)
                    {
                        break;
                    }

                    iteration++;
                }

                return string.Join("\n", allResponses.Where(r => !string.IsNullOrEmpty(r)));
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        /// <summary>
        /// Procesa con streaming y múltiples iteraciones
        /// </summary>
        public async IAsyncEnumerable<string> ProcessMessageStreamAsync(
            string userMessage, 
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            _chatHistory.AddUserMessage(userMessage);

            var maxIterations = 10;
            var iteration = 0;

            while (iteration < maxIterations)
            {
                var settings = new GeminiPromptExecutionSettings
                {
                    Temperature = 0.3,
                    MaxTokens = 2000,
                    ToolCallBehavior = Microsoft.SemanticKernel.Connectors.Google.GeminiToolCallBehavior.EnableKernelFunctions
                };

                var fullResponse = string.Empty;
                var hasFunctionCalls = false;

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

                    if (chunk.Metadata?.ContainsKey("FunctionCalls") == true)
                    {
                        hasFunctionCalls = true;
                    }
                }

                if (!string.IsNullOrEmpty(fullResponse))
                {
                    _chatHistory.AddAssistantMessage(fullResponse);
                }

                if (!hasFunctionCalls)
                {
                    break;
                }

                iteration++;
                
                // Pequeña pausa entre iteraciones
                await Task.Delay(100, cancellationToken);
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