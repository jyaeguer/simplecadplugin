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
    /// Herramientas avanzadas de AutoCAD mejoradas con CadFunctionResult
    /// Implementación siguiendo el patrón del informe de arquitectura
    /// </summary>
    public class AutoCADToolsImproved
    {
        [KernelFunction, Description("Función de prueba para verificar que el system funciona correctamente")]
        public static async Task<CadFunctionResult> TestAutoCADFunction()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] === FUNCIÓN DE PRUEBA EJECUTADA ===");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                
                await Task.Delay(50); // Simular trabajo
                
                var result = CadFunctionResult.CreateSuccess("✅ Función de prueba ejecutada correctamente");
                result.AddMetadata("test_type", "basic_function");
                result.AddMetadata("execution_time", DateTime.Now);
                result.AddMetadata("function_calling_status", "working");
                
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Error en función de prueba: {ex.Message}");
                return CadFunctionResult.CreateError("Error en función de prueba", ex);
            }
        }

        [KernelFunction, Description("Dibuja una línea recta entre dos puntos en AutoCAD")]
        public static Task<CadFunctionResult> DrawLine(
            [Description("Coordenada X del punto inicial")] double startX,
            [Description("Coordenada Y del punto inicial")] double startY,
            [Description("Coordenada X del punto final")] double endX,
            [Description("Coordenada Y del punto final")] double endY)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Timestamp: {timestamp}");
            System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Parámetros: ({startX}, {startY}) → ({endX}, {endY})");
            
            try
            {
                ObjectId? lineId = null;
                
                // Ejecutar directamente en el hilo principal de AutoCAD (NO usar Task.Run)
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...");
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }
                
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: {doc.Name}");
                
                using (doc.LockDocument())
                {
                    System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...");
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Creando línea...");
                        var line = new Line(new Point3d(startX, startY, 0), new Point3d(endX, endY, 0));
                        lineId = btr.AppendEntity(line);
                        tr.AddNewlyCreatedDBObject(line, true);
                        System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...");
                        tr.Commit();
                        System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!");
                    }
                }
                
                // Forzar regeneración del viewport
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...");
                var ed = doc.Editor;
                ed.Regen();
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!");

                var result = CadFunctionResult.CreateSuccess(
                    $"🔹 LÍNEA DIBUJADA EXITOSAMENTE desde ({startX:F1}, {startY:F1}) hasta ({endX:F1}, {endY:F1}) a las {timestamp} ✅", 
                    null, 
                    lineId);
                
                result.AddMetadata("entity_type", "Line");
                result.AddMetadata("start_point", new { X = startX, Y = startY });
                result.AddMetadata("end_point", new { X = endX, Y = endY });
                result.AddMetadata("length", Math.Sqrt(Math.Pow(endX - startX, 2) + Math.Pow(endY - startY, 2)));
                result.AddMetadata("execution_time", timestamp);
                
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====");
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var errorMsg = $"❌ ERROR REAL: {ex.Message} - Coords: ({startX}, {startY}) to ({endX}, {endY}) - Time: {timestamp}";
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE ERROR =====");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] {errorMsg}");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] Stack: {ex.StackTrace}");
                
                var result = CadFunctionResult.CreateError(errorMsg, ex);
                result.AddMetadata("attempted_coordinates", new { startX, startY, endX, endY });
                result.AddMetadata("execution_time", timestamp);
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Dibuja un círculo con centro y radio especificados")]
        public static Task<CadFunctionResult> DrawCircle(
            [Description("Coordenada X del centro")] double centerX,
            [Description("Coordenada Y del centro")] double centerY,
            [Description("Radio del círculo")] double radius)
        {
            try
            {
                if (radius <= 0)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("El radio debe ser mayor que cero"));
                }

                ObjectId? circleId = null;
                
                // Ejecutar directamente en el hilo principal de AutoCAD (NO usar Task.Run)
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        var circle = new Circle(new Point3d(centerX, centerY, 0), Vector3d.ZAxis, radius);
                        circleId = btr.AppendEntity(circle);
                        tr.AddNewlyCreatedDBObject(circle, true);
                        tr.Commit();
                    }
                }

                var result = CadFunctionResult.CreateSuccess(
                    $"🔸 Círculo dibujado en ({centerX:F1}, {centerY:F1}) con radio {radius:F1} ✅", 
                    null, 
                    circleId);
                
                result.AddMetadata("entity_type", "Circle");
                result.AddMetadata("center_point", new { X = centerX, Y = centerY });
                result.AddMetadata("radius", radius);
                result.AddMetadata("area", Math.PI * radius * radius);
                result.AddMetadata("circumference", 2 * Math.PI * radius);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al dibujar círculo: {ex.Message}", ex);
                result.AddMetadata("attempted_circle", new { centerX, centerY, radius });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Obtiene información sobre las entidades en el dibujo actual")]
        public static Task<CadFunctionResult> GetDrawingInfo()
        {
            try
            {
                // Ejecutar directamente en el hilo principal de AutoCAD (NO usar Task.Run)
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead);
                        
                        var entityCounts = new Dictionary<string, int>();
                        var totalEntities = 0;
                        
                        foreach (ObjectId objId in btr)
                        {
                            var entity = tr.GetObject(objId, OpenMode.ForRead) as Entity;
                            if (entity != null)
                            {
                                totalEntities++;
                                var typeName = entity.GetRXClass().Name;
                                entityCounts[typeName] = entityCounts.GetValueOrDefault(typeName, 0) + 1;
                            }
                        }
                        
                        tr.Commit();
                        
                        var info = new { TotalEntities = totalEntities, EntityCounts = entityCounts, DocumentName = doc.Name };

                        string message;
                        if (info.TotalEntities == 0)
                        {
                            message = "📋 El dibujo está vacío";
                        }
                        else
                        {
                            message = $"📋 Dibujo '{info.DocumentName}' contiene {info.TotalEntities} entidad(es)";
                        }

                        var result = CadFunctionResult.CreateSuccess(message, info);
                        result.AddMetadata("scan_time", DateTime.Now);
                        result.AddMetadata("entity_count", info.TotalEntities);
                        result.AddMetadata("entity_breakdown", info.EntityCounts);
                        result.AddMetadata("document_name", info.DocumentName);
                        
                        return Task.FromResult(result);
                    }
                }
            }
            catch (Exception ex)
            {
                return Task.FromResult(CadFunctionResult.CreateError($"Error al obtener información del dibujo: {ex.Message}", ex));
            }
        }

        [KernelFunction, Description("Dibuja un rectángulo especificando esquinas opuestas")]
        public static Task<CadFunctionResult> DrawRectangle(
            [Description("Coordenada X de la esquina inferior izquierda")] double x1,
            [Description("Coordenada Y de la esquina inferior izquierda")] double y1,
            [Description("Coordenada X de la esquina superior derecha")] double x2,
            [Description("Coordenada Y de la esquina superior derecha")] double y2)
        {
            try
            {
                if (x1 >= x2 || y1 >= y2)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("Las coordenadas deben formar un rectángulo válido (x1 < x2, y1 < y2)"));
                }

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                var rectangleIds = new List<ObjectId>();
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        
                        // Crear las 4 líneas del rectángulo
                        var lines = new[]
                        {
                            new Line(new Point3d(x1, y1, 0), new Point3d(x2, y1, 0)), // Inferior
                            new Line(new Point3d(x2, y1, 0), new Point3d(x2, y2, 0)), // Derecha
                            new Line(new Point3d(x2, y2, 0), new Point3d(x1, y2, 0)), // Superior
                            new Line(new Point3d(x1, y2, 0), new Point3d(x1, y1, 0))  // Izquierda
                        };
                        
                        foreach (var line in lines)
                        {
                            var lineId = btr.AppendEntity(line);
                            tr.AddNewlyCreatedDBObject(line, true);
                            rectangleIds.Add(lineId);
                        }
                        
                        tr.Commit();
                    }
                }

                var width = Math.Abs(x2 - x1);
                var height = Math.Abs(y2 - y1);
                var result = CadFunctionResult.CreateSuccess(
                    $"🔲 Rectángulo dibujado: {width:F1} x {height:F1} en ({x1:F1}, {y1:F1}) ✅");
                
                result.AddMetadata("entity_type", "Rectangle");
                result.AddMetadata("corner1", new { X = x1, Y = y1 });
                result.AddMetadata("corner2", new { X = x2, Y = y2 });
                result.AddMetadata("width", width);
                result.AddMetadata("height", height);
                result.AddMetadata("area", width * height);
                result.AddMetadata("perimeter", 2 * (width + height));
                result.AddMetadata("entities_created", rectangleIds.Count);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al dibujar rectángulo: {ex.Message}", ex);
                result.AddMetadata("attempted_rectangle", new { x1, y1, x2, y2 });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Dibuja un arco especificando centro, radio, ángulo inicial y ángulo final")]
        public static Task<CadFunctionResult> DrawArc(
            [Description("Coordenada X del centro")] double centerX,
            [Description("Coordenada Y del centro")] double centerY,
            [Description("Radio del arco")] double radius,
            [Description("Ángulo inicial en grados (0° = este, 90° = norte)")] double startAngle,
            [Description("Ángulo final en grados")] double endAngle)
        {
            try
            {
                if (radius <= 0)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("El radio debe ser mayor que cero"));
                }

                // Convertir ángulos de grados a radianes
                var startAngleRad = startAngle * Math.PI / 180.0;
                var endAngleRad = endAngle * Math.PI / 180.0;

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                ObjectId? arcId = null;
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        var arc = new Arc(new Point3d(centerX, centerY, 0), radius, startAngleRad, endAngleRad);
                        arcId = btr.AppendEntity(arc);
                        tr.AddNewlyCreatedDBObject(arc, true);
                        tr.Commit();
                    }
                }

                var arcLength = Math.Abs(endAngleRad - startAngleRad) * radius;
                var result = CadFunctionResult.CreateSuccess(
                    $"🌙 Arco dibujado: centro ({centerX:F1}, {centerY:F1}), radio {radius:F1}, desde {startAngle:F0}° hasta {endAngle:F0}° ✅",
                    null,
                    arcId);
                
                result.AddMetadata("entity_type", "Arc");
                result.AddMetadata("center_point", new { X = centerX, Y = centerY });
                result.AddMetadata("radius", radius);
                result.AddMetadata("start_angle_degrees", startAngle);
                result.AddMetadata("end_angle_degrees", endAngle);
                result.AddMetadata("arc_length", arcLength);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al dibujar arco: {ex.Message}", ex);
                result.AddMetadata("attempted_arc", new { centerX, centerY, radius, startAngle, endAngle });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Dibuja una elipse especificando centro, eje mayor y relación de ejes")]
        public static Task<CadFunctionResult> DrawEllipse(
            [Description("Coordenada X del centro")] double centerX,
            [Description("Coordenada Y del centro")] double centerY,
            [Description("Longitud del semieje mayor")] double majorAxis,
            [Description("Relación entre eje menor y mayor (0.1 a 1.0)")] double axisRatio)
        {
            try
            {
                if (majorAxis <= 0)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("El eje mayor debe ser mayor que cero"));
                }
                
                if (axisRatio <= 0 || axisRatio > 1.0)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("La relación de ejes debe estar entre 0.1 y 1.0"));
                }

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                ObjectId? ellipseId = null;
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        
                        var center = new Point3d(centerX, centerY, 0);
                        var majorAxisVector = new Vector3d(majorAxis, 0, 0); // Eje mayor horizontal
                        var ellipse = new Ellipse(center, Vector3d.ZAxis, majorAxisVector, axisRatio, 0, 2 * Math.PI);
                        
                        ellipseId = btr.AppendEntity(ellipse);
                        tr.AddNewlyCreatedDBObject(ellipse, true);
                        tr.Commit();
                    }
                }

                var minorAxis = majorAxis * axisRatio;
                var result = CadFunctionResult.CreateSuccess(
                    $"🥚 Elipse dibujada: centro ({centerX:F1}, {centerY:F1}), ejes {majorAxis:F1} x {minorAxis:F1} ✅",
                    null,
                    ellipseId);
                
                result.AddMetadata("entity_type", "Ellipse");
                result.AddMetadata("center_point", new { X = centerX, Y = centerY });
                result.AddMetadata("major_axis", majorAxis);
                result.AddMetadata("minor_axis", minorAxis);
                result.AddMetadata("axis_ratio", axisRatio);
                result.AddMetadata("area", Math.PI * majorAxis * minorAxis);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al dibujar elipse: {ex.Message}", ex);
                result.AddMetadata("attempted_ellipse", new { centerX, centerY, majorAxis, axisRatio });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Dibuja una spline (curva suave) através de puntos especificados")]
        public static Task<CadFunctionResult> DrawSpline(
            [Description("Lista de coordenadas X separadas por comas")] string xPoints,
            [Description("Lista de coordenadas Y separadas por comas")] string yPoints)
        {
            try
            {
                var xCoords = xPoints.Split(',').Select(x => double.Parse(x.Trim())).ToArray();
                var yCoords = yPoints.Split(',').Select(y => double.Parse(y.Trim())).ToArray();
                
                if (xCoords.Length != yCoords.Length)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("Las listas de coordenadas X e Y deben tener la misma longitud"));
                }
                
                if (xCoords.Length < 2)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("Se necesitan al menos 2 puntos para crear una spline"));
                }

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                ObjectId? splineId = null;
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        
                        var points = new Point3dCollection();
                        for (int i = 0; i < xCoords.Length; i++)
                        {
                            points.Add(new Point3d(xCoords[i], yCoords[i], 0));
                        }
                        
                        var spline = new Spline(points, 3, 0.0); // Grado 3 (cúbico), tolerancia 0.0
                        splineId = btr.AppendEntity(spline);
                        tr.AddNewlyCreatedDBObject(spline, true);
                        tr.Commit();
                    }
                }

                var result = CadFunctionResult.CreateSuccess(
                    $"🌊 Spline dibujada através de {xCoords.Length} puntos ✅",
                    null,
                    splineId);
                
                result.AddMetadata("entity_type", "Spline");
                result.AddMetadata("point_count", xCoords.Length);
                result.AddMetadata("degree", 3);
                result.AddMetadata("points", xCoords.Zip(yCoords, (x, y) => new { X = x, Y = y }).ToArray());
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al dibujar spline: {ex.Message}", ex);
                result.AddMetadata("attempted_points", new { xPoints, yPoints });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Copia una entidad especificando punto base y punto de destino")]
        public static Task<CadFunctionResult> CopyEntity(
            [Description("Coordenada X del punto de referencia original")] double baseX,
            [Description("Coordenada Y del punto de referencia original")] double baseY,
            [Description("Coordenada X del punto de destino")] double destX,
            [Description("Coordenada Y del punto de destino")] double destY,
            [Description("Distancia máxima para buscar entidades cerca del punto base")] double searchRadius = 5.0)
        {
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                var copiedEntities = new List<ObjectId>();
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        var basePoint = new Point3d(baseX, baseY, 0);
                        var displacement = new Vector3d(destX - baseX, destY - baseY, 0);
                        
                        // Buscar entidades cerca del punto base
                        var entitiesToCopy = new List<Entity>();
                        foreach (ObjectId objId in btr)
                        {
                            var entity = tr.GetObject(objId, OpenMode.ForRead) as Entity;
                            if (entity != null)
                            {
                                var extents = entity.GeometricExtents;
                                var center = new Point3d(
                                    (extents.MinPoint.X + extents.MaxPoint.X) / 2,
                                    (extents.MinPoint.Y + extents.MaxPoint.Y) / 2,
                                    0);
                                
                                if (center.DistanceTo(basePoint) <= searchRadius)
                                {
                                    entitiesToCopy.Add(entity);
                                }
                            }
                        }
                        
                        if (entitiesToCopy.Count == 0)
                        {
                            tr.Commit();
                            return Task.FromResult(CadFunctionResult.CreateError(
                                $"No se encontraron entidades dentro de {searchRadius:F1} unidades del punto ({baseX:F1}, {baseY:F1})"));
                        }
                        
                        // Copiar las entidades encontradas
                        foreach (var entity in entitiesToCopy)
                        {
                            var copy = entity.Clone() as Entity;
                            if (copy != null)
                            {
                                copy.TransformBy(Matrix3d.Displacement(displacement));
                                var copyId = btr.AppendEntity(copy);
                                tr.AddNewlyCreatedDBObject(copy, true);
                                copiedEntities.Add(copyId);
                            }
                        }
                        
                        tr.Commit();
                    }
                }

                var result = CadFunctionResult.CreateSuccess(
                    $"📋 {copiedEntities.Count} entidad(es) copiada(s) desde ({baseX:F1}, {baseY:F1}) hasta ({destX:F1}, {destY:F1}) ✅");
                
                result.AddMetadata("operation_type", "Copy");
                result.AddMetadata("base_point", new { X = baseX, Y = baseY });
                result.AddMetadata("destination_point", new { X = destX, Y = destY });
                result.AddMetadata("search_radius", searchRadius);
                result.AddMetadata("entities_copied", copiedEntities.Count);
                result.AddMetadata("displacement", new { X = destX - baseX, Y = destY - baseY });
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al copiar entidades: {ex.Message}", ex);
                result.AddMetadata("attempted_copy", new { baseX, baseY, destX, destY, searchRadius });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Agrega una dimensión lineal entre dos puntos")]
        public static Task<CadFunctionResult> AddLinearDimension(
            [Description("Coordenada X del primer punto")] double x1,
            [Description("Coordenada Y del primer punto")] double y1,
            [Description("Coordenada X del segundo punto")] double x2,
            [Description("Coordenada Y del segundo punto")] double y2,
            [Description("Coordenada X de la línea de dimensión")] double dimLineX,
            [Description("Coordenada Y de la línea de dimensión")] double dimLineY)
        {
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                ObjectId? dimensionId = null;
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        
                        var pt1 = new Point3d(x1, y1, 0);
                        var pt2 = new Point3d(x2, y2, 0);
                        var dimLine = new Point3d(dimLineX, dimLineY, 0);
                        
                        var dimension = new AlignedDimension(pt1, pt2, dimLine, "", ObjectId.Null);
                        dimensionId = btr.AppendEntity(dimension);
                        tr.AddNewlyCreatedDBObject(dimension, true);
                        tr.Commit();
                    }
                }

                var distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
                var result = CadFunctionResult.CreateSuccess(
                    $"📏 Dimensión lineal agregada: {distance:F2} unidades entre ({x1:F1}, {y1:F1}) y ({x2:F1}, {y2:F1}) ✅",
                    null,
                    dimensionId);
                
                result.AddMetadata("entity_type", "AlignedDimension");
                result.AddMetadata("point1", new { X = x1, Y = y1 });
                result.AddMetadata("point2", new { X = x2, Y = y2 });
                result.AddMetadata("dimension_line_point", new { X = dimLineX, Y = dimLineY });
                result.AddMetadata("measured_distance", distance);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al agregar dimensión: {ex.Message}", ex);
                result.AddMetadata("attempted_dimension", new { x1, y1, x2, y2, dimLineX, dimLineY });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Agrega texto en una posición específica")]
        public static Task<CadFunctionResult> AddText(
            [Description("Texto a insertar")] string text,
            [Description("Coordenada X de inserción")] double x,
            [Description("Coordenada Y de inserción")] double y,
            [Description("Altura del texto")] double height = 2.5,
            [Description("Ángulo de rotación en grados")] double rotation = 0.0)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return Task.FromResult(CadFunctionResult.CreateError("El texto no puede estar vacío"));
                }
                
                if (height <= 0)
                {
                    return Task.FromResult(CadFunctionResult.CreateError("La altura del texto debe ser mayor que cero"));
                }

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                {
                    throw new Exception("No hay documento activo de AutoCAD");
                }

                ObjectId? textId = null;
                
                using (doc.LockDocument())
                {
                    var db = doc.Database;
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                        
                        var position = new Point3d(x, y, 0);
                        var rotationRad = rotation * Math.PI / 180.0;
                        var dbText = new DBText();
                        
                        dbText.Position = position;
                        dbText.TextString = text;
                        dbText.Height = height;
                        dbText.Rotation = rotationRad;
                        
                        textId = btr.AppendEntity(dbText);
                        tr.AddNewlyCreatedDBObject(dbText, true);
                        tr.Commit();
                    }
                }

                var result = CadFunctionResult.CreateSuccess(
                    $"📝 Texto agregado: '{text}' en ({x:F1}, {y:F1}) ✅",
                    null,
                    textId);
                
                result.AddMetadata("entity_type", "DBText");
                result.AddMetadata("text_content", text);
                result.AddMetadata("position", new { X = x, Y = y });
                result.AddMetadata("height", height);
                result.AddMetadata("rotation_degrees", rotation);
                result.AddMetadata("character_count", text.Length);
                
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var result = CadFunctionResult.CreateError($"Error al agregar texto: {ex.Message}", ex);
                result.AddMetadata("attempted_text", new { text, x, y, height, rotation });
                return Task.FromResult(result);
            }
        }

        [KernelFunction, Description("Función de cálculo matemático simple para probar function calling sin dependencias")]
        public static async Task<CadFunctionResult> CalculateSum(
            [Description("Primer número")] double a,
            [Description("Segundo número")] double b)
        {
            try
            {
                await Task.Delay(50);
                var result = a + b;
                var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                System.Diagnostics.Debug.WriteLine($"[AUTOCAD-TOOLS-IMPROVED] CalculateSum({a}, {b}) = {result} a las {timestamp}");
                
                var functionResult = CadFunctionResult.CreateSuccess($"🔢 Cálculo: {a} + {b} = {result}", result);
                functionResult.AddMetadata("operation", "sum");
                functionResult.AddMetadata("operand_a", a);
                functionResult.AddMetadata("operand_b", b);
                functionResult.AddMetadata("calculation_result", result);
                functionResult.AddMetadata("execution_time", timestamp);
                
                return functionResult;
            }
            catch (Exception ex)
            {
                return CadFunctionResult.CreateError($"Error en cálculo: {ex.Message}", ex);
            }
        }
    }
}
