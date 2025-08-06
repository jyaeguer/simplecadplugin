using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System.Text.RegularExpressions;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Servicio que llama directamente a la API de Gemini sin Semantic Kernel
    /// Maneja automáticamente el function calling para las herramientas de AutoCAD
    /// </summary>
    public class DirectGeminiService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;
        private readonly List<Dictionary<string, object>> _chatHistory;
        private bool _disposed = false;

        public DirectGeminiService(string apiKey, string model = "gemini-2.5-flash")
        {
            _httpClient = new HttpClient();
            _apiKey = apiKey;
            _model = model;
            _chatHistory = new List<Dictionary<string, object>>();
            
            // Añadir mensaje del sistema
            _chatHistory.Add(new Dictionary<string, object>
            {
                ["role"] = "user",
                ["parts"] = new[] { new { text = GetSystemPrompt() } }
            });
        }

        private string GetSystemPrompt()
        {
            return @"
Eres un asistente especializado en AutoCAD que ayuda a los usuarios a crear dibujos técnicos.

IMPORTANTE: Tienes acceso a las siguientes herramientas de AutoCAD:
- DrawLine(startX, startY, endX, endY): Para dibujar líneas rectas
- DrawCircle(centerX, centerY, radius): Para dibujar círculos
- DrawRectangle(x1, y1, x2, y2): Para dibujar rectángulos
- DrawPolyline(points, closed): Para dibujar polilíneas (points formato 'x1,y1;x2,y2;x3,y3')
- AddText(x, y, text, height): Para añadir texto al dibujo
- DrawArc(centerX, centerY, radius, startAngle, endAngle): Para dibujar arcos
- ClearDrawing(): Para limpiar todo el dibujo
- GetDrawingInfo(): Para obtener información sobre el dibujo actual

INSTRUCCIONES:
1. Siempre usa las herramientas disponibles para crear los dibujos
2. Cuando el usuario pida algo, analiza qué herramientas necesitas usar
3. Para usar una herramienta, escribe: CALL_FUNCTION: NombreFuncion(parametros)
4. Utiliza coordenadas apropiadas y escalas razonables
5. Proporciona confirmación de las acciones realizadas
6. Si no estás seguro de algo, pregunta al usuario por detalles específicos

Responde siempre en español y sé útil y preciso.";
        }

        public async Task<string> ProcessMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            try
            {
                // Agregar mensaje del usuario
                _chatHistory.Add(new Dictionary<string, object>
                {
                    ["role"] = "user", 
                    ["parts"] = new[] { new { text = userMessage } }
                });

                // Hacer llamada a Gemini
                var response = await CallGeminiAPI(cancellationToken);
                
                // Procesar respuesta y ejecutar funciones si es necesario
                var finalResponse = await ProcessResponse(response, cancellationToken);
                
                // Agregar respuesta al historial
                _chatHistory.Add(new Dictionary<string, object>
                {
                    ["role"] = "model", 
                    ["parts"] = new[] { new { text = finalResponse } }
                });

                return finalResponse;
            }
            catch (Exception ex)
            {
                return $"❌ Error al procesar el mensaje: {ex.Message}";
            }
        }

        private async Task<string> CallGeminiAPI(CancellationToken cancellationToken)
        {
            var requestData = new
            {
                contents = _chatHistory,
                generationConfig = new
                {
                    temperature = 0.3,
                    maxOutputTokens = 2000
                }
            };

            var json = JsonSerializer.Serialize(requestData, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            });

            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

            var response = await _httpClient.PostAsync(url, httpContent, cancellationToken);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error de API: {response.StatusCode} - {responseText}");
            }

            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseText);
            
            // Manejo más robusto de la respuesta JSON
            if (responseJson.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var firstCandidate = candidates[0];
                
                if (firstCandidate.TryGetProperty("content", out var content) && 
                    content.TryGetProperty("parts", out var parts) && 
                    parts.GetArrayLength() > 0)
                {
                    var firstPart = parts[0];
                    if (firstPart.TryGetProperty("text", out var textElement))
                    {
                        return textElement.GetString() ?? "";
                    }
                }
            }

            // Si no podemos parsear la respuesta, devolver información de debug
            return $"Error parseando respuesta de API. Respuesta raw: {responseText}";
        }

        private async Task<string> ProcessResponse(string response, CancellationToken cancellationToken)
        {
            // Buscar llamadas a funciones en el formato CALL_FUNCTION: NombreFuncion(parametros)
            var functionPattern = @"CALL_FUNCTION:\s*(\w+)\s*\((.*?)\)";
            var matches = Regex.Matches(response, functionPattern, RegexOptions.IgnoreCase);

            var processedResponse = response;

            foreach (Match match in matches)
            {
                var functionName = match.Groups[1].Value;
                var parameters = match.Groups[2].Value;

                try
                {
                    var result = await ExecuteFunction(functionName, parameters);
                    
                    // Reemplazar la llamada a función con el resultado
                    processedResponse = processedResponse.Replace(match.Value, result);
                }
                catch (Exception ex)
                {
                    var errorMsg = $"❌ Error ejecutando {functionName}: {ex.Message}";
                    processedResponse = processedResponse.Replace(match.Value, errorMsg);
                }
            }

            return processedResponse;
        }

        private async Task<string> ExecuteFunction(string functionName, string parameters)
        {
            // Parse básico de parámetros
            var paramList = parameters.Split(',').Select(p => p.Trim().Trim('"', '\'')).ToArray();

            switch (functionName.ToLower())
            {
                case "drawline":
                    if (paramList.Length >= 4 && 
                        double.TryParse(paramList[0], out double x1) &&
                        double.TryParse(paramList[1], out double y1) &&
                        double.TryParse(paramList[2], out double x2) &&
                        double.TryParse(paramList[3], out double y2))
                    {
                        return await AutoCADTools.DrawLine(x1, y1, x2, y2);
                    }
                    break;

                case "drawcircle":
                    if (paramList.Length >= 3 && 
                        double.TryParse(paramList[0], out double cx) &&
                        double.TryParse(paramList[1], out double cy) &&
                        double.TryParse(paramList[2], out double radius))
                    {
                        return await AutoCADTools.DrawCircle(cx, cy, radius);
                    }
                    break;

                case "drawrectangle":
                    if (paramList.Length >= 4 && 
                        double.TryParse(paramList[0], out double rx1) &&
                        double.TryParse(paramList[1], out double ry1) &&
                        double.TryParse(paramList[2], out double rx2) &&
                        double.TryParse(paramList[3], out double ry2))
                    {
                        return await AutoCADTools.DrawRectangle(rx1, ry1, rx2, ry2);
                    }
                    break;

                case "drawpolyline":
                    if (paramList.Length >= 1)
                    {
                        var points = paramList[0];
                        var closed = paramList.Length > 1 && bool.TryParse(paramList[1], out bool closedValue) && closedValue;
                        return await AutoCADTools.DrawPolyline(points, closed);
                    }
                    break;

                case "addtext":
                    if (paramList.Length >= 3 && 
                        double.TryParse(paramList[0], out double tx) &&
                        double.TryParse(paramList[1], out double ty))
                    {
                        var text = paramList[2];
                        var height = paramList.Length > 3 && double.TryParse(paramList[3], out double h) ? h : 2.5;
                        return await AutoCADTools.AddText(tx, ty, text, height);
                    }
                    break;

                case "drawarc":
                    if (paramList.Length >= 5 && 
                        double.TryParse(paramList[0], out double ax) &&
                        double.TryParse(paramList[1], out double ay) &&
                        double.TryParse(paramList[2], out double ar) &&
                        double.TryParse(paramList[3], out double startAngle) &&
                        double.TryParse(paramList[4], out double endAngle))
                    {
                        return await AutoCADTools.DrawArc(ax, ay, ar, startAngle, endAngle);
                    }
                    break;

                case "cleardrawing":
                    return await AutoCADTools.ClearDrawing();

                case "getdrawinginfo":
                    return await AutoCADTools.GetDrawingInfo();
            }

            return $"❌ Función {functionName} no reconocida o parámetros incorrectos";
        }

        public void ClearHistory()
        {
            _chatHistory.Clear();
            _chatHistory.Add(new Dictionary<string, object>
            {
                ["role"] = "user",
                ["parts"] = new[] { new { text = GetSystemPrompt() } }
            });
        }

        public int GetHistoryCount()
        {
            return _chatHistory.Count;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}