using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.ComponentModel;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Microsoft.SemanticKernel;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Herramientas avanzadas de AutoCAD para Semantic Kernel
    /// Implementación completa con atributos para function calling automático
    /// </summary>
    public class AutoCADTools
    {
        [KernelFunction, Description("Dibuja una línea recta entre dos puntos en AutoCAD")]
        public static async Task<string> DrawLine(
            [Description("Coordenada X del punto inicial")] double startX,
            [Description("Coordenada Y del punto inicial")] double startY,
            [Description("Coordenada X del punto final")] double endX,
            [Description("Coordenada Y del punto final")] double endY)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] ===== DRAWLINE LLAMADA =====");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Timestamp: {timestamp}");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Parámetros: ({startX}, {startY}) → ({endX}, {endY})");
            
            try
            {
                await Task.Run(() =>
                {
                    System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Obteniendo documento activo...");
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    if (doc == null)
                    {
                        throw new Exception("No hay documento activo de AutoCAD");
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Documento encontrado: {doc.Name}");
                    
                    using (doc.LockDocument())
                    {
                        System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Documento bloqueado, iniciando transacción...");
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Creando línea...");
                            var line = new Line(new Point3d(startX, startY, 0), new Point3d(endX, endY, 0));
                            btr.AppendEntity(line);
                            tr.AddNewlyCreatedDBObject(line, true);
                            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Línea creada, confirmando transacción...");
                            tr.Commit();
                            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Transacción confirmada exitosamente!");
                        }
                    }
                    
                    // Forzar regeneración del viewport
                    System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Regenerando viewport...");
                    var ed = doc.Editor;
                    ed.Regen();
                    System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Viewport regenerado!");
                });

                var result = $"🔹 LÍNEA DIBUJADA EXITOSAMENTE desde ({startX:F1}, {startY:F1}) hasta ({endX:F1}, {endY:F1}) a las {timestamp} ✅";
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] ===== DRAWLINE EXITOSA =====");
                return result;
            }
            catch (Exception ex)
            {
                var error = $"❌ ERROR REAL: {ex.Message} - Coords: ({startX}, {startY}) to ({endX}, {endY}) - Time: {timestamp}";
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] ===== DRAWLINE ERROR =====");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] {error}");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] Stack: {ex.StackTrace}");
                return error;
            }
        }

        [KernelFunction, Description("Dibuja un círculo con centro y radio especificados")]
        public static async Task<string> DrawCircle(
            [Description("Coordenada X del centro")] double centerX,
            [Description("Coordenada Y del centro")] double centerY,
            [Description("Radio del círculo")] double radius)
        {
            try
            {
                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            var circle = new Circle(new Point3d(centerX, centerY, 0), Vector3d.ZAxis, radius);
                            btr.AppendEntity(circle);
                            tr.AddNewlyCreatedDBObject(circle, true);
                            tr.Commit();
                        }
                    }
                });

                return $"🔸 Dibujando círculo en ({centerX:F1}, {centerY:F1}) con radio {radius:F1}... ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al dibujar círculo: {ex.Message}";
            }
        }

        [KernelFunction, Description("Dibuja un rectángulo definido por dos esquinas opuestas")]
        public static async Task<string> DrawRectangle(
            [Description("Coordenada X de la primera esquina")] double x1,
            [Description("Coordenada Y de la primera esquina")] double y1,
            [Description("Coordenada X de la esquina opuesta")] double x2,
            [Description("Coordenada Y de la esquina opuesta")] double y2)
        {
            try
            {
                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            
                            // Crear polilínea rectangular
                            var polyline = new Polyline();
                            polyline.AddVertexAt(0, new Point2d(x1, y1), 0, 0, 0);
                            polyline.AddVertexAt(1, new Point2d(x2, y1), 0, 0, 0);
                            polyline.AddVertexAt(2, new Point2d(x2, y2), 0, 0, 0);
                            polyline.AddVertexAt(3, new Point2d(x1, y2), 0, 0, 0);
                            polyline.Closed = true;
                            
                            btr.AppendEntity(polyline);
                            tr.AddNewlyCreatedDBObject(polyline, true);
                            tr.Commit();
                        }
                    }
                });

                return $"🔷 Dibujando rectángulo desde ({x1:F1}, {y1:F1}) hasta ({x2:F1}, {y2:F1})... ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al dibujar rectángulo: {ex.Message}";
            }
        }

        [KernelFunction, Description("Dibuja una polilínea conectando múltiples puntos")]
        public static async Task<string> DrawPolyline(
            [Description("Array de puntos en formato 'x1,y1;x2,y2;x3,y3' etc.")] string points,
            [Description("Si true, cierra la polilínea conectando el último punto con el primero")] bool closed = false)
        {
            try
            {
                // Parsear los puntos
                var pointPairs = points.Split(';')
                    .Select(p => p.Split(','))
                    .Where(p => p.Length == 2)
                    .Select(p => new Point2d(double.Parse(p[0]), double.Parse(p[1])))
                    .ToList();

                if (pointPairs.Count < 2)
                {
                    return "❌ Se requieren al menos 2 puntos para dibujar una polilínea";
                }

                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            
                            var polyline = new Polyline();
                            for (int i = 0; i < pointPairs.Count; i++)
                            {
                                polyline.AddVertexAt(i, pointPairs[i], 0, 0, 0);
                            }
                            polyline.Closed = closed;
                            
                            btr.AppendEntity(polyline);
                            tr.AddNewlyCreatedDBObject(polyline, true);
                            tr.Commit();
                        }
                    }
                });

                return $"🔹 Dibujando polilínea con {pointPairs.Count} puntos" + (closed ? " (cerrada)" : "") + "... ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al dibujar polilínea: {ex.Message}";
            }
        }

        [KernelFunction, Description("Añade texto en una posición específica del dibujo")]
        public static async Task<string> AddText(
            [Description("Coordenada X donde colocar el texto")] double x,
            [Description("Coordenada Y donde colocar el texto")] double y,
            [Description("El texto a insertar")] string text,
            [Description("Altura del texto")] double height = 2.5)
        {
            try
            {
                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            
                            var dbText = new DBText();
                            dbText.Position = new Point3d(x, y, 0);
                            dbText.TextString = text;
                            dbText.Height = height;
                            
                            btr.AppendEntity(dbText);
                            tr.AddNewlyCreatedDBObject(dbText, true);
                            tr.Commit();
                        }
                    }
                });

                return $"📝 Añadiendo texto '{text}' en ({x:F1}, {y:F1})... ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al añadir texto: {ex.Message}";
            }
        }

        [KernelFunction, Description("Dibuja un arco definido por centro, radio y ángulos")]
        public static async Task<string> DrawArc(
            [Description("Coordenada X del centro")] double centerX,
            [Description("Coordenada Y del centro")] double centerY,
            [Description("Radio del arco")] double radius,
            [Description("Ángulo inicial en grados")] double startAngle,
            [Description("Ángulo final en grados")] double endAngle)
        {
            try
            {
                // Convertir grados a radianes
                var startRadians = startAngle * Math.PI / 180.0;
                var endRadians = endAngle * Math.PI / 180.0;

                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            
                            var arc = new Arc(new Point3d(centerX, centerY, 0), radius, startRadians, endRadians);
                            
                            btr.AppendEntity(arc);
                            tr.AddNewlyCreatedDBObject(arc, true);
                            tr.Commit();
                        }
                    }
                });

                return $"🌙 Dibujando arco en ({centerX:F1}, {centerY:F1}) con radio {radius:F1}, desde {startAngle}° hasta {endAngle}°... ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al dibujar arco: {ex.Message}";
            }
        }

        [KernelFunction, Description("Borra todas las entidades del dibujo actual")]
        public static async Task<string> ClearDrawing()
        {
            try
            {
                var deletedCount = 0;
                
                await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                            
                            var entities = new List<ObjectId>();
                            foreach (ObjectId objId in btr)
                            {
                                entities.Add(objId);
                            }
                            
                            foreach (var objId in entities)
                            {
                                var entity = tr.GetObject(objId, OpenMode.ForWrite) as Entity;
                                if (entity != null)
                                {
                                    entity.Erase();
                                    deletedCount++;
                                }
                            }
                            
                            tr.Commit();
                        }
                    }
                });

                return $"🧹 Limpiando dibujo... {deletedCount} entidades eliminadas ✅";
            }
            catch (Exception ex)
            {
                return $"❌ Error al limpiar dibujo: {ex.Message}";
            }
        }

        [KernelFunction, Description("Función de prueba simple que confirma que las funciones se ejecutan y devuelve información de debugging")]
        public static async Task<string> TestFunction()
        {
            await Task.Delay(100); // Simular trabajo
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] ===== TEST FUNCTION EJECUTADA =====");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] TestFunction ejecutada a las {timestamp}");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] ===== TEST FUNCTION EXITOSA =====");
            return $"✅ 🎯 PRUEBA EXITOSA: Función ejecutada a las {timestamp}. ¡El function calling está funcionando correctamente! 🎯 ✅";
        }

        [KernelFunction, Description("Función simple de cálculo matemático para probar function calling sin dependencias de AutoCAD")]
        public static async Task<string> CalculateSum(
            [Description("Primer número")] double a,
            [Description("Segundo número")] double b)
        {
            await Task.Delay(50);
            var result = a + b;
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS] CalculateSum({a}, {b}) = {result} a las {timestamp}");
            return $"🔢 Cálculo: {a} + {b} = {result}";
        }

        [KernelFunction, Description("Devuelve información sobre las herramientas disponibles sin necesidad de AutoCAD")]
        public static async Task<string> ListAvailableTools()
        {
            await Task.Delay(50);
            var tools = new[]
            {
                "DrawLine - Dibuja líneas rectas",
                "DrawCircle - Dibuja círculos", 
                "DrawRectangle - Dibuja rectángulos",
                "DrawPolyline - Dibuja polilíneas",
                "AddText - Añade texto",
                "DrawArc - Dibuja arcos",
                "GetDrawingInfo - Información del dibujo",
                "TestFunction - Función de prueba",
                "CalculateSum - Suma dos números"
            };
            
            System.Diagnostics.Debug.WriteLine("[AUTOCAD-TOOLS] ListAvailableTools ejecutada");
            return $"🛠️ Herramientas disponibles:\n{string.Join("\n", tools.Select(t => $"  • {t}"))}";
        }

        [KernelFunction, Description("Obtiene información sobre las entidades en el dibujo actual")]
        public static async Task<string> GetDrawingInfo()
        {
            try
            {
                var info = await Task.Run(() =>
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    using (doc.LockDocument())
                    {
                        var db = doc.Database;
                        using (var tr = db.TransactionManager.StartTransaction())
                        {
                            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead);
                            
                            var entityCounts = new Dictionary<string, int>();
                            
                            foreach (ObjectId objId in btr)
                            {
                                var entity = tr.GetObject(objId, OpenMode.ForRead) as Entity;
                                if (entity != null)
                                {
                                    var typeName = entity.GetRXClass().Name;
                                    entityCounts[typeName] = entityCounts.GetValueOrDefault(typeName, 0) + 1;
                                }
                            }
                            
                            tr.Commit();
                            return entityCounts;
                        }
                    }
                });

                if (!info.Any())
                {
                    return "📋 El dibujo está vacío";
                }

                var summary = "📋 Información del dibujo:\n";
                foreach (var kvp in info.OrderByDescending(x => x.Value))
                {
                    summary += $"  • {kvp.Key}: {kvp.Value} entidad(es)\n";
                }

                return summary.TrimEnd();
            }
            catch (Exception ex)
            {
                return $"❌ Error al obtener información del dibujo: {ex.Message}";
            }
        }
    }
}