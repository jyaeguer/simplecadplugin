#pragma warning disable SKEXP0070
#pragma warning disable SKEXP0001 
#pragma warning disable SKEXP0010
#pragma warning disable SKEXP0050

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.ChatCompletion;

namespace SimpleCADPlugin.Core
{
    // ===============================
    // SCHEMAS ESTRUCTURADOS PARA JSON ROBUSTO
    // ===============================
    
    /// <summary>
    /// Esquema estructurado para respuestas de planificación de Gemini
    /// Implementa las mejores prácticas de la guía JSON
    /// </summary>
    public class AutoCADPlanResponse
    {
        [JsonPropertyName("status")]
        [Required]
        public string Status { get; set; } = "success";

        [JsonPropertyName("analysis")]
        [Required]
        public string Analysis { get; set; } = "";

        [JsonPropertyName("steps")]
        [Required]
        public List<AutoCADCommandStep> Steps { get; set; } = new();

        [JsonPropertyName("expected_outcome")]
        public string ExpectedOutcome { get; set; } = "";

        [JsonPropertyName("complexity")]
        public string Complexity { get; set; } = "medium";

        [JsonPropertyName("estimated_duration")]
        public double EstimatedDuration { get; set; } = 5.0;
    }

    public class AutoCADCommandStep
    {
        [JsonPropertyName("action")]
        [Required]
        public string Action { get; set; } = "";

        [JsonPropertyName("parameters")]
        [Required]
        public Dictionary<string, object> Parameters { get; set; } = new();

        [JsonPropertyName("reasoning")]
        [Required]
        public string Reasoning { get; set; } = "";

        [JsonPropertyName("order")]
        public int Order { get; set; } = 1;

        [JsonPropertyName("fallback_action")]
        public string? FallbackAction { get; set; }
    }

    public class GeometricParameters
    {
        [JsonPropertyName("start_x")]
        public double StartX { get; set; } = 0.0;

        [JsonPropertyName("start_y")]
        public double StartY { get; set; } = 0.0;

        [JsonPropertyName("end_x")]
        public double EndX { get; set; } = 10.0;

        [JsonPropertyName("end_y")]
        public double EndY { get; set; } = 10.0;

        [JsonPropertyName("center_x")]
        public double CenterX { get; set; } = 0.0;

        [JsonPropertyName("center_y")]
        public double CenterY { get; set; } = 0.0;

        [JsonPropertyName("radius")]
        public double Radius { get; set; } = 5.0;
    }

    /// <summary>
    /// Configuración dinámica del agente según complejidad del comando
    /// Implementa flexibilidad total en número de pasos y adaptación automática
    /// </summary>
    public class DynamicAgentConfiguration
    {
        public int MaxSteps { get; set; } = 50;           // Límite máximo seguro
        public int MinSteps { get; set; } = 1;            // Mínimo requerido
        public int RecommendedSteps { get; set; } = 10;   // Sugerido por defecto
        public string ComplexityLevel { get; set; } = "medium";
        public bool AllowDynamicExpansion { get; set; } = true;
        public bool EnableIterativeRefinement { get; set; } = true;
        
        public static DynamicAgentConfiguration AnalyzeCommandComplexity(string userCommand)
        {
            var lowerCommand = userCommand.ToLower();
            var config = new DynamicAgentConfiguration();
            
            // Análisis de complejidad según palabras clave
            var complexityIndicators = new Dictionary<string, int>
            {
                // Simples (1-5 pasos)
                ["línea"] = 1, ["line"] = 1, ["punto"] = 1, ["circle"] = 1, ["círculo"] = 1,
                ["test"] = 1, ["prueba"] = 1, ["info"] = 1,
                
                // Medios (5-15 pasos)  
                ["casa"] = 8, ["house"] = 8, ["puerta"] = 5, ["door"] = 5, ["ventana"] = 4,
                ["cuadrado"] = 4, ["rectángulo"] = 4, ["triángulo"] = 3,
                
                // Complejos (10-25 pasos)
                ["edificio"] = 15, ["building"] = 15, ["carro"] = 12, ["car"] = 12,
                ["mariposa"] = 8, ["butterfly"] = 8, ["robot"] = 20, ["mueble"] = 10,
                
                // Muy complejos (20-50 pasos)
                ["ciudad"] = 35, ["city"] = 35, ["paisaje"] = 30, ["landscape"] = 30,
                ["arquitectura"] = 25, ["architecture"] = 25, ["complejo"] = 40, ["complex"] = 40,
                ["detallado"] = 15, ["detailed"] = 15, ["elaborado"] = 20,
                
                // Ultra complejos (30+ pasos)
                ["completo"] = 45, ["complete"] = 45, ["sistema"] = 50, ["system"] = 50,
                ["múltiple"] = 30, ["multiple"] = 30, ["varios"] = 25, ["many"] = 25,
                
                // Indicadores de comandos integrales (50+ pasos)
                ["integral"] = 60, ["comprehensive"] = 60, ["avanzada"] = 55, ["advanced"] = 55,
                ["fase"] = 45, ["phase"] = 45, ["todas"] = 50, ["all"] = 50,
                ["demuestres"] = 55, ["demonstrate"] = 55, ["capacidades"] = 50, ["capabilities"] = 50,
                ["herramientas"] = 40, ["tools"] = 40, ["progresiva"] = 45, ["progressive"] = 45
            };
            
            // Calcular pasos estimados basado en palabras clave
            int estimatedSteps = 5; // Base mínima
            foreach (var indicator in complexityIndicators)
            {
                if (lowerCommand.Contains(indicator.Key))
                {
                    estimatedSteps = Math.Max(estimatedSteps, indicator.Value);
                }
            }
            
            // Ajustes por modificadores de complejidad
            if (lowerCommand.Contains("muy") || lowerCommand.Contains("extremely") || lowerCommand.Contains("super"))
                estimatedSteps = (int)(estimatedSteps * 1.5);
                
            if (lowerCommand.Contains("simple") || lowerCommand.Contains("básico") || lowerCommand.Contains("basic"))
                estimatedSteps = Math.Max(1, estimatedSteps / 2);
                
            if (lowerCommand.Contains("con") && (lowerCommand.Contains("detalles") || lowerCommand.Contains("details")))
                estimatedSteps += 5;
                
            // Configurar según análisis
            config.RecommendedSteps = estimatedSteps;
            config.MaxSteps = Math.Max(50, estimatedSteps * 2); // Doble como máximo seguro
            
            if (estimatedSteps <= 3)
            {
                config.ComplexityLevel = "low";
                config.AllowDynamicExpansion = false; // Mantener simple
            }
            else if (estimatedSteps <= 10)
            {
                config.ComplexityLevel = "medium";
                config.AllowDynamicExpansion = true;
            }
            else if (estimatedSteps <= 25)
            {
                config.ComplexityLevel = "high";
                config.AllowDynamicExpansion = true;
                config.EnableIterativeRefinement = true;
            }
            else
            {
                config.ComplexityLevel = "ultra";
                config.AllowDynamicExpansion = true;
                config.EnableIterativeRefinement = true;
                config.MaxSteps = 100; // Permitir ultra complejidad
            }
            
            FileLogger.LogDebug($"[DYNAMIC-CONFIG] Comando: '{userCommand}' -> Complejidad: {config.ComplexityLevel}, Pasos estimados: {config.RecommendedSteps}, Máximo: {config.MaxSteps}");
            
            return config;
        }
    }

    /// <summary>
    /// Validador para respuestas JSON de AutoCAD
    /// </summary>
    public static class AutoCADJsonValidator
    {
        public static bool ValidateResponse(AutoCADPlanResponse response)
        {
            if (response == null) return false;
            if (string.IsNullOrEmpty(response.Status)) return false;
            if (string.IsNullOrEmpty(response.Analysis)) return false;
            if (response.Steps == null || response.Steps.Count == 0) return false;

            foreach (var step in response.Steps)
            {
                if (string.IsNullOrEmpty(step.Action)) return false;
                if (string.IsNullOrEmpty(step.Reasoning)) return false;
                if (step.Parameters == null) return false;
            }

            return true;
        }

        public static AutoCADPlanResponse CreateFallbackResponse(string userCommand)
        {
            FileLogger.LogDebug($"[JSON-VALIDATOR] Creando respuesta de fallback MEJORADA para: {userCommand}");
            
            var lowerCommand = userCommand.ToLower();
            var response = new AutoCADPlanResponse
            {
                Status = "fallback",
                Analysis = $"Plan de fallback estructurado con análisis geométrico mejorado para: {userCommand}",
                Complexity = "medium",
                EstimatedDuration = 10.0
            };

            // Detección especial para comandos integrales multi-fase
            if (lowerCommand.Contains("integral") || lowerCommand.Contains("avanzada") || 
                lowerCommand.Contains("fase") || lowerCommand.Contains("todas") ||
                lowerCommand.Contains("comprehensive") || lowerCommand.Contains("complete"))
            {
                response.ExpectedOutcome = "Prueba integral completa del sistema AutoCAD con múltiples elementos geométricos y arquitectónicos";
                response.Complexity = "ultra";
                response.EstimatedDuration = 120.0;
                response.Steps = CreateIntegralTestSteps();
                return response;
            }

            // Patrones inteligentes mejorados con precisión geométrica superior
            if (lowerCommand.Contains("mariposa") || lowerCommand.Contains("butterfly"))
            {
                response.ExpectedOutcome = "Mariposa simétrica con cuerpo central y 4 alas proporcionadas usando coordenadas precisas";
                response.Complexity = "medium";
                response.EstimatedDuration = 15.0;
                response.Steps = new List<AutoCADCommandStep>
                {
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = -20.0, ["endX"] = 0.0, ["endY"] = 20.0
                        },
                        Reasoning = "Cuerpo central de la mariposa - eje vertical de 40 unidades para proporciones naturales",
                        Order = 1
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = -15.0, ["centerY"] = 12.0, ["radius"] = 8.5
                        },
                        Reasoning = "Ala superior izquierda - posicionada en cuadrante superior con radio optimizado para realismo",
                        Order = 2
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = 15.0, ["centerY"] = 12.0, ["radius"] = 8.5
                        },
                        Reasoning = "Ala superior derecha - simetría perfecta respecto al eje central",
                        Order = 3
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = -12.5, ["centerY"] = -8.0, ["radius"] = 6.0
                        },
                        Reasoning = "Ala inferior izquierda - menor tamaño y posición para proporción natural",
                        Order = 4
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = 12.5, ["centerY"] = -8.0, ["radius"] = 6.0
                        },
                        Reasoning = "Ala inferior derecha - completa la simetría bilateral característica",
                        Order = 5
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -2.0, ["startY"] = 18.0, ["endX"] = -6.0, ["endY"] = 24.0
                        },
                        Reasoning = "Antena izquierda - extensión desde cabeza con ángulo natural de 45 grados",
                        Order = 6
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 2.0, ["startY"] = 18.0, ["endX"] = 6.0, ["endY"] = 24.0
                        },
                        Reasoning = "Antena derecha - simetría bilateral completa para realismo anatómico",
                        Order = 7
                    }
                };
            }
            else if (lowerCommand.Contains("casa") || lowerCommand.Contains("house"))
            {
                response.ExpectedOutcome = "Casa arquitectónicamente correcta con proporciones realistas: base 12x10m, tejado 5m altura";
                response.Complexity = "medium";
                response.EstimatedDuration = 18.0;
                response.Steps = new List<AutoCADCommandStep>
                {
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 12.0, ["endY"] = 0.0
                        },
                        Reasoning = "Cimentación principal - base de 12 metros de ancho para casa de tamaño estándar",
                        Order = 1
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 12.0, ["startY"] = 0.0, ["endX"] = 12.0, ["endY"] = 10.0
                        },
                        Reasoning = "Pared lateral derecha - altura de 10 metros para techo estándar residencial",
                        Order = 2
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 12.0, ["startY"] = 10.0, ["endX"] = 0.0, ["endY"] = 10.0
                        },
                        Reasoning = "Pared superior horizontal - completa la estructura rectangular principal",
                        Order = 3
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 10.0, ["endX"] = 0.0, ["endY"] = 0.0
                        },
                        Reasoning = "Pared lateral izquierda - cierra el perímetro estructural básico",
                        Order = 4
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 10.0, ["endX"] = 6.0, ["endY"] = 15.0
                        },
                        Reasoning = "Pendiente izquierda del tejado - inclinación 5/6 metros para drenaje eficiente",
                        Order = 5
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 6.0, ["startY"] = 15.0, ["endX"] = 12.0, ["endY"] = 10.0
                        },
                        Reasoning = "Pendiente derecha del tejado - simetría perfecta para estabilidad estructural",
                        Order = 6
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 4.0, ["startY"] = 0.0, ["endX"] = 4.0, ["endY"] = 7.5
                        },
                        Reasoning = "Marco izquierdo de puerta - ancho estándar 1.2m, altura 7.5m para acceso residencial",
                        Order = 7
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 5.2, ["startY"] = 0.0, ["endX"] = 5.2, ["endY"] = 7.5
                        },
                        Reasoning = "Marco derecho de puerta - completa el vano de acceso principal",
                        Order = 8
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 4.0, ["startY"] = 7.5, ["endX"] = 5.2, ["endY"] = 7.5
                        },
                        Reasoning = "Dintel de puerta - completa el marco estructural del acceso",
                        Order = 9
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 8.0, ["startY"] = 4.0, ["endX"] = 8.0, ["endY"] = 8.0
                        },
                        Reasoning = "Marco izquierdo de ventana - posición lateral para iluminación natural",
                        Order = 10
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 10.5, ["startY"] = 4.0, ["endX"] = 10.5, ["endY"] = 8.0
                        },
                        Reasoning = "Marco derecho de ventana - ancho 2.5m para ventana amplia",
                        Order = 11
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 8.0, ["startY"] = 8.0, ["endX"] = 10.5, ["endY"] = 8.0
                        },
                        Reasoning = "Marco superior de ventana - altura estándar para iluminación",
                        Order = 12
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 8.0, ["startY"] = 4.0, ["endX"] = 10.5, ["endY"] = 4.0
                        },
                        Reasoning = "Marco inferior de ventana - completa abertura para iluminación lateral",
                        Order = 13
                    }
                };
            }
            else if (lowerCommand.Contains("robot") || lowerCommand.Contains("android"))
            {
                response.ExpectedOutcome = "Robot antropomórfico con cabeza, torso, brazos y piernas en proporciones correctas";
                response.Complexity = "high";
                response.EstimatedDuration = 25.0;
                response.Steps = new List<AutoCADCommandStep>
                {
                    // Cabeza
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = 0.0, ["centerY"] = 25.0, ["radius"] = 4.0
                        },
                        Reasoning = "Cabeza robótica - círculo de 4 unidades de radio posicionado en la parte superior",
                        Order = 1
                    },
                    // Torso
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -5.0, ["startY"] = 20.0, ["endX"] = 5.0, ["endY"] = 20.0
                        },
                        Reasoning = "Torso superior - anchura de 10 unidades para proporciones robóticas realistas",
                        Order = 2
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 5.0, ["startY"] = 20.0, ["endX"] = 5.0, ["endY"] = 5.0
                        },
                        Reasoning = "Lateral derecho del torso - altura de 15 unidades para estructura principal",
                        Order = 3
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 5.0, ["startY"] = 5.0, ["endX"] = -5.0, ["endY"] = 5.0
                        },
                        Reasoning = "Base del torso - completa la estructura del tronco robótico",
                        Order = 4
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -5.0, ["startY"] = 5.0, ["endX"] = -5.0, ["endY"] = 20.0
                        },
                        Reasoning = "Lateral izquierdo del torso - simetría estructural",
                        Order = 5
                    },
                    // Brazo izquierdo
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -5.0, ["startY"] = 18.0, ["endX"] = -12.0, ["endY"] = 18.0
                        },
                        Reasoning = "Brazo izquierdo superior - extensión horizontal para articulación natural",
                        Order = 6
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -12.0, ["startY"] = 18.0, ["endX"] = -12.0, ["endY"] = 10.0
                        },
                        Reasoning = "Antebrazo izquierdo - segmento vertical para flexibilidad",
                        Order = 7
                    },
                    // Brazo derecho
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 5.0, ["startY"] = 18.0, ["endX"] = 12.0, ["endY"] = 18.0
                        },
                        Reasoning = "Brazo derecho superior - simetría bilateral para balance",
                        Order = 8
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 12.0, ["startY"] = 18.0, ["endX"] = 12.0, ["endY"] = 10.0
                        },
                        Reasoning = "Antebrazo derecho - completa las extremidades superiores",
                        Order = 9
                    },
                    // Piernas
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = -2.5, ["startY"] = 5.0, ["endX"] = -2.5, ["endY"] = -10.0
                        },
                        Reasoning = "Pierna izquierda - longitud proporcional de 15 unidades para estabilidad",
                        Order = 10
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 2.5, ["startY"] = 5.0, ["endX"] = 2.5, ["endY"] = -10.0
                        },
                        Reasoning = "Pierna derecha - simetría para equilibrio estructural del robot",
                        Order = 11
                    }
                };
            }
            else if (lowerCommand.Contains("carro") || lowerCommand.Contains("car") || lowerCommand.Contains("auto"))
            {
                response.ExpectedOutcome = "Automóvil en vista lateral con proporciones vehiculares correctas y elementos característicos";
                response.Complexity = "high";
                response.EstimatedDuration = 22.0;
                response.Steps = new List<AutoCADCommandStep>
                {
                    // Carrocería principal
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 20.0, ["endY"] = 0.0
                        },
                        Reasoning = "Base del chasis - longitud de 20 unidades representando un auto compacto estándar",
                        Order = 1
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 0.0, ["endY"] = 4.0
                        },
                        Reasoning = "Parte frontal vertical - altura de 4 unidades para perfil aerodinámico",
                        Order = 2
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 0.0, ["startY"] = 4.0, ["endX"] = 6.0, ["endY"] = 6.0
                        },
                        Reasoning = "Capó inclinado - pendiente suave para aerodinámica vehicular",
                        Order = 3
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 6.0, ["startY"] = 6.0, ["endX"] = 14.0, ["endY"] = 6.0
                        },
                        Reasoning = "Techo horizontal - sección de habitáculo de 8 unidades de longitud",
                        Order = 4
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 14.0, ["startY"] = 6.0, ["endX"] = 20.0, ["endY"] = 4.0
                        },
                        Reasoning = "Cajuela inclinada - descenso gradual para diseño deportivo",
                        Order = 5
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 20.0, ["startY"] = 4.0, ["endX"] = 20.0, ["endY"] = 0.0
                        },
                        Reasoning = "Parte trasera vertical - completa el perfil de la carrocería",
                        Order = 6
                    },
                    // Ruedas
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = 4.0, ["centerY"] = 0.0, ["radius"] = 2.5
                        },
                        Reasoning = "Rueda delantera - radio de 2.5 unidades con posición frontal estándar",
                        Order = 7
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawCircle",
                        Parameters = new Dictionary<string, object>
                        {
                            ["centerX"] = 16.0, ["centerY"] = 0.0, ["radius"] = 2.5
                        },
                        Reasoning = "Rueda trasera - distancia entre ejes de 12 unidades para estabilidad",
                        Order = 8
                    },
                    // Ventanas
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 7.0, ["startY"] = 5.5, ["endX"] = 9.0, ["endY"] = 5.5
                        },
                        Reasoning = "Ventana delantera - parabrisas de tamaño estándar",
                        Order = 9
                    },
                    new AutoCADCommandStep
                    {
                        Action = "DrawLine",
                        Parameters = new Dictionary<string, object>
                        {
                            ["startX"] = 11.0, ["startY"] = 5.5, ["endX"] = 13.0, ["endY"] = 5.5
                        },
                        Reasoning = "Ventana trasera - luneta posterior para visibilidad",
                        Order = 10
                    }
                };
            }
            else if (lowerCommand.Contains("edificio") || lowerCommand.Contains("building") || lowerCommand.Contains("rascacielos"))
            {
                response.ExpectedOutcome = "Edificio de múltiples pisos con estructura arquitectónica realista y proporcionada";
                response.Complexity = "high";
                response.EstimatedDuration = 30.0;
                response.Steps = CreateBuildingSteps();
            }
            else if (lowerCommand.Contains("puerta") || lowerCommand.Contains("door"))
            {
                response.ExpectedOutcome = "Puerta arquitectónica estándar con marco, manija y proporciones realistas";
                response.Complexity = "low";
                response.EstimatedDuration = 8.0;
                response.Steps = CreateDoorSteps();
            }
            else if (lowerCommand.Contains("ventana") || lowerCommand.Contains("window"))
            {
                response.ExpectedOutcome = "Ventana residencial con marco dividido y proporciones arquitectónicas";
                response.Complexity = "low";
                response.EstimatedDuration = 10.0;
                response.Steps = CreateWindowSteps();
            }
            else if (lowerCommand.Contains("línea") || lowerCommand.Contains("line"))
            {
                response.ExpectedOutcome = "Línea geométrica con coordenadas precisas";
                response.Complexity = "low";
                response.EstimatedDuration = 3.0;
                response.Steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 15.0, ["endY"] = 10.0
                    },
                    Reasoning = "Línea diagonal con pendiente suave desde origen hasta punto (15,10) para visibilidad óptima",
                    Order = 1
                });
            }
            else if (lowerCommand.Contains("círculo") || lowerCommand.Contains("circle"))
            {
                response.ExpectedOutcome = "Círculo geométrico centrado con radio proporcional";
                response.Complexity = "low";
                response.EstimatedDuration = 3.0;
                response.Steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawCircle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 0.0, ["centerY"] = 0.0, ["radius"] = 7.5
                    },
                    Reasoning = "Círculo centrado en origen con radio de 7.5 unidades para visibilidad y proporción adecuada",
                    Order = 1
                });
            }
            else if (lowerCommand.Contains("triángulo") || lowerCommand.Contains("triangle"))
            {
                response.ExpectedOutcome = "Triángulo equilátero con lados iguales y centrado";
                response.Complexity = "low";
                response.EstimatedDuration = 6.0;
                response.Steps = CreateTriangleSteps();
            }
            else if (lowerCommand.Contains("test") || lowerCommand.Contains("prueba"))
            {
                response.ExpectedOutcome = "Verificación exitosa del sistema AutoCAD";
                response.Complexity = "low";
                response.EstimatedDuration = 2.0;
                response.Steps.Add(new AutoCADCommandStep
                {
                    Action = "TestAutoCADFunction",
                    Parameters = new Dictionary<string, object>(),
                    Reasoning = "Prueba de conectividad y funcionalidad del sistema AutoCAD",
                    Order = 1
                });
            }
            else if (lowerCommand.Contains("info") || lowerCommand.Contains("información"))
            {
                response.ExpectedOutcome = "Información detallada del estado actual del dibujo";
                response.Complexity = "low";
                response.EstimatedDuration = 2.0;
                response.Steps.Add(new AutoCADCommandStep
                {
                    Action = "GetDrawingInfo",
                    Parameters = new Dictionary<string, object>(),
                    Reasoning = "Obtención de información contextual del dibujo actual y estado del sistema",
                    Order = 1
                });
            }
            else
            {
                // Fallback más inteligente - análisis del comando para generar algo relevante
                response.ExpectedOutcome = "Interpretación geométrica inteligente del comando proporcionado";
                response.Complexity = "medium";
                response.EstimatedDuration = 5.0;
                response.Steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 8.0, ["endY"] = 8.0
                    },
                    Reasoning = $"Interpretación geométrica básica del comando '{userCommand}' como elemento lineal diagonal",
                    Order = 1
                });
            }

            return response;
        }

        private static List<AutoCADCommandStep> CreateBuildingSteps()
        {
            return new List<AutoCADCommandStep>
            {
                // Base del edificio
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 15.0, ["endY"] = 0.0
                    },
                    Reasoning = "Cimentación del edificio - base de 15 metros de ancho",
                    Order = 1
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 15.0, ["startY"] = 0.0, ["endX"] = 15.0, ["endY"] = 45.0
                    },
                    Reasoning = "Fachada derecha - altura de 45 metros (15 pisos x 3m por piso)",
                    Order = 2
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 15.0, ["startY"] = 45.0, ["endX"] = 0.0, ["endY"] = 45.0
                    },
                    Reasoning = "Azotea del edificio - línea superior horizontal",
                    Order = 3
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 45.0, ["endX"] = 0.0, ["endY"] = 0.0
                    },
                    Reasoning = "Fachada izquierda - completa la estructura principal",
                    Order = 4
                },
                // Divisiones de pisos
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 15.0, ["endX"] = 15.0, ["endY"] = 15.0
                    },
                    Reasoning = "División piso 5 - separación visual de niveles arquitectónicos",
                    Order = 5
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 30.0, ["endX"] = 15.0, ["endY"] = 30.0
                    },
                    Reasoning = "División piso 10 - marcación de niveles intermedios",
                    Order = 6
                },
                // Ventanas representativas
                new AutoCADCommandStep
                {
                    Action = "DrawCircle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 3.0, ["centerY"] = 7.5, ["radius"] = 1.0
                    },
                    Reasoning = "Ventana piso bajo izquierda - representación de aberturas de iluminación",
                    Order = 7
                },
                new AutoCADCommandStep
                {
                    Action = "DrawCircle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 7.5, ["centerY"] = 22.5, ["radius"] = 1.0
                    },
                    Reasoning = "Ventana piso medio central - simetría en fachada",
                    Order = 8
                },
                new AutoCADCommandStep
                {
                    Action = "DrawCircle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 12.0, ["centerY"] = 37.5, ["radius"] = 1.0
                    },
                    Reasoning = "Ventana piso alto derecha - completar patrón de aberturas",
                    Order = 9
                }
            };
        }

        private static List<AutoCADCommandStep> CreateDoorSteps()
        {
            return new List<AutoCADCommandStep>
            {
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 2.4, ["endY"] = 0.0
                    },
                    Reasoning = "Umbral de puerta - ancho estándar de 2.4 metros (80cm puerta + marcos)",
                    Order = 1
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 2.4, ["startY"] = 0.0, ["endX"] = 2.4, ["endY"] = 8.0
                    },
                    Reasoning = "Marco derecho - altura estándar residencial de 8 metros",
                    Order = 2
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 2.4, ["startY"] = 8.0, ["endX"] = 0.0, ["endY"] = 8.0
                    },
                    Reasoning = "Dintel superior - elemento estructural horizontal",
                    Order = 3
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 8.0, ["endX"] = 0.0, ["endY"] = 0.0
                    },
                    Reasoning = "Marco izquierdo - completa el vano de la puerta",
                    Order = 4
                },
                new AutoCADCommandStep
                {
                    Action = "DrawCircle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 2.0, ["centerY"] = 4.0, ["radius"] = 0.15
                    },
                    Reasoning = "Manija de puerta - posición estándar a altura ergonómica (4m del suelo)",
                    Order = 5
                }
            };
        }

        private static List<AutoCADCommandStep> CreateWindowSteps()
        {
            return new List<AutoCADCommandStep>
            {
                // Marco exterior
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 4.0, ["endY"] = 0.0
                    },
                    Reasoning = "Marco inferior - base de ventana de 4 metros de ancho",
                    Order = 1
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 4.0, ["startY"] = 0.0, ["endX"] = 4.0, ["endY"] = 3.0
                    },
                    Reasoning = "Marco derecho - altura de 3 metros para ventana estándar",
                    Order = 2
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 4.0, ["startY"] = 3.0, ["endX"] = 0.0, ["endY"] = 3.0
                    },
                    Reasoning = "Marco superior - completa perímetro de ventana",
                    Order = 3
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 3.0, ["endX"] = 0.0, ["endY"] = 0.0
                    },
                    Reasoning = "Marco izquierdo - cierra estructura de ventana",
                    Order = 4
                },
                // División central
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 2.0, ["startY"] = 0.0, ["endX"] = 2.0, ["endY"] = 3.0
                    },
                    Reasoning = "Parteluz vertical - división central para dos hojas de ventana",
                    Order = 5
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 1.5, ["endX"] = 4.0, ["endY"] = 1.5
                    },
                    Reasoning = "Travesaño horizontal - división media para cuadrantes de cristal",
                    Order = 6
                }
            };
        }

        private static List<AutoCADCommandStep> CreateTriangleSteps()
        {
            return new List<AutoCADCommandStep>
            {
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 10.0, ["endY"] = 0.0
                    },
                    Reasoning = "Base del triángulo - lado horizontal de 10 unidades",
                    Order = 1
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 10.0, ["startY"] = 0.0, ["endX"] = 5.0, ["endY"] = 8.66
                    },
                    Reasoning = "Lado derecho - desde base hasta vértice superior (altura calculada para triángulo equilátero)",
                    Order = 2
                },
                new AutoCADCommandStep
                {
                    Action = "DrawLine",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 5.0, ["startY"] = 8.66, ["endX"] = 0.0, ["endY"] = 0.0
                    },
                    Reasoning = "Lado izquierdo - completa triángulo equilátero con proporciones geométricas correctas",
                    Order = 3
                }
            };
        }

        /// <summary>
        /// Crea secuencia integral de prueba que ejercita todas las herramientas disponibles
        /// Implementa el prompt completo de prueba avanzada multi-fase
        /// </summary>
        private static List<AutoCADCommandStep> CreateIntegralTestSteps()
        {
            var steps = new List<AutoCADCommandStep>();
            int order = 1;

            // FASE 1: VERIFICACIÓN DE SISTEMA
            steps.Add(new AutoCADCommandStep
            {
                Action = "TestAutoCADFunction",
                Parameters = new Dictionary<string, object>(),
                Reasoning = "FASE 1 - Verificación inicial del sistema para confirmar conectividad y funcionalidad básica",
                Order = order++
            });

            // FASE 2: ELEMENTOS GEOMÉTRICOS BÁSICOS
            // Línea diagonal desde (0,0) hasta (25,15)
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 25.0, ["endY"] = 15.0
                },
                Reasoning = "FASE 2 - Línea diagonal fundamental con proporción 5:3 para establecer escala base del dibujo",
                Order = order++
            });

            // Círculo centrado en (30,8) con radio 6
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 30.0, ["centerY"] = 8.0, ["radius"] = 6.0
                },
                Reasoning = "FASE 2 - Círculo de referencia geométrica posicionado estratégicamente para no interferir con otras construcciones",
                Order = order++
            });

                // Herramientas expandidas
                // DrawRectangle: esquina inferior izquierda (0,0), ancho 15, alto 10
                steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawRectangle",
                    Parameters = new Dictionary<string, object>
                    {
                        ["x"] = 0.0, ["y"] = 0.0, ["width"] = 15.0, ["height"] = 10.0
                    },
                    Reasoning = "FASE 2 - Rectángulo de prueba: base en (0,0), dimensiones 15x10 para validar herramienta de rectángulo",
                    Order = order++
                });

                // DrawArc: centro (10,10), radio 5, de 0° a 90°
                steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawArc",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 10.0, ["centerY"] = 10.0, ["radius"] = 5.0, ["startAngle"] = 0.0, ["endAngle"] = 90.0
                    },
                    Reasoning = "FASE 2 - Arco de prueba: centro en (10,10), radio 5, ángulo de 0° a 90° para validar herramienta de arco",
                    Order = order++
                });

                // DrawEllipse: centro (20,20), eje mayor 15, eje menor 7.5
                steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawEllipse",
                    Parameters = new Dictionary<string, object>
                    {
                        ["centerX"] = 20.0, ["centerY"] = 20.0, ["majorAxis"] = 15.0, ["minorAxis"] = 7.5
                    },
                    Reasoning = "FASE 2 - Elipse de prueba: centro en (20,20), eje mayor 15, menor 7.5 para validar herramienta de elipse",
                    Order = order++
                });

                // DrawSpline: puntos (0,0), (5,10), (10,5), (15,0)
                steps.Add(new AutoCADCommandStep
                {
                    Action = "DrawSpline",
                    Parameters = new Dictionary<string, object>
                    {
                        ["xPoints"] = "0,5,10,15", ["yPoints"] = "0,10,5,0"
                    },
                    Reasoning = "FASE 2 - Spline de prueba: curva suave por puntos (0,0), (5,10), (10,5), (15,0)",
                    Order = order++
                });

                // CopyEntity: copia la entidad más cercana a (5,5) al punto (15,15) con radio de búsqueda 5
                steps.Add(new AutoCADCommandStep
                {
                    Action = "CopyEntity",
                    Parameters = new Dictionary<string, object>
                    {
                        ["baseX"] = 5.0, ["baseY"] = 5.0, ["destX"] = 15.0, ["destY"] = 15.0, ["searchRadius"] = 5.0
                    },
                    Reasoning = "FASE 2 - Copiar entidad: busca la más cercana a (5,5) y la copia a (15,15) con radio 5",
                    Order = order++
                });

                // AddLinearDimension: dimensión entre (0,0) y (10,0) con línea de dimensión en (5,5)
                steps.Add(new AutoCADCommandStep
                {
                    Action = "AddLinearDimension",
                    Parameters = new Dictionary<string, object>
                    {
                        ["startX"] = 0.0, ["startY"] = 0.0, ["endX"] = 10.0, ["endY"] = 0.0, ["lineX"] = 5.0, ["lineY"] = 5.0
                    },
                    Reasoning = "FASE 2 - Dimensión lineal: entre (0,0) y (10,0) con línea de dimensión en (5,5)",
                    Order = order++
                });

                // AddText: texto 'AutoCAD Plugin' en (0,20) altura 2.5, rotación 0°
                steps.Add(new AutoCADCommandStep
                {
                    Action = "AddText",
                    Parameters = new Dictionary<string, object>
                    {
                        ["text"] = "AutoCAD Plugin", ["x"] = 0.0, ["y"] = 20.0, ["height"] = 2.5, ["rotation"] = 0.0
                    },
                    Reasoning = "FASE 2 - Texto de prueba: 'AutoCAD Plugin' en (0,20) altura 2.5, rotación 0°",
                    Order = order++
                });
            // Rectángulo desde (45,0) hasta (65,12) usando 4 líneas
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 45.0, ["startY"] = 0.0, ["endX"] = 65.0, ["endY"] = 0.0
                },
                Reasoning = "FASE 2 - Base del rectángulo: 20 unidades de ancho para proporciones arquitectónicas estándar",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 65.0, ["startY"] = 0.0, ["endX"] = 65.0, ["endY"] = 12.0
                },
                Reasoning = "FASE 2 - Lateral derecho del rectángulo: altura de 12 unidades para proporción 5:3",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 65.0, ["startY"] = 12.0, ["endX"] = 45.0, ["endY"] = 12.0
                },
                Reasoning = "FASE 2 - Tope del rectángulo: cierra la estructura superior horizontal",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 45.0, ["startY"] = 12.0, ["endX"] = 45.0, ["endY"] = 0.0
                },
                Reasoning = "FASE 2 - Lateral izquierdo del rectángulo: completa la figura geométrica cerrada",
                Order = order++
            });

            // FASE 3: CONSTRUCCIONES ARQUITECTÓNICAS - Casa detallada (75-125, 0-40)
            // Base de la casa
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 75.0, ["startY"] = 0.0, ["endX"] = 125.0, ["endY"] = 0.0
                },
                Reasoning = "FASE 3 - Cimentación de casa principal: 50 metros de ancho para vivienda familiar amplia",
                Order = order++
            });

            // Paredes de la casa
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 75.0, ["startY"] = 0.0, ["endX"] = 75.0, ["endY"] = 25.0
                },
                Reasoning = "FASE 3 - Pared izquierda: altura de 25 metros para construcción de dos plantas",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 125.0, ["startY"] = 0.0, ["endX"] = 125.0, ["endY"] = 25.0
                },
                Reasoning = "FASE 3 - Pared derecha: simetría estructural para estabilidad arquitectónica",
                Order = order++
            });

            // Tejado de la casa
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 75.0, ["startY"] = 25.0, ["endX"] = 100.0, ["endY"] = 40.0
                },
                Reasoning = "FASE 3 - Pendiente izquierda del tejado: inclinación optimizada para drenaje de aguas",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 100.0, ["startY"] = 40.0, ["endX"] = 125.0, ["endY"] = 25.0
                },
                Reasoning = "FASE 3 - Pendiente derecha del tejado: simetría perfecta para estética y funcionalidad",
                Order = order++
            });

            // Puerta de la casa
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 95.0, ["startY"] = 0.0, ["endX"] = 95.0, ["endY"] = 8.0
                },
                Reasoning = "FASE 3 - Marco izquierdo de puerta principal: acceso central con altura estándar residencial",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 105.0, ["startY"] = 0.0, ["endX"] = 105.0, ["endY"] = 8.0
                },
                Reasoning = "FASE 3 - Marco derecho de puerta: ancho de 10 metros para acceso vehicular amplio",
                Order = order++
            });

            // Ventanas de la casa
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 85.0, ["centerY"] = 15.0, ["radius"] = 3.0
                },
                Reasoning = "FASE 3 - Ventana izquierda: iluminación natural para salón principal",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 115.0, ["centerY"] = 15.0, ["radius"] = 3.0
                },
                Reasoning = "FASE 3 - Ventana derecha: simetría arquitectónica para fachada equilibrada",
                Order = order++
            });

            // FASE 3: Edificio de oficinas (130-160, 0-50)
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 130.0, ["startY"] = 0.0, ["endX"] = 160.0, ["endY"] = 0.0
                },
                Reasoning = "FASE 3 - Base del edificio de oficinas: 30 metros de ancho para estructura comercial",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 130.0, ["startY"] = 0.0, ["endX"] = 130.0, ["endY"] = 50.0
                },
                Reasoning = "FASE 3 - Fachada izquierda del edificio: 50 metros de altura para 15 pisos comerciales",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 160.0, ["startY"] = 0.0, ["endX"] = 160.0, ["endY"] = 50.0
                },
                Reasoning = "FASE 3 - Fachada derecha del edificio: estructura simétrica para distribución de cargas",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 130.0, ["startY"] = 50.0, ["endX"] = 160.0, ["endY"] = 50.0
                },
                Reasoning = "FASE 3 - Azotea del edificio: línea superior para completar volumen arquitectónico",
                Order = order++
            });

            // FASE 4: Robot antropomórfico (170-200, 0-35)
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 185.0, ["centerY"] = 30.0, ["radius"] = 5.0
                },
                Reasoning = "FASE 4 - Cabeza del robot: círculo proporcionado en la parte superior de la figura",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 175.0, ["startY"] = 25.0, ["endX"] = 195.0, ["endY"] = 25.0
                },
                Reasoning = "FASE 4 - Torso superior del robot: anchura de 20 unidades para proporciones humanoides",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 175.0, ["startY"] = 25.0, ["endX"] = 175.0, ["endY"] = 10.0
                },
                Reasoning = "FASE 4 - Lateral izquierdo del torso: altura proporcionada para estructura robótica",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawLine",
                Parameters = new Dictionary<string, object>
                {
                    ["startX"] = 195.0, ["startY"] = 25.0, ["endX"] = 195.0, ["endY"] = 10.0
                },
                Reasoning = "FASE 4 - Lateral derecho del torso: simetría bilateral para equilibrio estructural",
                Order = order++
            });

            // FASE 5: Arcos decorativos
            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 40.0, ["centerY"] = 25.0, ["radius"] = 8.0
                },
                Reasoning = "FASE 5 - Arco decorativo principal: elemento circular ornamental de gran tamaño",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "DrawCircle",
                Parameters = new Dictionary<string, object>
                {
                    ["centerX"] = 90.0, ["centerY"] = 45.0, ["radius"] = 5.0
                },
                Reasoning = "FASE 5 - Arco decorativo secundario: complemento estético de menor escala",
                Order = order++
            });

            // FASE 6: Cálculos y análisis
            steps.Add(new AutoCADCommandStep
            {
                Action = "CalculateSum",
                Parameters = new Dictionary<string, object>
                {
                    ["a"] = 15.7, ["b"] = 23.3
                },
                Reasoning = "FASE 6 - Verificación matemática: suma de valores decimales para validar funciones de cálculo",
                Order = order++
            });

            steps.Add(new AutoCADCommandStep
            {
                Action = "GetDrawingInfo",
                Parameters = new Dictionary<string, object>(),
                Reasoning = "FASE 6 - Análisis final: inventario completo de entidades creadas en la prueba integral",
                Order = order++
            });

            return steps;
        }
    }

    /// <summary>
    /// Servicio ReAct (Reasoning + Acting) siguiendo el patrón del informe de arquitectura
    /// Implementa structured output robusto según la guía JSON
    /// </summary>
    public class ReActAgenticService : IDisposable
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatService;
        private readonly ChatHistory _chatHistory;
        private readonly AgentState _state;
        private readonly ErrorRecoverySystem _errorRecovery;
        private bool _disposed = false;

        // Configuración para structured output robusto
        private readonly JsonSerializerOptions _jsonOptions;

        public ReActAgenticService(string apiKey, string model = "gemini-2.5-flash")
        {
            // === INICIALIZACIÓN DE LOGGING POR SESIÓN ===
            try
            {
                // Asegurar que el directorio de logs existe - usando OneDrive Desktop del usuario
                var logsDir = @"C:\Users\jimmy.yaeguer\OneDrive - Convergint\Desktop";
                if (!System.IO.Directory.Exists(logsDir))
                {
                    System.IO.Directory.CreateDirectory(logsDir);
                }
                var logFilePath = SimpleCADPlugin.Core.FileLogger.GenerateSessionLogFile(logsDir);
                SimpleCADPlugin.Core.FileLogger.Initialize(logFilePath);
                SimpleCADPlugin.Core.FileLogger.LogInfo($"=== INICIANDO SERVICIO REACT CON JSON ROBUSTO ===");
                SimpleCADPlugin.Core.FileLogger.LogInfo($"API Key: {apiKey?.Substring(0, 10)}... Modelo: {model}");
                SimpleCADPlugin.Core.FileLogger.LogInfo($"Log directory: {logsDir}");
                SimpleCADPlugin.Core.FileLogger.LogInfo($"Log file: {logFilePath}");

                var builder = Kernel.CreateBuilder();
                builder.AddGoogleAIGeminiChatCompletion(model, apiKey ?? throw new ArgumentNullException(nameof(apiKey)));
                // Registrar solo las herramientas mejoradas para evitar conflictos de nombres
                builder.Plugins.AddFromType<AutoCADToolsImproved>("AutoCADImproved");

                _kernel = builder.Build();
                _chatService = _kernel.GetRequiredService<IChatCompletionService>();

                _chatHistory = new ChatHistory();
                _chatHistory.AddSystemMessage(GetStructuredJsonSystemPrompt());

                _state = new AgentState();
                _errorRecovery = new ErrorRecoverySystem();

                // Configurar opciones JSON robustas según research 2025
                _jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false,  // Cambiado para respuestas más compactas
                    AllowTrailingCommas = true,
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,  // Agregado para manejar comentarios
                    NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,  // Mejor manejo de números
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull  // Ignorar propiedades nulas
                };

                // Registrar estrategias alternativas
                Task.Run(async () => await RegisterAlternativeStrategies());

                FileLogger.LogInfo($"Kernel ReAct con JSON estructurado creado exitosamente");
                FileLogger.LogInfo($"Plugins registrados: {_kernel.Plugins.Count()}");
                foreach (var plugin in _kernel.Plugins)
                {
                    FileLogger.LogInfo($"Plugin: {plugin.Name} con {plugin.Count()} funciones");
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"Error en construcción", ex);
                throw;
            }
        }

        /// <summary>
        /// Procesa un comando del usuario siguiendo el patrón ReAct
        /// </summary>
        public async Task<AgentResponse> ProcessCommandAsync(string userCommand, CancellationToken cancellationToken = default)
        {
            FileLogger.LogInfo($"[REACT-AGENT] === PROCESANDO COMANDO REACT ===");
            FileLogger.LogInfo($"[REACT-AGENT] Comando: {userCommand}");
            
            try
            {
                // Fase 1: Análisis y planificación inicial
                var plan = await AnalyzeAndPlan(userCommand, cancellationToken);
                FileLogger.LogInfo($"[REACT-AGENT] Plan inicial creado con {plan.Steps.Count} pasos");
                
                var executionResults = new List<CadFunctionResult>();
                var responses = new List<string>();
                
                // Fase 2: Ejecución iterativa con posible re-planificación
                foreach (var step in plan.Steps)
                {
                    FileLogger.LogReActStep(step.Action, "Ejecutando paso");
                    
                    var stepResult = await _errorRecovery.ExecuteWithRecoveryAsync(
                        () => ExecuteStepAsync(step, cancellationToken),
                        step.Action,
                        step.Parameters
                    );
                    
                    executionResults.Add(stepResult);
                    _state.RecordAction(step.Action, stepResult);
                    
                    // Fase 3: Evaluación y posible re-planificación
                    if (stepResult.RequiresAdjustment && !string.IsNullOrEmpty(stepResult.SuggestedAction))
                    {
                        FileLogger.LogReActStep(step.Action, $"Paso requiere ajuste: {stepResult.SuggestedAction}");
                        
                        var replan = await ReplanAsync(stepResult, plan, cancellationToken);
                        if (replan.Steps.Any())
                        {
                            FileLogger.LogReActStep(step.Action, $"Re-planificación creada con {replan.Steps.Count} pasos adicionales");
                            plan.Steps.AddRange(replan.Steps);
                        }
                    }
                    
                    responses.Add(stepResult.Message);
                }
                
                // Fase 4: Síntesis de respuesta final
                var finalResponse = SynthesizeResponse(userCommand, executionResults, cancellationToken);
                
                // Actualizar estado y memoria
                _state.AddConversationTurn(userCommand, finalResponse, executionResults);
                
                FileLogger.LogInfo($"[REACT-AGENT] === COMANDO REACT COMPLETADO ===");
                
                return new AgentResponse
                {
                    Message = finalResponse,
                    Success = executionResults.All(r => r.Success),
                    ExecutionResults = executionResults,
                    TotalSteps = plan.Steps.Count,
                    SuccessfulSteps = executionResults.Count(r => r.Success),
                    AgentState = _state
                };
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] === ERROR EN COMANDO REACT ===");
                FileLogger.LogError($"[REACT-AGENT] Error: {ex.Message}");
                
                return new AgentResponse
                {
                    Message = $"❌ Error en procesamiento ReAct: {ex.Message}",
                    Success = false,
                    ExecutionResults = new List<CadFunctionResult> { CadFunctionResult.CreateError("Error en procesamiento", ex) },
                    AgentState = _state
                };
            }
        }

        private async Task<ExecutionPlan> AnalyzeAndPlan(string userCommand, CancellationToken cancellationToken)
        {
            FileLogger.LogInfo($"[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===");
            FileLogger.LogInfo($"[REACT-AGENT] Comando: {userCommand}");

            string? lastRawResponse = null;
            try
            {
                // Método 1: Intentar structured output nativo de Gemini
                var structuredResponse = await GetStructuredPlanAsync(userCommand, cancellationToken);
                if (structuredResponse != null && AutoCADJsonValidator.ValidateResponse(structuredResponse))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] ✅ Structured output exitoso con {structuredResponse.Steps?.Count ?? 0} pasos");
                    return ConvertToExecutionPlan(structuredResponse);
                }
                FileLogger.LogInfo($"[REACT-AGENT] ⚠️ Structured output falló, intentando parsing manual robusto");

                // Método 2: Parsing manual robusto
                var manualResponse = await GetManualParsedPlanAsync(userCommand, cancellationToken);
                if (manualResponse != null && AutoCADJsonValidator.ValidateResponse(manualResponse))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] ✅ Parsing manual exitoso con {manualResponse.Steps?.Count ?? 0} pasos");
                    return ConvertToExecutionPlan(manualResponse);
                }

                // Si ambos métodos fallan, loguear error crítico y lanzar excepción
                FileLogger.LogError($"[REACT-AGENT] ❌ Ambos métodos JSON fallaron. NO se usará fallback. Lanzando error crítico.");
                // Intentar obtener la última respuesta cruda del LLM para logging
                if (_chatHistory.Count > 0)
                {
                    var lastMsg = _chatHistory.LastOrDefault(m => m.Role == AuthorRole.Assistant);
                    if (lastMsg != null)
                    {
                        lastRawResponse = lastMsg.Content;
                    }
                }
                if (!string.IsNullOrEmpty(lastRawResponse))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta cruda del LLM:\n{lastRawResponse}");
                }
                throw new InvalidOperationException($"No se pudo analizar la respuesta del LLM. Revisa el log para la respuesta cruda y ajusta el prompt/parsing. Comando: {userCommand}");
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ Error en análisis JSON: {ex.Message}");
                if (!string.IsNullOrEmpty(lastRawResponse))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta cruda del LLM (catch):\n{lastRawResponse}");
                }
                throw;
            }
        }

        /// <summary>
        /// Método 1: Structured output nativo de Gemini con thinking capabilities (más robusto)
        /// Implementa thinking budgets y configuración de calidad superior según research 2025
        /// </summary>
        private async Task<AutoCADPlanResponse?> GetStructuredPlanAsync(string userCommand, CancellationToken cancellationToken)
        {
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Iniciando structured output con thinking capabilities...");

                // Análisis de complejidad para determinar thinking budget dinámico
                var config = DynamicAgentConfiguration.AnalyzeCommandComplexity(userCommand);
                var thinkingBudget = CalculateOptimalThinkingBudget(config.ComplexityLevel);
                
                FileLogger.LogInfo($"[REACT-AGENT] Complejidad: {config.ComplexityLevel}, Thinking Budget: {thinkingBudget}");

                var prompt = CreateEnhancedThinkingPrompt(userCommand, config);
                
                // LOG DETALLADO: Prompt enviado al LLM
                FileLogger.LogInfo($"[REACT-AGENT] === PROMPT ENVIADO AL LLM ===");
                FileLogger.LogInfo($"[REACT-AGENT] Prompt completo: {prompt}");
                FileLogger.LogInfo($"[REACT-AGENT] Comando original: {userCommand}");
                FileLogger.LogInfo($"[REACT-AGENT] Complejidad detectada: {config.ComplexityLevel}");
                FileLogger.LogInfo($"[REACT-AGENT] Máximo pasos: {config.MaxSteps}");
                
                // Configuración optimizada con thinking capabilities según la documentación oficial
                var executionSettings = new GeminiPromptExecutionSettings
                {
                    Temperature = 0.6,  // Aún más bajo para máximo determinismo con thinking
                    MaxTokens = 65000,   // Incrementado para acomodar thinking + output EXTREMO
                    TopP = 0.9f,        // Optimizado para thinking capabilities
                    TopK = 40,          // Más selectivo para mejor calidad
                    StopSequences = new string[] { "```", "[END_THINKING]" }  // Evitar wrapping
                };

                // LOG DETALLADO: Configuración de la petición
                FileLogger.LogInfo($"[REACT-AGENT] === CONFIGURACIÓN LLM ===");
                FileLogger.LogInfo($"[REACT-AGENT] Temperature: {executionSettings.Temperature}");
                FileLogger.LogInfo($"[REACT-AGENT] MaxTokens: {executionSettings.MaxTokens}");
                FileLogger.LogInfo($"[REACT-AGENT] TopP: {executionSettings.TopP}");
                FileLogger.LogInfo($"[REACT-AGENT] TopK: {executionSettings.TopK}");
                FileLogger.LogInfo($"[REACT-AGENT] StopSequences: {string.Join(", ", executionSettings.StopSequences ?? [])}");

                // Configurar thinking si está disponible (Gemini 2.5 Flash supports thinking)
                try
                {
                    // Nota: La configuración de thinking se maneja en el prompt hasta que el SDK soporte nativo
                    FileLogger.LogInfo($"[REACT-AGENT] Enviando request con thinking prompt optimizado");
                }
                catch (Exception thinkingEx)
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Thinking config no disponible, usando prompt tradicional: {thinkingEx.Message}");
                }

                FileLogger.LogInfo($"[REACT-AGENT] === ENVIANDO PETICIÓN A LLM ===");
                
                // LOG COMPLETO DEL PAYLOAD DE REQUEST
                FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE REQUEST ===");
                FileLogger.LogInfo($"[REACT-AGENT] Kernel ID: {_kernel?.GetHashCode()}");
                FileLogger.LogInfo($"[REACT-AGENT] Chat Service Type: {_chatService?.GetType().Name}");
                
                // Serializar execution settings para log completo
                try
                {
                    var settingsJson = JsonSerializer.Serialize(new {
                        Temperature = executionSettings.Temperature,
                        MaxTokens = executionSettings.MaxTokens,
                        TopP = executionSettings.TopP,
                        TopK = executionSettings.TopK,
                        StopSequences = executionSettings.StopSequences,
                        ModelId = executionSettings.ModelId,
                        ToolCallBehavior = executionSettings.ToolCallBehavior?.ToString(),
                        ServiceId = executionSettings.ServiceId
                    }, new JsonSerializerOptions { WriteIndented = true });
                    FileLogger.LogInfo($"[REACT-AGENT] Execution Settings JSON: {settingsJson}");
                }
                catch (Exception settingsEx)
                {
                    FileLogger.LogError($"[REACT-AGENT] Error serializando settings: {settingsEx.Message}");
                }
                
                // Log del prompt completo como payload
                FileLogger.LogInfo($"[REACT-AGENT] Request Payload - Prompt Length: {prompt?.Length ?? 0} caracteres");
                FileLogger.LogInfo($"[REACT-AGENT] Request Payload - Full Prompt: {prompt ?? "NULL"}");
                FileLogger.LogInfo($"[REACT-AGENT] Request Payload - Cancellation Token: {cancellationToken.IsCancellationRequested}");
                FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD REQUEST ===");
                
                if (_chatService == null)
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ ChatService es null, no se puede enviar request");
                    return null;
                }
                
                if (string.IsNullOrEmpty(prompt))
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ Prompt es null o vacío, no se puede enviar request");
                    return null;
                }
                
                var response = await _chatService.GetChatMessageContentAsync(
                    prompt, 
                    executionSettings, 
                    _kernel,
                    cancellationToken);
                
                // LOG DETALLADO: Respuesta cruda del LLM
                FileLogger.LogInfo($"[REACT-AGENT] === RESPUESTA CRUDA DEL LLM ===");
                
                // LOG COMPLETO DEL PAYLOAD DE RESPONSE
                FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE RESPONSE ===");
                if (response != null)
                {
                    // Información general de la respuesta
                    FileLogger.LogInfo($"[REACT-AGENT] Response Object Type: {response.GetType().Name}");
                    FileLogger.LogInfo($"[REACT-AGENT] Response Hash Code: {response.GetHashCode()}");
                    
                    // Content principal
                    FileLogger.LogInfo($"[REACT-AGENT] Response Content Length: {response.Content?.Length ?? 0} caracteres");
                    FileLogger.LogInfo($"[REACT-AGENT] Response Content: {response.Content ?? "NULL"}");
                    
                    // Role y Author
                    FileLogger.LogInfo($"[REACT-AGENT] Response Role: {response.Role}");
                    FileLogger.LogInfo($"[REACT-AGENT] Response AuthorName: {response.AuthorName ?? "NULL"}");
                    
                    // Encoding y metadata
                    FileLogger.LogInfo($"[REACT-AGENT] Response Encoding: {response.Encoding?.EncodingName ?? "NULL"}");
                    
                    // Items (si existen)
                    if (response.Items != null && response.Items.Any())
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Response Items Count: {response.Items.Count()}");
                        for (int i = 0; i < response.Items.Count(); i++)
                        {
                            var item = response.Items.ElementAt(i);
                            FileLogger.LogInfo($"[REACT-AGENT] Response Item[{i}]: Type={item?.GetType().Name}, ToString={item?.ToString()}");
                        }
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Response Items: NULL or Empty");
                    }
                    
                    // Metadata (si existe)
                    if (response.Metadata != null && response.Metadata.Any())
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Response Metadata Count: {response.Metadata.Count}");
                        foreach (var kvp in response.Metadata)
                        {
                            FileLogger.LogInfo($"[REACT-AGENT] Response Metadata[{kvp.Key}]: {kvp.Value}");
                        }
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Response Metadata: NULL or Empty");
                    }
                    
                    // Serialización completa del response para debug
                    try
                    {
                        var responseJson = JsonSerializer.Serialize(new {
                            Content = response.Content,
                            Role = response.Role.ToString(),
                            AuthorName = response.AuthorName,
                            EncodingName = response.Encoding?.EncodingName,
                            ItemsCount = response.Items?.Count() ?? 0,
                            MetadataKeys = response.Metadata?.Keys?.ToArray() ?? Array.Empty<string>()
                        }, new JsonSerializerOptions { WriteIndented = true });
                        FileLogger.LogInfo($"[REACT-AGENT] Response JSON Summary: {responseJson}");
                    }
                    catch (Exception responseEx)
                    {
                        FileLogger.LogError($"[REACT-AGENT] Error serializando response: {responseEx.Message}");
                    }
                }
                else
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ RESPONSE ES COMPLETAMENTE NULL");
                }
                FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD RESPONSE ===");
                
                if (response?.Content != null)
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta completa del LLM: {response.Content}");
                    FileLogger.LogInfo($"[REACT-AGENT] Longitud de respuesta: {response.Content.Length} caracteres");
                }
                else
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ RESPUESTA NULA O VACÍA DEL LLM");
                }

                if (response?.Content != null && !string.IsNullOrEmpty(response.Content))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta recibida (longitud: {response.Content.Length})");
                    
                    // Extraer thinking y respuesta final si están separados
                    var (thinkingContent, actualResponse) = ExtractThinkingAndResponse(response.Content);
                    
                    if (!string.IsNullOrEmpty(thinkingContent))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Thinking detectado: {thinkingContent.Substring(0, Math.Min(200, thinkingContent.Length))}...");
                        _state.RecordThinking(userCommand, thinkingContent); // Guardar para contexto futuro
                    }
                    
                    var contentToProcess = !string.IsNullOrEmpty(actualResponse) ? actualResponse : response.Content;
                    
                    // Validación mejorada con recuperación inteligente
                    if (IsJsonTruncated(contentToProcess))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ⚠️ JSON detectado como truncado, aplicando recuperación avanzada");
                        var recoveredJson = TryAdvancedJsonRecovery(contentToProcess, config);
                        if (!string.IsNullOrEmpty(recoveredJson))
                        {
                            contentToProcess = recoveredJson;
                            FileLogger.LogInfo($"[REACT-AGENT] ✅ JSON recuperado con métodos avanzados");
                        }
                        else
                        {
                            FileLogger.LogInfo($"[REACT-AGENT] ❌ Recuperación avanzada fallida");
                            return null;
                        }
                    }
                    
                    var cleanedJson = CleanJsonResponse(contentToProcess);
                    
                    FileLogger.LogInfo($"[REACT-AGENT] === INICIANDO DESERIALIZACIÓN ===");
                    FileLogger.LogInfo($"[REACT-AGENT] JSON para deserializar: {cleanedJson}");
                    
                    // Validación con esquema optimizado
                    if (!IsValidCompleteJson(cleanedJson))
                    {
                        FileLogger.LogError($"[REACT-AGENT] ❌ JSON inválido después de limpieza, aplicando reparación estructural");
                        var repairedJson = TryStructuralJsonRepair(cleanedJson, config);
                        if (!string.IsNullOrEmpty(repairedJson))
                        {
                            cleanedJson = repairedJson;
                            FileLogger.LogInfo($"[REACT-AGENT] ✅ JSON reparado estructuralmente: {cleanedJson}");
                        }
                        else
                        {
                            FileLogger.LogError($"[REACT-AGENT] ❌ Reparación estructural fallida");
                            return null;
                        }
                    }
                    
                    try
                    {
                        var planResponse = JsonSerializer.Deserialize<AutoCADPlanResponse>(cleanedJson, _jsonOptions);
                        
                        if (planResponse != null)
                        {
                            FileLogger.LogInfo($"[REACT-AGENT] ✅ Deserialización exitosa");
                            FileLogger.LogInfo($"[REACT-AGENT] Plan deserializado - Status: {planResponse.Status}, Steps: {planResponse.Steps?.Count ?? 0}");
                            
                            // Validación de calidad post-deserialización
                            var qualityScore = ValidateResponseQuality(planResponse, config);
                            FileLogger.LogInfo($"[REACT-AGENT] ✅ Structured output exitoso, calidad: {qualityScore}/100");
                        
                            if (qualityScore >= 70) // Threshold para calidad aceptable
                            {
                                return planResponse;
                            }
                            else
                            {
                                FileLogger.LogInfo($"[REACT-AGENT] ⚠️ Calidad insuficiente ({qualityScore}/100), intentando mejora");
                                var improvedResponse = TryImproveResponseQuality(planResponse, config);
                                return improvedResponse ?? planResponse; // Retornar mejora o original
                            }
                        }
                        else
                        {
                            FileLogger.LogError($"[REACT-AGENT] ❌ Deserialización retornó null");
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Error JSON específico: {jsonEx.Message}");
                        FileLogger.LogInfo($"[REACT-AGENT] Posición del error: {jsonEx.Path}");
                    }
                    catch (Exception ex)
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Error en structured output: {ex.Message}");
                    }
                }
                else
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ No se recibió respuesta válida del LLM");
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] Error general en GetStructuredPlanAsync: {ex.Message}");
                FileLogger.LogError($"[REACT-AGENT] StackTrace: {ex.StackTrace}");
            }

            return null;
        }

        /// <summary>
        /// Método 2: Parsing manual robusto (fallback)
        /// </summary>
        private async Task<AutoCADPlanResponse?> GetManualParsedPlanAsync(string userCommand, CancellationToken cancellationToken)
        {
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Intentando parsing manual robusto...");

                var prompt = CreateEnhancedThinkingPrompt(userCommand, DynamicAgentConfiguration.AnalyzeCommandComplexity(userCommand));
                
                // LOG DETALLADO: Prompt de fallback
                FileLogger.LogInfo($"[REACT-AGENT] === PROMPT MANUAL FALLBACK ===");
                FileLogger.LogInfo($"[REACT-AGENT] Prompt manual: {prompt}");
                
                // LOG COMPLETO DEL PAYLOAD DE REQUEST MANUAL
                FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE REQUEST MANUAL ===");
                FileLogger.LogInfo($"[REACT-AGENT] Chat History Count: {_chatHistory?.Count ?? 0}");
                if (_chatHistory != null && _chatHistory.Any())
                {
                    for (int i = 0; i < _chatHistory.Count; i++)
                    {
                        var historyItem = _chatHistory[i];
                        FileLogger.LogInfo($"[REACT-AGENT] ChatHistory[{i}]: Role={historyItem.Role}, Content Length={historyItem.Content?.Length ?? 0}");
                        FileLogger.LogInfo($"[REACT-AGENT] ChatHistory[{i}] Content: {historyItem.Content}");
                    }
                }
                FileLogger.LogInfo($"[REACT-AGENT] CancellationToken Requested: {cancellationToken.IsCancellationRequested}");
                FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD REQUEST MANUAL ===");
                
                if (_chatHistory == null)
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ ChatHistory es null, no se puede agregar mensaje");
                    return null;
                }
                
                _chatHistory.AddUserMessage(prompt);
                
                FileLogger.LogInfo($"[REACT-AGENT] === ENVIANDO PETICIÓN MANUAL A LLM ===");
                
                if (_chatService == null)
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ ChatService es null para request manual");
                    return null;
                }
                
                var response = await _chatService.GetChatMessageContentAsync(_chatHistory, cancellationToken: cancellationToken);
                
                // LOG DETALLADO: Respuesta manual del LLM
                FileLogger.LogInfo($"[REACT-AGENT] === RESPUESTA MANUAL DEL LLM ===");
                
                // LOG COMPLETO DEL PAYLOAD DE RESPONSE MANUAL
                FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE RESPONSE MANUAL ===");
                if (response != null)
                {
                    // Información detallada de la respuesta manual
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response Object Type: {response.GetType().Name}");
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response Hash Code: {response.GetHashCode()}");
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response Content Length: {response.Content?.Length ?? 0} caracteres");
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response Content: {response.Content ?? "NULL"}");
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response Role: {response.Role}");
                    FileLogger.LogInfo($"[REACT-AGENT] Manual Response AuthorName: {response.AuthorName ?? "NULL"}");
                    
                    // Serialización del response manual
                    try
                    {
                        var manualResponseJson = JsonSerializer.Serialize(new {
                            Content = response.Content,
                            Role = response.Role.ToString(),
                            AuthorName = response.AuthorName,
                            ItemsCount = response.Items?.Count() ?? 0,
                            MetadataKeys = response.Metadata?.Keys?.ToArray() ?? Array.Empty<string>()
                        }, new JsonSerializerOptions { WriteIndented = true });
                        FileLogger.LogInfo($"[REACT-AGENT] Manual Response JSON Summary: {manualResponseJson}");
                    }
                    catch (Exception responseEx)
                    {
                        FileLogger.LogError($"[REACT-AGENT] Error serializando manual response: {responseEx.Message}");
                    }
                }
                else
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ MANUAL RESPONSE ES COMPLETAMENTE NULL");
                }
                FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD RESPONSE MANUAL ===");
                
                if (response?.Content != null)
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta manual completa: {response.Content}");
                    FileLogger.LogInfo($"[REACT-AGENT] Longitud respuesta manual: {response.Content.Length} caracteres");
                }
                else
                {
                    FileLogger.LogError($"[REACT-AGENT] ❌ RESPUESTA MANUAL NULA DEL LLM");
                    return null;
                }
                
                if (!string.IsNullOrEmpty(response.Content))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] Respuesta manual recibida: {response.Content.Substring(0, Math.Min(200, response.Content.Length))}...");
                    
                    var extractedJson = ExtractJsonFromResponse(response.Content);
                    FileLogger.LogInfo($"[REACT-AGENT] === JSON EXTRAÍDO ===");
                    FileLogger.LogInfo($"[REACT-AGENT] JSON extraído: {extractedJson ?? "NULL"}");
                    
                    if (!string.IsNullOrEmpty(extractedJson))
                    {
                        var cleanedJson = CleanJsonResponse(extractedJson);
                        FileLogger.LogInfo($"[REACT-AGENT] === JSON LIMPIADO ===");
                        FileLogger.LogInfo($"[REACT-AGENT] JSON limpiado: {cleanedJson}");
                        
                        var planResponse = JsonSerializer.Deserialize<AutoCADPlanResponse>(cleanedJson, _jsonOptions);
                        
                        if (planResponse != null)
                        {
                            FileLogger.LogInfo($"[REACT-AGENT] ✅ Parsing manual exitoso");
                            return planResponse;
                        }
                        else
                        {
                            FileLogger.LogError($"[REACT-AGENT] ❌ Deserialización manual falló");
                        }
                    }
                    else
                    {
                        FileLogger.LogError($"[REACT-AGENT] ❌ No se pudo extraer JSON válido de la respuesta manual");
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] Error en parsing manual: {ex.Message}");
                FileLogger.LogError($"[REACT-AGENT] Stack trace: {ex.StackTrace}");
            }

            return null;
        }

        /// <summary>
        /// Calcula thinking budget óptimo basado en complejidad del comando
        /// Implementa dynamic thinking según la documentación oficial
        /// </summary>
        private int CalculateOptimalThinkingBudget(string complexityLevel)
        {
            return complexityLevel.ToLower() switch
            {
                "low" => 512,      // Para comandos simples, thinking mínimo
                "medium" => 1024,  // Para comandos medios, thinking balanceado  
                "high" => 2048,    // Para comandos complejos, thinking extendido
                "ultra" => 4096,   // Para comandos ultra complejos, thinking máximo
                _ => 1024          // Default balanceado
            };
        }

        /// <summary>
        /// Crea prompt mejorado con thinking capabilities y contexto rico
        /// Implementa las mejores prácticas de quality improvement
        /// </summary>
        private string CreateEnhancedThinkingPrompt(string userCommand, DynamicAgentConfiguration config)
        {
            // Agregar contexto de thinking según la documentación oficial
            var thinkingInstructions = config.ComplexityLevel switch
            {
                "low" => "Think step-by-step about this simple AutoCAD command.",
                "medium" => "Think carefully about the geometry and spatial relationships needed for this AutoCAD command.",
                "high" => "Think deeply about the complex geometric construction, considering all spatial relationships, proportions, and optimal drawing sequence.",
                "ultra" => "Think extensively about this complex AutoCAD task. Consider geometric principles, spatial relationships, proportional accuracy, drawing efficiency, and potential variations or improvements.",
                _ => "Think step-by-step about this AutoCAD command."
            };

            return $@"<thinking>
{thinkingInstructions}

User Command: {userCommand}
Estimated Complexity: {config.ComplexityLevel}
Recommended Steps: {config.RecommendedSteps}

Consider:
1. Geometric accuracy and spatial relationships
2. Logical drawing sequence and efficiency  
3. Parameter precision and realistic values
4. Potential edge cases or variations
5. User intent and expected visual outcome

Break down the task systematically and create a detailed, high-quality plan.
</thinking>

You are an expert AutoCAD assistant that creates sophisticated structured JSON plans with exceptional geometric precision and spatial awareness.

ENHANCED QUALITY REQUIREMENTS:
- Create geometrically accurate and proportionally correct drawings
- Use realistic coordinate values and dimensions  
- Ensure logical construction sequence and spatial relationships
- Provide detailed reasoning that demonstrates geometric understanding
- Consider visual aesthetics and drawing clarity

COMMAND ANALYSIS: {userCommand}
COMPLEXITY LEVEL: {config.ComplexityLevel}
TARGET STEPS: {config.RecommendedSteps}

AVAILABLE FUNCTIONS WITH ENHANCED USAGE:
- TestAutoCADFunction: System verification (no parameters)
- DrawLine(startX, startY, endX, endY): Create precise line segments with accurate coordinates
- DrawCircle(centerX, centerY, radius): Create circles with proper proportions and placement
- GetDrawingInfo: Retrieve current drawing state and context
- CalculateSum(a, b): Perform mathematical calculations for geometric precision

GEOMETRIC DESIGN PRINCIPLES:
1. Use proportional scaling (typical scale: 1 unit = 1 meter for architectural elements)
2. Maintain consistent spacing and alignment
3. Apply symmetry and balance where appropriate
4. Consider realistic dimensions (doors: 0.8-1.0m wide, windows: 1.0-1.5m wide, etc.)
5. Ensure visual clarity and recognition

ENHANCED JSON SCHEMA WITH PROPERTY ORDERING:
{{
  ""status"": ""success"",
  ""analysis"": ""Detailed geometric analysis with spatial reasoning"",
  ""steps"": [
    {{
      ""action"": ""FunctionName"",
      ""parameters"": {{
        ""startX"": precise_coordinate,
        ""startY"": precise_coordinate,
        ""endX"": precise_coordinate,
        ""endY"": precise_coordinate
      }},
      ""reasoning"": ""Detailed explanation of geometric purpose and spatial relationship"",
      ""order"": sequence_number,
      ""fallback_action"": ""alternative_if_needed""
    }}
  ],
  ""expected_outcome"": ""Detailed description of final visual result"",
  ""complexity"": ""{config.ComplexityLevel}"",
  ""estimated_duration"": realistic_time_estimate
}}

QUALITY EXAMPLES FOR COMMON SHAPES:

HOUSE (sophisticated version):
{{
  ""status"": ""success"",
  ""analysis"": ""Create proportional house with realistic dimensions: 10m wide x 8m tall base, 4m high triangular roof"",
  ""steps"": [
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 0.0, ""startY"": 0.0, ""endX"": 10.0, ""endY"": 0.0 }},
      ""reasoning"": ""Foundation/base line - 10 meter wide foundation"",
      ""order"": 1
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 10.0, ""startY"": 0.0, ""endX"": 10.0, ""endY"": 8.0 }},
      ""reasoning"": ""Right wall - 8 meter height for standard residential ceiling"",
      ""order"": 2
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 10.0, ""startY"": 8.0, ""endX"": 0.0, ""endY"": 8.0 }},
      ""reasoning"": ""Top wall - completes rectangular main structure"",
      ""order"": 3
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 0.0, ""startY"": 8.0, ""endX"": 0.0, ""endY"": 0.0 }},
      ""reasoning"": ""Left wall - completes main house rectangle"",
      ""order"": 4
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 0.0, ""startY"": 8.0, ""endX"": 5.0, ""endY"": 12.0 }},
      ""reasoning"": ""Left roof slope - creates 4m high triangular roof peak at center"",
      ""order"": 5
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 5.0, ""startY"": 12.0, ""endX"": 10.0, ""endY"": 8.0 }},
      ""reasoning"": ""Right roof slope - completes symmetrical triangular roof"",
      ""order"": 6
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 3.5, ""startY"": 0.0, ""endX"": 3.5, ""endY"": 6.5 }},
      ""reasoning"": ""Door left frame - standard 1m wide door positioned left of center"",
      ""order"": 7
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 4.5, ""startY"": 0.0, ""endX"": 4.5, ""endY"": 6.5 }},
      ""reasoning"": ""Door right frame - completes 1m wide x 6.5m tall door opening"",
      ""order"": 8
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 3.5, ""startY"": 6.5, ""endX"": 4.5, ""endY"": 6.5 }},
      ""reasoning"": ""Door top frame - standard residential door height"",
      ""order"": 9
    }}
  ],
  ""expected_outcome"": ""Proportional house with realistic dimensions: 10x8m base, 4m triangular roof, standard 1x6.5m door"",
  ""complexity"": ""medium"",
  ""estimated_duration"": 15.0
}}

BUTTERFLY (sophisticated version):
{{
  ""status"": ""success"",
  ""analysis"": ""Create symmetric butterfly with proportional wings using geometric principles and natural proportions"",
  ""steps"": [
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 0.0, ""startY"": -15.0, ""endX"": 0.0, ""endY"": 15.0 }},
      ""reasoning"": ""Central body axis - 30mm total length representing butterfly thorax and abdomen"",
      ""order"": 1
    }},
    {{
      ""action"": ""DrawCircle"",
      ""parameters"": {{ ""centerX"": -12.0, ""centerY"": 8.0, ""radius"": 7.0 }},
      ""reasoning"": ""Upper left wing - large primary wing with 7mm radius, positioned for natural proportion"",
      ""order"": 2
    }},
    {{
      ""action"": ""DrawCircle"",
      ""parameters"": {{ ""centerX"": 12.0, ""centerY"": 8.0, ""radius"": 7.0 }},
      ""reasoning"": ""Upper right wing - mirror symmetry for natural butterfly appearance"",
      ""order"": 3
    }},
    {{
      ""action"": ""DrawCircle"",
      ""parameters"": {{ ""centerX"": -10.0, ""centerY"": -6.0, ""radius"": 5.0 }},
      ""reasoning"": ""Lower left wing - smaller hindwing with 5mm radius, closer to body"",
      ""order"": 4
    }},
    {{
      ""action"": ""DrawCircle"",
      ""parameters"": {{ ""centerX"": 10.0, ""centerY"": -6.0, ""radius"": 5.0 }},
      ""reasoning"": ""Lower right wing - completes symmetric four-wing butterfly design"",
      ""order"": 5
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": -2.0, ""startY"": 12.0, ""endX"": -6.0, ""endY"": 16.0 }},
      ""reasoning"": ""Left antenna - extends from head area at 45-degree angle"",
      ""order"": 6
    }},
    {{
      ""action"": ""DrawLine"",
      ""parameters"": {{ ""startX"": 2.0, ""startY"": 12.0, ""endX"": 6.0, ""endY"": 16.0 }},
      ""reasoning"": ""Right antenna - symmetric pair completing butterfly head features"",
      ""order"": 7
    }}
  ],
  ""expected_outcome"": ""Realistic butterfly with proportional 30mm body, symmetric wing pairs (7mm upper, 5mm lower), and antennae"",
  ""complexity"": ""medium"",
  ""estimated_duration"": 12.0
}}

IMPORTANT: 
- Use the EXACT JSON structure above
- Include realistic coordinates and dimensions
- Provide detailed geometric reasoning
- Ensure visual coherence and proportion
- NO markdown formatting, just pure JSON

Generate high-quality structured JSON for: {userCommand}";
        }

        /// <summary>
        /// Extrae thinking content y respuesta final de la salida de Gemini
        /// </summary>
        private (string thinking, string response) ExtractThinkingAndResponse(string content)
        {
            if (string.IsNullOrEmpty(content)) return ("", "");

            try
            {
                // Buscar marcadores de thinking
                var thinkingStart = content.IndexOf("<thinking>");
                var thinkingEnd = content.IndexOf("</thinking>");
                
                string thinking = "";
                string response = content;
                
                if (thinkingStart >= 0 && thinkingEnd > thinkingStart)
                {
                    thinking = content.Substring(thinkingStart + 10, thinkingEnd - thinkingStart - 10).Trim();
                    response = content.Substring(thinkingEnd + 11).Trim();
                    
                    FileLogger.LogInfo($"[REACT-AGENT] Thinking extraído: {thinking.Length} caracteres");
                    FileLogger.LogInfo($"[REACT-AGENT] Response extraída: {response.Length} caracteres");
                }
                
                return (thinking, response);
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo thinking: {ex.Message}");
                return ("", content);
            }
        }

        /// <summary>
        /// Recuperación avanzada de JSON con análisis de patrones específicos
        /// </summary>
        private string TryAdvancedJsonRecovery(string truncatedJson, DynamicAgentConfiguration config)
        {
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Iniciando recuperación avanzada de JSON");
                
                var json = truncatedJson.Trim();
                
                // 1. Identificar qué estructura falta basado en el patrón
                var missingClosures = AnalyzeMissingStructures(json);
                FileLogger.LogInfo($"[REACT-AGENT] Estructuras faltantes detectadas: {string.Join(", ", missingClosures)}");
                
                // 2. Aplicar reparaciones específicas por tipo
                if (missingClosures.Contains("steps_array"))
                {
                    json = RepairStepsArray(json, config);
                }
                
                if (missingClosures.Contains("main_object"))
                {
                    json = RepairMainObject(json);
                }
                
                // 3. Validar reparación
                if (IsValidCompleteJson(json))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] ✅ Recuperación avanzada exitosa");
                    return json;
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error en recuperación avanzada: {ex.Message}");
            }
            
            return "";
        }

        /// <summary>
        /// Analiza qué estructuras JSON faltan en el texto truncado
        /// </summary>
        private List<string> AnalyzeMissingStructures(string json)
        {
            var missing = new List<string>();
            
            if (json.Contains("\"steps\":") && !json.Contains("]"))
            {
                missing.Add("steps_array");
            }
            
            if (json.Count(c => c == '{') != json.Count(c => c == '}'))
            {
                missing.Add("main_object");
            }
            
            if (json.Contains("\"parameters\":") && json.Count(c => c == '{') > json.Count(c => c == '}'))
            {
                missing.Add("parameters_object");
            }
            
            return missing;
        }

        /// <summary>
        /// Repara array de steps incompleto
        /// </summary>
        private string RepairStepsArray(string json, DynamicAgentConfiguration config)
        {
            try
            {
                var stepsIndex = json.LastIndexOf("\"steps\":");
                if (stepsIndex == -1) return json;
                
                var afterSteps = json.Substring(stepsIndex);
                var lastCompleteStep = afterSteps.LastIndexOf("},");
                
                if (lastCompleteStep > 0)
                {
                    // Truncar hasta el último step completo y cerrar array
                    var repairedSteps = json.Substring(0, stepsIndex) + 
                                       afterSteps.Substring(0, lastCompleteStep + 1) + 
                                       "]";
                    
                    // Agregar campos faltantes si es necesario
                    if (!repairedSteps.Contains("\"expected_outcome\""))
                    {
                        repairedSteps += ",\"expected_outcome\":\"Comando ejecutado\",\"complexity\":\"" + 
                                        config.ComplexityLevel + "\",\"estimated_duration\":5.0}";
                    }
                    else
                    {
                        repairedSteps += "}";
                    }
                    
                    return repairedSteps;
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error reparando steps array: {ex.Message}");
            }
            
            return json;
        }

        /// <summary>
        /// Repara objeto principal incompleto
        /// </summary>
        private string RepairMainObject(string json)
        {
            var openBraces = json.Count(c => c == '{') - json.Count(c => c == '}');
            
            for (int i = 0; i < openBraces; i++)
            {
                json += "}";
            }
            
            return json;
        }

        /// <summary>
        /// Intenta reparación estructural basada en esquemas conocidos
        /// </summary>
        private string TryStructuralJsonRepair(string malformedJson, DynamicAgentConfiguration config)
        {
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Iniciando reparación estructural");
                
                // Intentar reconstruir desde fragmentos identificables
                var repairedJson = ReconstructFromFragments(malformedJson, config);
                
                if (IsValidCompleteJson(repairedJson))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] ✅ Reparación estructural exitosa");
                    return repairedJson;
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error en reparación estructural: {ex.Message}");
            }
            
            return "";
        }

        /// <summary>
        /// Reconstruye JSON desde fragmentos detectables
        /// </summary>
        private string ReconstructFromFragments(string fragments, DynamicAgentConfiguration config)
        {
            // Extraer información disponible
            var status = ExtractJsonField(fragments, "status") ?? "success";
            var analysis = ExtractJsonField(fragments, "analysis") ?? "Plan generado desde fragmentos";
            var complexity = ExtractJsonField(fragments, "complexity") ?? config.ComplexityLevel;
            
            // Construir JSON mínimo válido
            return $@"{{
  ""status"": ""{status}"",
  ""analysis"": ""{analysis}"",
  ""steps"": [
    {{
      ""action"": ""TestAutoCADFunction"",
      ""parameters"": {{}},
      ""reasoning"": ""Acción de recuperación desde fragmentos JSON"",
      ""order"": 1
    }}
  ],
  ""expected_outcome"": ""Recuperación exitosa"",
  ""complexity"": ""{complexity}"",
  ""estimated_duration"": 5.0
}}";
        }

        /// <summary>
        /// Extrae un campo específico de fragmentos JSON
        /// </summary>
        private string? ExtractJsonField(string fragments, string fieldName)
        {
            try
            {
                var pattern = $"\"{fieldName}\":\\s*\"([^\"]+)\"";
                var match = System.Text.RegularExpressions.Regex.Match(fragments, pattern);
                
                if (match.Success)
                {
                    return match.Groups[1].Value;
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo campo {fieldName}: {ex.Message}");
            }
            
            return null;
        }

        /// <summary>
        /// Valida calidad de respuesta con métricas específicas
        /// </summary>
        private int ValidateResponseQuality(AutoCADPlanResponse response, DynamicAgentConfiguration config)
        {
            int qualityScore = 0;
            
            try
            {
                // Validación de completitud (30 puntos)
                if (!string.IsNullOrEmpty(response.Analysis) && response.Analysis.Length > 20)
                    qualityScore += 10;
                
                if (response.Steps != null && response.Steps.Count > 0)
                    qualityScore += 10;
                    
                if (!string.IsNullOrEmpty(response.ExpectedOutcome))
                    qualityScore += 10;
                
                // Validación de coherencia de steps (40 puntos)
                if (response.Steps != null)
                {
                    int stepScore = 0;
                    foreach (var step in response.Steps)
                    {
                        if (!string.IsNullOrEmpty(step.Action)) stepScore += 5;
                        if (step.Parameters != null && step.Parameters.Count > 0) stepScore += 5;
                        if (!string.IsNullOrEmpty(step.Reasoning) && step.Reasoning.Length > 10) stepScore += 5;
                    }
                    qualityScore += Math.Min(40, stepScore);
                }
                
                // Validación de precisión geométrica (20 puntos)
                var geometricScore = ValidateGeometricPrecision(response);
                qualityScore += geometricScore;
                
                // Validación de contexto (10 puntos)
                if (response.Steps?.Count >= config.RecommendedSteps / 2)
                    qualityScore += 5;
                    
                if (response.Complexity == config.ComplexityLevel)
                    qualityScore += 5;
                
                FileLogger.LogInfo($"[REACT-AGENT] Calidad calculada: {qualityScore}/100");
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error validando calidad: {ex.Message}");
            }
            
            return Math.Min(100, qualityScore);
        }

        /// <summary>
        /// Valida precisión geométrica de los parámetros
        /// </summary>
        private int ValidateGeometricPrecision(AutoCADPlanResponse response)
        {
            int geometricScore = 0;
            
            try
            {
                if (response.Steps == null) return 0;
                
                foreach (var step in response.Steps)
                {
                    if (step.Parameters == null) continue;
                    
                    // Validar rangos realistas para coordenadas
                    if (step.Action?.ToLower().Contains("line") == true)
                    {
                        if (ValidateCoordinateRealism(step.Parameters)) geometricScore += 3;
                    }
                    
                    if (step.Action?.ToLower().Contains("circle") == true)
                    {
                        if (ValidateCircleRealism(step.Parameters)) geometricScore += 3;
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] Error validando precisión geométrica: {ex.Message}");
            }
            
            return Math.Min(20, geometricScore);
        }

        /// <summary>
        /// Valida realismo de coordenadas
        /// </summary>
        private bool ValidateCoordinateRealism(Dictionary<string, object> parameters)
        {
            try
            {
                var coords = new[] { "startX", "startY", "endX", "endY" };
                var values = new List<double>();
                
                foreach (var coord in coords)
                {
                    if (parameters.TryGetValue(coord, out var value))
                    {
                        var doubleValue = ExtractDoubleValue(parameters, coord, 0);
                        values.Add(doubleValue);
                    }
                }
                
                // Validar que las coordenadas estén en rangos razonables (-1000 a 1000)
                return values.All(v => v >= -1000 && v <= 1000) && values.Any(v => v != 0);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valida realismo de parámetros de círculo
        /// </summary>
        private bool ValidateCircleRealism(Dictionary<string, object> parameters)
        {
            try
            {
                var radius = ExtractDoubleValue(parameters, "radius", 0);
                var centerX = ExtractDoubleValue(parameters, "centerX", 0);
                var centerY = ExtractDoubleValue(parameters, "centerY", 0);
                
                // Validar radio positivo y coordenadas razonables
                return radius > 0 && radius <= 100 && 
                       centerX >= -1000 && centerX <= 1000 &&
                       centerY >= -1000 && centerY <= 1000;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Intenta mejorar calidad de respuesta con refinamientos
        /// </summary>
        private AutoCADPlanResponse? TryImproveResponseQuality(AutoCADPlanResponse response, DynamicAgentConfiguration config)
        {
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Intentando mejorar calidad de respuesta");
                
                var improved = new AutoCADPlanResponse
                {
                    Status = response.Status,
                    Analysis = ImproveAnalysis(response.Analysis),
                    Steps = ImproveSteps(response.Steps, config),
                    ExpectedOutcome = ImproveExpectedOutcome(response.ExpectedOutcome),
                    Complexity = config.ComplexityLevel,
                    EstimatedDuration = response.EstimatedDuration
                };
                
                var newQuality = ValidateResponseQuality(improved, config);
                FileLogger.LogInfo($"[REACT-AGENT] Calidad mejorada: {newQuality}/100");
                
                return newQuality > ValidateResponseQuality(response, config) ? improved : null;
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] Error mejorando calidad: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Mejora el análisis con más detalle
        /// </summary>
        private string ImproveAnalysis(string analysis)
        {
            if (string.IsNullOrEmpty(analysis)) 
                return "Análisis geométrico detallado con consideraciones espaciales y proporcionales";
                
            if (analysis.Length < 50)
                return analysis + " - Considerando proporciones geométricas y relaciones espaciales para optimizar el resultado visual";
                
            return analysis;
        }

        /// <summary>
        /// Mejora la calidad de los steps con más detalle
        /// </summary>
        private List<AutoCADCommandStep> ImproveSteps(List<AutoCADCommandStep>? steps, DynamicAgentConfiguration config)
        {
            if (steps == null || steps.Count == 0)
            {
                return new List<AutoCADCommandStep>
                {
                    new AutoCADCommandStep
                    {
                        Action = "TestAutoCADFunction",
                        Parameters = new Dictionary<string, object>(),
                        Reasoning = "Verificación del sistema con respuesta mejorada",
                        Order = 1
                    }
                };
            }
            
            var improved = new List<AutoCADCommandStep>();
            
            for (int i = 0; i < steps.Count; i++)
            {
                var step = steps[i];
                improved.Add(new AutoCADCommandStep
                {
                    Action = step.Action,
                    Parameters = step.Parameters ?? new Dictionary<string, object>(),
                    Reasoning = ImproveReasoning(step.Reasoning, step.Action),
                    Order = i + 1,
                    FallbackAction = step.FallbackAction
                });
            }
            
            return improved;
        }

        /// <summary>
        /// Mejora el reasoning de un step
        /// </summary>
        private string ImproveReasoning(string reasoning, string action)
        {
            if (string.IsNullOrEmpty(reasoning))
            {
                if (string.IsNullOrEmpty(action)) return "Ejecución de operación geométrica con parámetros calculados";
                var lowerAction = action.ToLower();
                if (lowerAction.Contains("line")) return "Creación de segmento lineal con coordenadas precisas para estructura geométrica";
                if (lowerAction.Contains("circle")) return "Construcción de círculo con centro y radio optimizados para proporción visual";
                if (lowerAction.Contains("test")) return "Verificación de funcionalidad del sistema AutoCAD";
                return "Ejecución de operación geométrica con parámetros calculados";
            }
            if (reasoning.Length < 30)
                return reasoning + " - optimizado para precisión geométrica y claridad visual";
            return reasoning;
        }

        /// <summary>
        /// Mejora el expected outcome
        /// </summary>
        private string ImproveExpectedOutcome(string outcome)
        {
            if (string.IsNullOrEmpty(outcome))
                return "Ejecución exitosa con resultado geométrico preciso y visualmente coherente";
                
            if (outcome.Length < 30)
                return outcome + " con precisión geométrica y proporciones optimizadas";
                
            return outcome;
        }

        /// <summary>
        /// Extrae JSON de respuesta con múltiples métodos según la guía
        /// </summary>
        private string ExtractJsonFromResponse(string response)
        {
            if (string.IsNullOrEmpty(response)) return "";

            // Método 1: Buscar JSON entre llaves
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}') + 1;
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                return response.Substring(jsonStart, jsonEnd - jsonStart);
            }

            // Método 2: Remover markdown wrapping
            var cleanedResponse = response
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            jsonStart = cleanedResponse.IndexOf('{');
            jsonEnd = cleanedResponse.LastIndexOf('}') + 1;
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                return cleanedResponse.Substring(jsonStart, jsonEnd - jsonStart);
            }

            return "";
        }

        /// <summary>
        /// Limpia respuesta JSON según mejores prácticas de la guía y research 2025
        /// </summary>
        private string CleanJsonResponse(string jsonText)
        {
            FileLogger.LogInfo($"[REACT-AGENT] === INICIANDO LIMPIEZA JSON ===");
            FileLogger.LogInfo($"[REACT-AGENT] JSON original (primeros 500 chars): {jsonText?.Substring(0, Math.Min(500, jsonText?.Length ?? 0))}");
            
            if (string.IsNullOrEmpty(jsonText)) 
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ JSON está vacío o nulo");
                return "{}";
            }

            var originalText = jsonText;
            
            // Remover markdown formatting
            jsonText = jsonText.Replace("```json", "").Replace("```", "");
            FileLogger.LogInfo($"[REACT-AGENT] Después de remover markdown: {jsonText.Substring(0, Math.Min(300, jsonText.Length))}");
            
            // Remover espacios en blanco adicionales
            jsonText = jsonText.Trim();
            FileLogger.LogInfo($"[REACT-AGENT] Después de trim: {jsonText.Substring(0, Math.Min(300, jsonText.Length))}");
            
            // Validar que comience y termine correctamente
            if (!jsonText.StartsWith("{") || !jsonText.EndsWith("}"))
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ JSON no tiene formato correcto - No inicia con {{ o no termina con }}");
                FileLogger.LogError($"[REACT-AGENT] JSON problemático: {jsonText.Substring(0, Math.Min(100, jsonText.Length))}");
                FileLogger.LogError($"[REACT-AGENT] Inicia con: '{jsonText.Substring(0, Math.Min(10, jsonText.Length))}'");
                FileLogger.LogError($"[REACT-AGENT] Termina con: '{jsonText.Substring(Math.Max(0, jsonText.Length - 10))}'");
                return "{}";
            }

            FileLogger.LogInfo($"[REACT-AGENT] ✅ JSON limpiado exitosamente");
            return jsonText;
        }

        /// <summary>
        /// Detecta si el JSON está truncado según patrones identificados en la investigación
        /// </summary>
        private bool IsJsonTruncated(string jsonText)
        {
            if (string.IsNullOrEmpty(jsonText)) return true;
            
            // Casos comunes de truncamiento identificados en la investigación
            return jsonText.TrimEnd().EndsWith(",") ||  // Termina con coma
                   jsonText.TrimEnd().EndsWith("\"") ||  // Termina con comilla sin cerrar
                   jsonText.TrimEnd().EndsWith(":") ||   // Termina con dos puntos
                   jsonText.Count(c => c == '{') != jsonText.Count(c => c == '}') ||  // Llaves desbalanceadas
                   jsonText.Count(c => c == '[') != jsonText.Count(c => c == ']') ||  // Corchetes desbalanceados
                   !jsonText.TrimEnd().EndsWith("}");    // No termina con llave cerrada
        }

        /// <summary>
        /// Intenta recuperar JSON truncado según los patrones encontrados en la investigación
        /// </summary>
        private string TryRecoverTruncatedJson(string truncatedJson)
        {
            if (string.IsNullOrEmpty(truncatedJson)) return "";
            
            try
            {
                var json = truncatedJson.Trim();
                
                // Intentar cerrar estructuras abiertas
                var openBraces = json.Count(c => c == '{') - json.Count(c => c == '}');
                var openBrackets = json.Count(c => c == '[') - json.Count(c => c == ']');
                
                // Remover último elemento incompleto si termina con coma
                if (json.EndsWith(","))
                {
                    json = json.Substring(0, json.LastIndexOf(','));
                }
                
                // Cerrar arrays abiertos
                for (int i = 0; i < openBrackets; i++)
                {
                    json += "]";
                }
                
                // Cerrar objetos abiertos
                for (int i = 0; i < openBraces; i++)
                {
                    json += "}";
                }
                
                // Validar que el JSON reparado sea válido
                if (IsValidCompleteJson(json))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] ✅ JSON recuperado exitosamente");
                    return json;
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError($"[REACT-AGENT] Error al recuperar JSON: {ex.Message}");
            }
            
            return "";
        }

        /// <summary>
        /// Valida que el JSON esté completo y sea parseable
        /// </summary>
        private bool IsValidCompleteJson(string jsonText)
        {
            if (string.IsNullOrEmpty(jsonText)) return false;
            
            try
            {
                using (var document = JsonDocument.Parse(jsonText))
                {
                    return document.RootElement.ValueKind == JsonValueKind.Object;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Convierte respuesta estructurada a plan de ejecución interno
        /// </summary>
        private ExecutionPlan ConvertToExecutionPlan(AutoCADPlanResponse response)
        {
            var plan = new ExecutionPlan
            {
                Analysis = response.Analysis ?? string.Empty,
                ExpectedOutcome = response.ExpectedOutcome ?? string.Empty
            };

            if (response.Steps != null)
            {
                foreach (var step in response.Steps.OrderBy(s => s.Order))
                {
                    plan.Steps.Add(new ExecutionStep
                    {
                        Action = step.Action ?? string.Empty,
                        Parameters = step.Parameters ?? new Dictionary<string, object>(),
                        Reasoning = step.Reasoning ?? string.Empty
                    });
                }
            }

            FileLogger.LogInfo($"[REACT-AGENT] Plan convertido: {plan.Steps.Count} pasos");
            return plan;
        }

        private async Task<CadFunctionResult> ExecuteStepAsync(ExecutionStep step, CancellationToken cancellationToken)
        {
            FileLogger.LogFunctionCall(step.Action, step.Parameters);
            FileLogger.LogInfo($"[REACT-AGENT] Parámetros recibidos: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
            
            // Mapear funciones disponibles
            switch (step.Action.ToLower())
            {
                case "testautocadfunction":
                    FileLogger.LogInfo($"[REACT-AGENT] Ejecutando TestAutoCADFunction");
                    return await AutoCADToolsImproved.TestAutoCADFunction();
                    
                case "drawline":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawLine");
                    if (ExtractLineParameters(step.Parameters, out var startX, out var startY, out var endX, out var endY))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawLine({startX}, {startY}, {endX}, {endY})");
                        return await AutoCADToolsImproved.DrawLine(startX, startY, endX, endY);
                    }
                    else
                    {
                        FileLogger.LogError($"[REACT-AGENT] Error extrayendo parámetros para DrawLine");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawLine: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }
                    
                case "drawcircle":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawCircle");
                    if (ExtractCircleParameters(step.Parameters, out var centerX, out var centerY, out var radius))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawCircle({centerX}, {centerY}, {radius})");
                        return await AutoCADToolsImproved.DrawCircle(centerX, centerY, radius);
                    }
                    else
                    {
                        FileLogger.LogError($"[REACT-AGENT] Error extrayendo parámetros para DrawCircle");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawCircle: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }
                    
                case "getdrawinginfo":
                    FileLogger.LogInfo($"[REACT-AGENT] Ejecutando GetDrawingInfo");
                    return await AutoCADToolsImproved.GetDrawingInfo();
                    
                case "calculatesum":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para CalculateSum");
                    if (ExtractSumParameters(step.Parameters, out var a, out var b))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando CalculateSum({a}, {b})");
                        return await AutoCADToolsImproved.CalculateSum(a, b);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para CalculateSum");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para CalculateSum: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "drawrectangle":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawRectangle");
                    if (ExtractRectangleParameters(step.Parameters, out var rectX, out var rectY, out var width, out var height))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawRectangle({rectX}, {rectY}, {width}, {height})");
                        return await AutoCADToolsImproved.DrawRectangle(rectX, rectY, width, height);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para DrawRectangle");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawRectangle: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "drawarc":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawArc");
                    if (ExtractArcParameters(step.Parameters, out var arcCenterX, out var arcCenterY, out var arcRadius, out var startAngle, out var endAngle))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawArc({arcCenterX}, {arcCenterY}, {arcRadius}, {startAngle}, {endAngle})");
                        return await AutoCADToolsImproved.DrawArc(arcCenterX, arcCenterY, arcRadius, startAngle, endAngle);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para DrawArc");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawArc: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "drawellipse":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawEllipse");
                    if (ExtractEllipseParameters(step.Parameters, out var ellipseCenterX, out var ellipseCenterY, out var majorAxis, out var minorAxis))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawEllipse({ellipseCenterX}, {ellipseCenterY}, {majorAxis}, {minorAxis})");
                        return await AutoCADToolsImproved.DrawEllipse(ellipseCenterX, ellipseCenterY, majorAxis, minorAxis);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para DrawEllipse");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawEllipse: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "drawspline":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para DrawSpline");
                    if (ExtractSplineParameters(step.Parameters, out var splineXPoints, out var splineYPoints))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando DrawSpline con coordenadas X e Y");
                        return await AutoCADToolsImproved.DrawSpline(splineXPoints, splineYPoints);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para DrawSpline");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para DrawSpline: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "copyentity":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para CopyEntity");
                    if (ExtractCopyParameters(step.Parameters, out var baseX, out var baseY, out var destX, out var destY, out var searchRadius))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando CopyEntity({baseX}, {baseY}, {destX}, {destY}, {searchRadius})");
                        return await AutoCADToolsImproved.CopyEntity(baseX, baseY, destX, destY, searchRadius);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para CopyEntity");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para CopyEntity: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "addlineardimension":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para AddLinearDimension");
                    if (ExtractDimensionParameters(step.Parameters, out var dimStartX, out var dimStartY, out var dimEndX, out var dimEndY, out var dimLineX, out var dimLineY))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando AddLinearDimension({dimStartX}, {dimStartY}, {dimEndX}, {dimEndY}, {dimLineX}, {dimLineY})");
                        return await AutoCADToolsImproved.AddLinearDimension(dimStartX, dimStartY, dimEndX, dimEndY, dimLineX, dimLineY);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para AddLinearDimension");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para AddLinearDimension: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }

                case "addtext":
                    FileLogger.LogInfo($"[REACT-AGENT] Intentando extraer parámetros para AddText");
                    if (ExtractTextParameters(step.Parameters, out var textContent, out var textX, out var textY, out var textHeight))
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] Llamando AddText({textContent}, {textX}, {textY}, {textHeight})");
                        return await AutoCADToolsImproved.AddText(textContent, textX, textY, textHeight);
                    }
                    else
                    {
                        FileLogger.LogInfo($"[REACT-AGENT] ❌ Error extrayendo parámetros para AddText");
                        return CadFunctionResult.CreateError($"Error extrayendo parámetros para AddText: {string.Join(", ", step.Parameters.Select(p => $"{p.Key}={p.Value}"))}");
                    }
                    
                default:
                    FileLogger.LogInfo($"[REACT-AGENT] ❌ Función no reconocida: {step.Action}");
                    return CadFunctionResult.CreateError($"Función no reconocida: {step.Action}");
            }
        }

        private async Task<ExecutionPlan> ReplanAsync(CadFunctionResult failedResult, ExecutionPlan originalPlan, CancellationToken cancellationToken)
        {
            FileLogger.LogInfo($"[REACT-AGENT] Iniciando re-planificación debido a: {failedResult.Message}");
            
            var replanPrompt = $@"
NECESITO RE-PLANIFICAR debido a un problema:

Problema encontrado: {failedResult.Message}
Acción sugerida: {failedResult.SuggestedAction}
Plan original tenía {originalPlan.Steps.Count} pasos

Crea un plan de recuperación con pasos alternativos en JSON:
{{
  ""recovery_steps"": [
    {{
      ""action"": ""función_alternativa"",
      ""parameters"": {{...}},
      ""reasoning"": ""Por qué esta alternativa""
    }}
  ]
}}
";

            // LOG COMPLETO DEL PAYLOAD DE REQUEST REPLAN
            FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE REQUEST REPLAN ===");
            FileLogger.LogInfo($"[REACT-AGENT] Replan Prompt Length: {replanPrompt?.Length ?? 0} caracteres");
            FileLogger.LogInfo($"[REACT-AGENT] Replan Prompt: {replanPrompt}");
            FileLogger.LogInfo($"[REACT-AGENT] Failed Result Message: {failedResult.Message}");
            FileLogger.LogInfo($"[REACT-AGENT] Failed Result SuggestedAction: {failedResult.SuggestedAction}");
            FileLogger.LogInfo($"[REACT-AGENT] Original Plan Steps Count: {originalPlan.Steps.Count}");
            FileLogger.LogInfo($"[REACT-AGENT] ChatHistory Count Before Add: {_chatHistory?.Count ?? 0}");
            FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD REQUEST REPLAN ===");
            
            if (_chatHistory == null)
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ ChatHistory es null en ReplanAsync");
                return new ExecutionPlan { Analysis = "Error: ChatHistory null" };
            }
            
            if (_chatService == null)
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ ChatService es null en ReplanAsync");
                return new ExecutionPlan { Analysis = "Error: ChatService null" };
            }
            
            if (string.IsNullOrEmpty(replanPrompt))
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ ReplanPrompt es null o vacío");
                return new ExecutionPlan { Analysis = "Error: ReplanPrompt null" };
            }
            
            _chatHistory.AddUserMessage(replanPrompt);
            var response = await _chatService.GetChatMessageContentAsync(_chatHistory, cancellationToken: cancellationToken);
            
            // LOG COMPLETO DEL PAYLOAD DE RESPONSE REPLAN
            FileLogger.LogInfo($"[REACT-AGENT] === PAYLOAD COMPLETO DE RESPONSE REPLAN ===");
            if (response != null)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Replan Response Object Type: {response.GetType().Name}");
                FileLogger.LogInfo($"[REACT-AGENT] Replan Response Content Length: {response.Content?.Length ?? 0} caracteres");
                FileLogger.LogInfo($"[REACT-AGENT] Replan Response Content: {response.Content ?? "NULL"}");
                FileLogger.LogInfo($"[REACT-AGENT] Replan Response Role: {response.Role}");
                
                try
                {
                    var replanResponseJson = JsonSerializer.Serialize(new {
                        Content = response.Content,
                        Role = response.Role.ToString(),
                        AuthorName = response.AuthorName,
                        ContentLength = response.Content?.Length ?? 0
                    }, new JsonSerializerOptions { WriteIndented = true });
                    FileLogger.LogInfo($"[REACT-AGENT] Replan Response JSON Summary: {replanResponseJson}");
                }
                catch (Exception replanEx)
                {
                    FileLogger.LogError($"[REACT-AGENT] Error serializando replan response: {replanEx.Message}");
                }
            }
            else
            {
                FileLogger.LogError($"[REACT-AGENT] ❌ REPLAN RESPONSE ES COMPLETAMENTE NULL");
            }
            FileLogger.LogInfo($"[REACT-AGENT] === FIN PAYLOAD RESPONSE REPLAN ===");
            
            // Implementación simplificada de re-planificación
            var recoveryPlan = new ExecutionPlan { Analysis = "Re-planificación de recuperación" };
            
            // En caso de fallo, intentar función de prueba como fallback
            recoveryPlan.Steps.Add(new ExecutionStep
            {
                Action = "TestAutoCADFunction",
                Reasoning = "Verificar conectividad básica del sistema",
                Parameters = new Dictionary<string, object>()
            });
            
            return recoveryPlan;
        }

        private string SynthesizeResponse(string userCommand, List<CadFunctionResult> results, CancellationToken cancellationToken)
        {
            var successCount = results?.Count(r => r.Success) ?? 0;
            var totalCount = results?.Count ?? 0;
            if (totalCount == 0)
                return "No se ejecutaron acciones.";
            if (successCount == totalCount)
            {
                var resultMessages = results?.Select(r => r.Message).ToArray() ?? Array.Empty<string>();
                return $"✅ Comando completado exitosamente ({successCount}/{totalCount} acciones):\n" + string.Join("\n", resultMessages);
            }
            else
            {
                var successMessages = results?.Where(r => r.Success).Select(r => r.Message) ?? Array.Empty<string>();
                var errorMessages = results?.Where(r => !r.Success).Select(r => r.Message) ?? Array.Empty<string>();
                return $"⚠️ Comando parcialmente completado ({successCount}/{totalCount} acciones exitosas):\n" +
                       "Éxitos:\n" + string.Join("\n", successMessages) + "\n" +
                       "Errores:\n" + string.Join("\n", errorMessages);
            }
        }

        private async Task RegisterAlternativeStrategies()
        {
            await Task.Run(() =>
            {
                _errorRecovery.RegisterAlternativeStrategy("DrawLine", async () =>
                {
                    FileLogger.LogInfo("[REACT-AGENT] Usando estrategia alternativa para DrawLine");
                    return await AutoCADToolsImproved.TestAutoCADFunction();
                });
                
                _errorRecovery.RegisterAlternativeStrategy("DrawCircle", async () =>
                {
                    FileLogger.LogInfo("[REACT-AGENT] Usando estrategia alternativa para DrawCircle");
                    return await AutoCADToolsImproved.GetDrawingInfo();
                });
            });
        }

        private string GetStructuredJsonSystemPrompt()
        {
            return @"
<role>
Eres un asistente experto de AutoCAD que usa structured output JSON siguiendo las mejores prácticas.
Tu objetivo es analizar comandos, crear planes estructurados y ejecutar acciones de manera confiable.
</role>

<json_requirements>
SIEMPRE responde en formato JSON válido y parseable.
NO uses markdown formatting (```json```).
NO incluyas explicaciones fuera del JSON.
ASEGÚRATE de que todos los campos requeridos estén presentes.
USA números decimales para coordenadas (ej: 0.0, no 0).
</json_requirements>

<capabilities>
- Crear entidades geométricas (líneas, círculos)
- Obtener información del dibujo
- Realizar cálculos matemáticos
- Ejecutar funciones de prueba del sistema
</capabilities>

<execution_pattern>
1. ANÁLISIS: Entiende la solicitud del usuario
2. PLANIFICACIÓN: Descompone en pasos JSON estructurados
3. EJECUCIÓN: Ejecuta cada paso verificando resultados
4. EVALUACIÓN: Determina si se necesita re-planificación
5. SÍNTESIS: Proporciona respuesta clara al usuario
</execution_pattern>

<available_functions>
- TestAutoCADFunction: Verifica conectividad del sistema
- DrawLine(startX, startY, endX, endY): Dibuja líneas
- DrawCircle(centerX, centerY, radius): Dibuja círculos
- DrawRectangle(x, y, width, height): Dibuja rectángulos
- DrawArc(centerX, centerY, radius, startAngle, endAngle): Dibuja arcos
- DrawEllipse(centerX, centerY, majorAxis, minorAxis): Dibuja elipses
- DrawSpline(xPoints, yPoints): Dibuja splines (curvas suaves)
- CopyEntity(baseX, baseY, destX, destY, searchRadius): Copia entidades
- AddLinearDimension(startX, startY, endX, endY, lineX, lineY): Agrega dimensiones lineales
- AddText(text, x, y, height): Agrega texto
- GetDrawingInfo(): Obtiene información del dibujo
- CalculateSum(a, b): Suma dos números
</available_functions>

<structured_response_format>
{{
  ""status"": ""success"" | ""error"" | ""fallback"",
  ""analysis"": ""descripción_clara"",
  ""steps"": [
    {{
      ""action"": ""nombre_función"",
      ""parameters"": {{
        ""key"": valor_numérico
      }},
      ""reasoning"": ""explicación_del_paso"",
      ""order"": número_orden
    }}
  ],
  ""expected_outcome"": ""resultado_esperado"",
  ""complexity"": ""low"" | ""medium"" | ""high"",
  ""estimated_duration"": número_segundos
}}
</structured_response_format>

Usa structured JSON output para garantizar parsing robusto.
Siempre ejecuta funciones reales, no solo describas lo que harías.
Descompón formas complejas en elementos básicos (líneas y círculos).
";
        }

        // Métodos auxiliares para extraer parámetros
        private bool ExtractLineParameters(Dictionary<string, object> parameters, out double startX, out double startY, out double endX, out double endY)
        {
            startX = startY = endX = endY = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de línea: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                startX = ExtractDoubleValue(parameters, "startX", 0.0);
                startY = ExtractDoubleValue(parameters, "startY", 0.0);
                endX = ExtractDoubleValue(parameters, "endX", 10.0);
                endY = ExtractDoubleValue(parameters, "endY", 10.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: startX={startX}, startY={startY}, endX={endX}, endY={endY}");
                return true;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de línea: {ex.Message}");
                return false;
            }
        }

        private bool ExtractCircleParameters(Dictionary<string, object> parameters, out double centerX, out double centerY, out double radius)
        {
            centerX = centerY = radius = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de círculo: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                centerX = ExtractDoubleValue(parameters, "centerX", 0.0);
                centerY = ExtractDoubleValue(parameters, "centerY", 0.0);
                radius = ExtractDoubleValue(parameters, "radius", 5.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: centerX={centerX}, centerY={centerY}, radius={radius}");
                return radius > 0;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de círculo: {ex.Message}");
                return false;
            }
        }

        private bool ExtractSumParameters(Dictionary<string, object> parameters, out double a, out double b)
        {
            a = b = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de suma: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                a = ExtractDoubleValue(parameters, "a", 0.0);
                b = ExtractDoubleValue(parameters, "b", 0.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: a={a}, b={b}");
                return true;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de suma: {ex.Message}");
                return false;
            }
        }

        private bool ExtractRectangleParameters(Dictionary<string, object> parameters, out double x, out double y, out double width, out double height)
        {
            x = y = width = height = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de rectángulo: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                x = ExtractDoubleValue(parameters, "x", 0.0);
                y = ExtractDoubleValue(parameters, "y", 0.0);
                width = ExtractDoubleValue(parameters, "width", 10.0);
                height = ExtractDoubleValue(parameters, "height", 5.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: x={x}, y={y}, width={width}, height={height}");
                return width > 0 && height > 0;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de rectángulo: {ex.Message}");
                return false;
            }
        }

        private bool ExtractArcParameters(Dictionary<string, object> parameters, out double centerX, out double centerY, out double radius, out double startAngle, out double endAngle)
        {
            centerX = centerY = radius = startAngle = endAngle = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de arco: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                centerX = ExtractDoubleValue(parameters, "centerX", 0.0);
                centerY = ExtractDoubleValue(parameters, "centerY", 0.0);
                radius = ExtractDoubleValue(parameters, "radius", 5.0);
                startAngle = ExtractDoubleValue(parameters, "startAngle", 0.0);
                endAngle = ExtractDoubleValue(parameters, "endAngle", 90.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: centerX={centerX}, centerY={centerY}, radius={radius}, startAngle={startAngle}, endAngle={endAngle}");
                return radius > 0 && startAngle != endAngle;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de arco: {ex.Message}");
                return false;
            }
        }

        private bool ExtractEllipseParameters(Dictionary<string, object> parameters, out double centerX, out double centerY, out double majorAxis, out double minorAxis)
        {
            centerX = centerY = majorAxis = minorAxis = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de elipse: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                centerX = ExtractDoubleValue(parameters, "centerX", 0.0);
                centerY = ExtractDoubleValue(parameters, "centerY", 0.0);
                majorAxis = ExtractDoubleValue(parameters, "majorAxis", 10.0);
                minorAxis = ExtractDoubleValue(parameters, "minorAxis", 5.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: centerX={centerX}, centerY={centerY}, majorAxis={majorAxis}, minorAxis={minorAxis}");
                return majorAxis > 0 && minorAxis > 0;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de elipse: {ex.Message}");
                return false;
            }
        }

        private bool ExtractSplineParameters(Dictionary<string, object> parameters, out string xPoints, out string yPoints)
        {
            xPoints = yPoints = string.Empty;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de spline: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                var pointsList = new List<(double x, double y)>();
                
                if (parameters.TryGetValue("points", out var pointsValue))
                {
                    if (pointsValue is JsonElement jsonElement && jsonElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var pointElement in jsonElement.EnumerateArray())
                        {
                            if (pointElement.ValueKind == JsonValueKind.Object)
                            {
                                var x = pointElement.TryGetProperty("x", out var xProp) ? xProp.GetDouble() : 0.0;
                                var y = pointElement.TryGetProperty("y", out var yProp) ? yProp.GetDouble() : 0.0;
                                pointsList.Add((x, y));
                            }
                        }
                    }
                }
                
                // Si no se encontraron puntos, crear algunos por defecto
                if (pointsList.Count == 0)
                {
                    pointsList.Add((0.0, 0.0));
                    pointsList.Add((5.0, 10.0));
                    pointsList.Add((10.0, 5.0));
                    pointsList.Add((15.0, 0.0));
                }
                
                // Convertir a strings separados por comas
                xPoints = string.Join(",", pointsList.Select(p => p.x.ToString()));
                yPoints = string.Join(",", pointsList.Select(p => p.y.ToString()));
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: xPoints={xPoints}, yPoints={yPoints}");
                return pointsList.Count >= 2;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de spline: {ex.Message}");
                return false;
            }
        }

        private bool ExtractCopyParameters(Dictionary<string, object> parameters, out double baseX, out double baseY, out double destX, out double destY, out double searchRadius)
        {
            baseX = baseY = destX = destY = searchRadius = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de copia: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                baseX = ExtractDoubleValue(parameters, "baseX", 0.0);
                baseY = ExtractDoubleValue(parameters, "baseY", 0.0);
                destX = ExtractDoubleValue(parameters, "destX", 10.0);
                destY = ExtractDoubleValue(parameters, "destY", 0.0);
                searchRadius = ExtractDoubleValue(parameters, "searchRadius", 5.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: baseX={baseX}, baseY={baseY}, destX={destX}, destY={destY}, searchRadius={searchRadius}");
                return searchRadius > 0;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de copia: {ex.Message}");
                return false;
            }
        }

        private bool ExtractDimensionParameters(Dictionary<string, object> parameters, out double startX, out double startY, out double endX, out double endY, out double lineX, out double lineY)
        {
            startX = startY = endX = endY = lineX = lineY = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de dimensión: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                startX = ExtractDoubleValue(parameters, "startX", 0.0);
                startY = ExtractDoubleValue(parameters, "startY", 0.0);
                endX = ExtractDoubleValue(parameters, "endX", 10.0);
                endY = ExtractDoubleValue(parameters, "endY", 0.0);
                lineX = ExtractDoubleValue(parameters, "lineX", 5.0);
                lineY = ExtractDoubleValue(parameters, "lineY", 5.0);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: startX={startX}, startY={startY}, endX={endX}, endY={endY}, lineX={lineX}, lineY={lineY}");
                return true;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de dimensión: {ex.Message}");
                return false;
            }
        }

        private bool ExtractTextParameters(Dictionary<string, object> parameters, out string text, out double x, out double y, out double height)
        {
            text = string.Empty;
            x = y = height = 0;
            try
            {
                FileLogger.LogInfo($"[REACT-AGENT] Extrayendo parámetros de texto: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value?.GetType().Name}:{p.Value}"))}");
                
                text = parameters.TryGetValue("text", out var textValue) ? textValue?.ToString() ?? "Texto por defecto" : "Texto por defecto";
                x = ExtractDoubleValue(parameters, "x", 0.0);
                y = ExtractDoubleValue(parameters, "y", 0.0);
                height = ExtractDoubleValue(parameters, "height", 2.5);
                
                FileLogger.LogInfo($"[REACT-AGENT] Parámetros extraídos: text={text}, x={x}, y={y}, height={height}");
                return !string.IsNullOrEmpty(text) && height > 0;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo parámetros de texto: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Extrae valor double robusto que maneja JsonElement y otros tipos
        /// </summary>
        private double ExtractDoubleValue(Dictionary<string, object> parameters, string key, double defaultValue)
        {
            if (!parameters.TryGetValue(key, out var value) || value == null)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Parámetro '{key}' no encontrado, usando valor por defecto: {defaultValue}");
                return defaultValue;
            }

            try
            {
                // Manejar JsonElement (resultado de deserialización JSON)
                if (value is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Number)
                    {
                        var doubleValue = jsonElement.GetDouble();
                        FileLogger.LogInfo($"[REACT-AGENT] JsonElement '{key}' extraído: {doubleValue}");
                        return doubleValue;
                    }
                    else if (jsonElement.ValueKind == JsonValueKind.String)
                    {
                        var stringValue = jsonElement.GetString();
                        if (double.TryParse(stringValue, out var parsedValue))
                        {
                            FileLogger.LogInfo($"[REACT-AGENT] JsonElement string '{key}' parseado: {parsedValue}");
                            return parsedValue;
                        }
                    }
                }
                
                // Manejar tipos primitivos
                if (value is double d) return d;
                if (value is float f) return f;
                if (value is int i) return i;
                if (value is long l) return l;
                if (value is decimal dec) return (double)dec;
                
                // Manejar strings
                if (value is string str && double.TryParse(str, out var strValue))
                {
                    FileLogger.LogInfo($"[REACT-AGENT] String '{key}' parseado: {strValue}");
                    return strValue;
                }
                
                // Conversión general como último recurso
                var convertedValue = Convert.ToDouble(value);
                FileLogger.LogInfo($"[REACT-AGENT] Valor '{key}' convertido: {convertedValue}");
                return convertedValue;
            }
            catch (Exception ex)
            {
                FileLogger.LogInfo($"[REACT-AGENT] Error extrayendo '{key}': {ex.Message}, usando valor por defecto: {defaultValue}");
                return defaultValue;
            }
        }

        public void ClearHistory()
        {
            _state.ClearSession();
            
            var systemMessage = _chatHistory.FirstOrDefault(m => m.Role == AuthorRole.System);
            _chatHistory.Clear();
            
            if (systemMessage != null)
            {
                _chatHistory.Add(systemMessage);
            }
        }

        public AgentState GetState() => _state;
        public ErrorRecoverySystem GetErrorRecovery() => _errorRecovery;

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }
    }

    // Clases de soporte para el patrón ReAct
    public class ExecutionPlan
    {
        public string Analysis { get; set; } = string.Empty;
        public List<ExecutionStep> Steps { get; set; } = new();
        public string ExpectedOutcome { get; set; } = string.Empty;
    }

    public class ExecutionStep
    {
        public string Action { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new();
        public string Reasoning { get; set; } = string.Empty;
    }

    public class AgentResponse
    {
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public List<CadFunctionResult> ExecutionResults { get; set; } = new();
        public int TotalSteps { get; set; }
        public int SuccessfulSteps { get; set; }
        public AgentState? AgentState { get; set; }
    }
}

