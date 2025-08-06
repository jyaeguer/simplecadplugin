[REACT-AGENT] === INICIANDO SERVICIO REACT CON JSON ROBUSTO ===
[REACT-AGENT] API Key: AIzaSyA1YS...
[REACT-AGENT] Modelo: gemini-2.5-flash
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App\8.0.18\Microsoft.Extensions.DependencyInjection.Abstractions.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App\8.0.18\Microsoft.Extensions.DependencyInjection.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App\8.0.18\Microsoft.Extensions.Logging.Abstractions.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
[REACT-AGENT] Kernel ReAct con JSON estructurado creado exitosamente
[REACT-AGENT] Plugins registrados: 1
[REACT-AGENT] Plugin: AutoCADImproved con 5 funciones
[ERROR-RECOVERY] Alternative strategy registered for DrawLine
[ERROR-RECOVERY] Alternative strategy registered for DrawCircle
[DIAGNOSTIC] === INICIANDO SERVICIO ===
[DIAGNOSTIC] API Key: AIzaSyA1YS...
[DIAGNOSTIC] Modelo: gemini-2.5-flash
[2025-08-05 12:29:06.490] INFO: === DIAGNOSTIC SERVICE STARTING ===
[2025-08-05 12:29:06.492] INFO: API Key: AIzaSyA1YS... Model: gemini-2.5-flash
[DIAGNOSTIC] Kernel creado exitosamente
[DIAGNOSTIC] Plugins registrados: 1
[DIAGNOSTIC] Plugin: AutoCADImproved con 5 funciones
[DIAGNOSTIC]   - TestAutoCADFunction: Función de prueba para verificar que el system funciona correctamente
[DIAGNOSTIC]   - DrawLine: Dibuja una línea recta entre dos puntos en AutoCAD
[DIAGNOSTIC]   - DrawCircle: Dibuja un círculo con centro y radio especificados
[DIAGNOSTIC]   - GetDrawingInfo: Obtiene información sobre las entidades en el dibujo actual
[DIAGNOSTIC]   - CalculateSum: Función de cálculo matemático simple para probar function calling sin dependencias
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\8.0.18\Microsoft.Win32.SystemEvents.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: dibuja una mariposa
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: dibuja una mariposa
[REACT-AGENT] Intentando structured output nativo...
acad.exe (64972): Loaded 'C:\Program Files\Autodesk\AutoCAD 2026\AcCommandToolTips.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
acad.exe (64972): Loaded 'C:\Program Files\Autodesk\AutoCAD 2026\en-US\AcCommandToolTips.resources.dll'. Module was built without symbols.
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\8.0.18\System.Net.NetworkInformation.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "Crear mariposa usando línea para cuerpo y círculos para alas",
  "steps": [
    {
      "action": "DrawLine",
      "parameters": {
        "startX": 0.0,
     ...
acad.exe (64972): Loaded 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\8.0.18\System.ComponentModel.Annotations.dll'. Skipped loading symbols. Module is optimized and the debugger option 'Just My Code' is enabled.
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ✅ Structured output exitoso con 5 pasos
[REACT-AGENT] Plan convertido: 5 pasos
[REACT-AGENT] Plan inicial creado con 5 pasos
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:0.0, startY=JsonElement:-20.0, endX=JsonElement:0.0, endY=JsonElement:20.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:0.0, startY=JsonElement:-20.0, endX=JsonElement:0.0, endY=JsonElement:20.0
[REACT-AGENT] JsonElement 'startX' extraído: 0
[REACT-AGENT] JsonElement 'startY' extraído: -20
[REACT-AGENT] JsonElement 'endX' extraído: 0
[REACT-AGENT] JsonElement 'endY' extraído: 20
[REACT-AGENT] Parámetros extraídos: startX=0, startY=-20, endX=0, endY=20
[REACT-AGENT] Llamando DrawLine(0, -20, 0, 20)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:29:20.301
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (0, -20) → (0, 20)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (0.0, -20.0) hasta (0.0, 20.0) a las 12:29:20.301 ✅
[REACT-AGENT] Ejecutando paso: DrawCircle
[ERROR-RECOVERY] Starting DrawCircle
[REACT-AGENT] Ejecutando función: DrawCircle
[REACT-AGENT] Parámetros recibidos: centerX=JsonElement:-15.0, centerY=JsonElement:10.0, radius=JsonElement:8.0
[REACT-AGENT] Intentando extraer parámetros para DrawCircle
[REACT-AGENT] Extrayendo parámetros de círculo: centerX=JsonElement:-15.0, centerY=JsonElement:10.0, radius=JsonElement:8.0
[REACT-AGENT] JsonElement 'centerX' extraído: -15
[REACT-AGENT] JsonElement 'centerY' extraído: 10
[REACT-AGENT] JsonElement 'radius' extraído: 8
[REACT-AGENT] Parámetros extraídos: centerX=-15, centerY=10, radius=8
[REACT-AGENT] Llamando DrawCircle(-15, 10, 8)
[ERROR-RECOVERY] DrawCircle succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawCircle: 🔸 Círculo dibujado en (-15.0, 10.0) con radio 8.0 ✅
[REACT-AGENT] Ejecutando paso: DrawCircle
[ERROR-RECOVERY] Starting DrawCircle
[REACT-AGENT] Ejecutando función: DrawCircle
[REACT-AGENT] Parámetros recibidos: centerX=JsonElement:15.0, centerY=JsonElement:10.0, radius=JsonElement:8.0
[REACT-AGENT] Intentando extraer parámetros para DrawCircle
[REACT-AGENT] Extrayendo parámetros de círculo: centerX=JsonElement:15.0, centerY=JsonElement:10.0, radius=JsonElement:8.0
[REACT-AGENT] JsonElement 'centerX' extraído: 15
[REACT-AGENT] JsonElement 'centerY' extraído: 10
[REACT-AGENT] JsonElement 'radius' extraído: 8
[REACT-AGENT] Parámetros extraídos: centerX=15, centerY=10, radius=8
[REACT-AGENT] Llamando DrawCircle(15, 10, 8)
[ERROR-RECOVERY] DrawCircle succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawCircle: 🔸 Círculo dibujado en (15.0, 10.0) con radio 8.0 ✅
[REACT-AGENT] Ejecutando paso: DrawCircle
[ERROR-RECOVERY] Starting DrawCircle
[REACT-AGENT] Ejecutando función: DrawCircle
[REACT-AGENT] Parámetros recibidos: centerX=JsonElement:-12.0, centerY=JsonElement:-5.0, radius=JsonElement:6.0
[REACT-AGENT] Intentando extraer parámetros para DrawCircle
[REACT-AGENT] Extrayendo parámetros de círculo: centerX=JsonElement:-12.0, centerY=JsonElement:-5.0, radius=JsonElement:6.0
[REACT-AGENT] JsonElement 'centerX' extraído: -12
[REACT-AGENT] JsonElement 'centerY' extraído: -5
[REACT-AGENT] JsonElement 'radius' extraído: 6
[REACT-AGENT] Parámetros extraídos: centerX=-12, centerY=-5, radius=6
[REACT-AGENT] Llamando DrawCircle(-12, -5, 6)
[ERROR-RECOVERY] DrawCircle succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawCircle: 🔸 Círculo dibujado en (-12.0, -5.0) con radio 6.0 ✅
[REACT-AGENT] Ejecutando paso: DrawCircle
[ERROR-RECOVERY] Starting DrawCircle
[REACT-AGENT] Ejecutando función: DrawCircle
[REACT-AGENT] Parámetros recibidos: centerX=JsonElement:12.0, centerY=JsonElement:-5.0, radius=JsonElement:6.0
[REACT-AGENT] Intentando extraer parámetros para DrawCircle
[REACT-AGENT] Extrayendo parámetros de círculo: centerX=JsonElement:12.0, centerY=JsonElement:-5.0, radius=JsonElement:6.0
[REACT-AGENT] JsonElement 'centerX' extraído: 12
[REACT-AGENT] JsonElement 'centerY' extraído: -5
[REACT-AGENT] JsonElement 'radius' extraído: 6
[REACT-AGENT] Parámetros extraídos: centerX=12, centerY=-5, radius=6
[REACT-AGENT] Llamando DrawCircle(12, -5, 6)
[ERROR-RECOVERY] DrawCircle succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawCircle: 🔸 Círculo dibujado en (12.0, -5.0) con radio 6.0 ✅
[REACT-AGENT] === COMANDO REACT COMPLETADO ===
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: dibuja una casa
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: dibuja una casa
[REACT-AGENT] Intentando structured output nativo...
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "Dibujar una casa simple usando líneas para el cuerpo rectangular y el tejado triangular.",
  "steps": [
    {
      "action": "DrawLine",
      "parameters": {
...
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ✅ Structured output exitoso con 6 pasos
[REACT-AGENT] Plan convertido: 6 pasos
[REACT-AGENT] Plan inicial creado con 6 pasos
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:0.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:0.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:0.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:0.0
[REACT-AGENT] JsonElement 'startX' extraído: 0
[REACT-AGENT] JsonElement 'startY' extraído: 0
[REACT-AGENT] JsonElement 'endX' extraído: 10
[REACT-AGENT] JsonElement 'endY' extraído: 0
[REACT-AGENT] Parámetros extraídos: startX=0, startY=0, endX=10, endY=0
[REACT-AGENT] Llamando DrawLine(0, 0, 10, 0)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.003
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (0, 0) → (10, 0)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (0.0, 0.0) hasta (10.0, 0.0) a las 12:30:05.003 ✅
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:10.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:10.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] JsonElement 'startX' extraído: 10
[REACT-AGENT] JsonElement 'startY' extraído: 0
[REACT-AGENT] JsonElement 'endX' extraído: 10
[REACT-AGENT] JsonElement 'endY' extraído: 10
[REACT-AGENT] Parámetros extraídos: startX=10, startY=0, endX=10, endY=10
[REACT-AGENT] Llamando DrawLine(10, 0, 10, 10)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.053
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (10, 0) → (10, 10)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (10.0, 0.0) hasta (10.0, 10.0) a las 12:30:05.053 ✅
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:10.0, startY=JsonElement:10.0, endX=JsonElement:0.0, endY=JsonElement:10.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:10.0, startY=JsonElement:10.0, endX=JsonElement:0.0, endY=JsonElement:10.0
[REACT-AGENT] JsonElement 'startX' extraído: 10
[REACT-AGENT] JsonElement 'startY' extraído: 10
[REACT-AGENT] JsonElement 'endX' extraído: 0
[REACT-AGENT] JsonElement 'endY' extraído: 10
[REACT-AGENT] Parámetros extraídos: startX=10, startY=10, endX=0, endY=10
[REACT-AGENT] Llamando DrawLine(10, 10, 0, 10)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.106
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (10, 10) → (0, 10)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (10.0, 10.0) hasta (0.0, 10.0) a las 12:30:05.106 ✅
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:0.0, startY=JsonElement:10.0, endX=JsonElement:0.0, endY=JsonElement:0.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:0.0, startY=JsonElement:10.0, endX=JsonElement:0.0, endY=JsonElement:0.0
[REACT-AGENT] JsonElement 'startX' extraído: 0
[REACT-AGENT] JsonElement 'startY' extraído: 10
[REACT-AGENT] JsonElement 'endX' extraído: 0
[REACT-AGENT] JsonElement 'endY' extraído: 0
[REACT-AGENT] Parámetros extraídos: startX=0, startY=10, endX=0, endY=0
[REACT-AGENT] Llamando DrawLine(0, 10, 0, 0)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.155
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (0, 10) → (0, 0)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (0.0, 10.0) hasta (0.0, 0.0) a las 12:30:05.155 ✅
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:0.0, startY=JsonElement:10.0, endX=JsonElement:5.0, endY=JsonElement:15.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:0.0, startY=JsonElement:10.0, endX=JsonElement:5.0, endY=JsonElement:15.0
[REACT-AGENT] JsonElement 'startX' extraído: 0
[REACT-AGENT] JsonElement 'startY' extraído: 10
[REACT-AGENT] JsonElement 'endX' extraído: 5
[REACT-AGENT] JsonElement 'endY' extraído: 15
[REACT-AGENT] Parámetros extraídos: startX=0, startY=10, endX=5, endY=15
[REACT-AGENT] Llamando DrawLine(0, 10, 5, 15)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.211
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (0, 10) → (5, 15)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (0.0, 10.0) hasta (5.0, 15.0) a las 12:30:05.211 ✅
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:5.0, startY=JsonElement:15.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:5.0, startY=JsonElement:15.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] JsonElement 'startX' extraído: 5
[REACT-AGENT] JsonElement 'startY' extraído: 15
[REACT-AGENT] JsonElement 'endX' extraído: 10
[REACT-AGENT] JsonElement 'endY' extraído: 10
[REACT-AGENT] Parámetros extraídos: startX=5, startY=15, endX=10, endY=10
[REACT-AGENT] Llamando DrawLine(5, 15, 10, 10)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:30:05.256
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (5, 15) → (10, 10)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (5.0, 15.0) hasta (10.0, 10.0) a las 12:30:05.256 ✅
[REACT-AGENT] === COMANDO REACT COMPLETADO ===
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: dibuja una puerta muy detallada
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: dibuja una puerta muy detallada
[REACT-AGENT] Intentando structured output nativo...
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "Dibujar una puerta detallada incluyendo el marco, paneles internos y una manija con pomo.",
  "steps": [
    {
      "action": "DrawLine",
      "parameters": {...
[REACT-AGENT] ⚠️ JSON no tiene formato correcto: {
  "status": "success",
  "analysis": "Dibujar una puerta detallada incluyendo el marco, paneles in
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ⚠️ Structured output falló, intentando parsing manual robusto
[REACT-AGENT] Intentando parsing manual robusto...
[REACT-AGENT] ❌ Ambos métodos JSON fallaron, usando fallback estructurado
[JSON-VALIDATOR] Creando respuesta de fallback para: dibuja una puerta muy detallada
[REACT-AGENT] 🔄 Usando fallback estructurado con 1 pasos
[REACT-AGENT] Plan convertido: 1 pasos
[REACT-AGENT] Plan inicial creado con 1 pasos
[REACT-AGENT] Ejecutando paso: TestAutoCADFunction
[ERROR-RECOVERY] Starting TestAutoCADFunction
[REACT-AGENT] Ejecutando función: TestAutoCADFunction
[REACT-AGENT] Parámetros recibidos: 
[REACT-AGENT] Ejecutando TestAutoCADFunction
[AUTOCAD-TOOLS-IMPROVED] === FUNCIÓN DE PRUEBA EJECUTADA ===
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 2025-08-05 12:30:40.271
[ERROR-RECOVERY] TestAutoCADFunction succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ TestAutoCADFunction: ✅ Función de prueba ejecutada correctamente
[REACT-AGENT] === COMANDO REACT COMPLETADO ===
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: que tools tienes disponible?
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: que tools tienes disponible?
[REACT-AGENT] Intentando structured output nativo...
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "El usuario ha preguntado qué herramientas están disponibles. A continuación, se listan las funciones que puedo utilizar para interactuar con AutoCAD: DrawLine (...
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ⚠️ Structured output falló, intentando parsing manual robusto
[REACT-AGENT] Intentando parsing manual robusto...
[REACT-AGENT] Respuesta manual recibida: {
  "status": "success",
  "analysis": "El usuario solicita una lista de las funciones de AutoCAD disponibles para su uso. Las funciones disponibles son: TestAutoCADFunction, DrawLine, DrawCircle, Get...
Exception thrown: 'System.Text.Json.JsonException' in System.Text.Json.dll
[REACT-AGENT] Error en parsing manual: Expected depth to be zero at the end of the JSON payload. There is an open JSON object or array that should be closed. Path: $.steps[0] | LineNumber: 6 | BytePositionInLine: 22.
[REACT-AGENT] ❌ Ambos métodos JSON fallaron, usando fallback estructurado
[JSON-VALIDATOR] Creando respuesta de fallback para: que tools tienes disponible?
[REACT-AGENT] 🔄 Usando fallback estructurado con 1 pasos
[REACT-AGENT] Plan convertido: 1 pasos
[REACT-AGENT] Plan inicial creado con 1 pasos
[REACT-AGENT] Ejecutando paso: TestAutoCADFunction
[ERROR-RECOVERY] Starting TestAutoCADFunction
[REACT-AGENT] Ejecutando función: TestAutoCADFunction
[REACT-AGENT] Parámetros recibidos: 
[REACT-AGENT] Ejecutando TestAutoCADFunction
[AUTOCAD-TOOLS-IMPROVED] === FUNCIÓN DE PRUEBA EJECUTADA ===
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 2025-08-05 12:31:26.711
[ERROR-RECOVERY] TestAutoCADFunction succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ TestAutoCADFunction: ✅ Función de prueba ejecutada correctamente
[REACT-AGENT] === COMANDO REACT COMPLETADO ===
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: prueba cada una de tus funciones
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: prueba cada una de tus funciones
[REACT-AGENT] Intentando structured output nativo...
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "Ejecutar una prueba de cada función disponible para verificar su operación.",
  "steps": [
    {
      "action": "TestAutoCADFunction",
      "parameters": {},
...
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ✅ Structured output exitoso con 5 pasos
[REACT-AGENT] Plan convertido: 5 pasos
[REACT-AGENT] Plan inicial creado con 5 pasos
[REACT-AGENT] Ejecutando paso: TestAutoCADFunction
[ERROR-RECOVERY] Starting TestAutoCADFunction
[REACT-AGENT] Ejecutando función: TestAutoCADFunction
[REACT-AGENT] Parámetros recibidos: 
[REACT-AGENT] Ejecutando TestAutoCADFunction
[AUTOCAD-TOOLS-IMPROVED] === FUNCIÓN DE PRUEBA EJECUTADA ===
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 2025-08-05 12:31:45.808
[ERROR-RECOVERY] TestAutoCADFunction succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ TestAutoCADFunction: ✅ Función de prueba ejecutada correctamente
[REACT-AGENT] Ejecutando paso: DrawLine
[ERROR-RECOVERY] Starting DrawLine
[REACT-AGENT] Ejecutando función: DrawLine
[REACT-AGENT] Parámetros recibidos: startX=JsonElement:0.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] Intentando extraer parámetros para DrawLine
[REACT-AGENT] Extrayendo parámetros de línea: startX=JsonElement:0.0, startY=JsonElement:0.0, endX=JsonElement:10.0, endY=JsonElement:10.0
[REACT-AGENT] JsonElement 'startX' extraído: 0
[REACT-AGENT] JsonElement 'startY' extraído: 0
[REACT-AGENT] JsonElement 'endX' extraído: 10
[REACT-AGENT] JsonElement 'endY' extraído: 10
[REACT-AGENT] Parámetros extraídos: startX=0, startY=0, endX=10, endY=10
[REACT-AGENT] Llamando DrawLine(0, 0, 10, 10)
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE LLAMADA =====
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 12:31:45.884
[AUTOCAD-TOOLS-IMPROVED] Parámetros: (0, 0) → (10, 10)
[AUTOCAD-TOOLS-IMPROVED] Obteniendo documento activo...
[AUTOCAD-TOOLS-IMPROVED] Documento encontrado: Drawing1.dwg
[AUTOCAD-TOOLS-IMPROVED] Documento bloqueado, iniciando transacción...
[AUTOCAD-TOOLS-IMPROVED] Creando línea...
[AUTOCAD-TOOLS-IMPROVED] Línea creada, confirmando transacción...
[AUTOCAD-TOOLS-IMPROVED] Transacción confirmada exitosamente!
[AUTOCAD-TOOLS-IMPROVED] Regenerando viewport...
[AUTOCAD-TOOLS-IMPROVED] Viewport regenerado!
[AUTOCAD-TOOLS-IMPROVED] ===== DRAWLINE EXITOSA =====
[ERROR-RECOVERY] DrawLine succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawLine: 🔹 LÍNEA DIBUJADA EXITOSAMENTE desde (0.0, 0.0) hasta (10.0, 10.0) a las 12:31:45.884 ✅
[REACT-AGENT] Ejecutando paso: DrawCircle
[ERROR-RECOVERY] Starting DrawCircle
[REACT-AGENT] Ejecutando función: DrawCircle
[REACT-AGENT] Parámetros recibidos: centerX=JsonElement:5.0, centerY=JsonElement:5.0, radius=JsonElement:3.0
[REACT-AGENT] Intentando extraer parámetros para DrawCircle
[REACT-AGENT] Extrayendo parámetros de círculo: centerX=JsonElement:5.0, centerY=JsonElement:5.0, radius=JsonElement:3.0
[REACT-AGENT] JsonElement 'centerX' extraído: 5
[REACT-AGENT] JsonElement 'centerY' extraído: 5
[REACT-AGENT] JsonElement 'radius' extraído: 3
[REACT-AGENT] Parámetros extraídos: centerX=5, centerY=5, radius=3
[REACT-AGENT] Llamando DrawCircle(5, 5, 3)
[ERROR-RECOVERY] DrawCircle succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ DrawCircle: 🔸 Círculo dibujado en (5.0, 5.0) con radio 3.0 ✅
[REACT-AGENT] Ejecutando paso: GetDrawingInfo
[ERROR-RECOVERY] Starting GetDrawingInfo
[REACT-AGENT] Ejecutando función: GetDrawingInfo
[REACT-AGENT] Parámetros recibidos: 
[REACT-AGENT] Ejecutando GetDrawingInfo
[ERROR-RECOVERY] GetDrawingInfo succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ GetDrawingInfo: 📋 Dibujo 'Drawing1.dwg' contiene 2 entidad(es)
[REACT-AGENT] Ejecutando paso: CalculateSum
[ERROR-RECOVERY] Starting CalculateSum
[REACT-AGENT] Ejecutando función: CalculateSum
[REACT-AGENT] Parámetros recibidos: a=JsonElement:15.0, b=JsonElement:25.0
[REACT-AGENT] Intentando extraer parámetros para CalculateSum
[REACT-AGENT] Extrayendo parámetros de suma: a=JsonElement:15.0, b=JsonElement:25.0
[REACT-AGENT] JsonElement 'a' extraído: 15
[REACT-AGENT] JsonElement 'b' extraído: 25
[REACT-AGENT] Parámetros extraídos: a=15, b=25
[REACT-AGENT] Llamando CalculateSum(15, 25)
[AUTOCAD-TOOLS-IMPROVED] CalculateSum(15, 25) = 40 a las 12:31:46.042
[ERROR-RECOVERY] CalculateSum succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ CalculateSum: 🔢 Cálculo: 15 + 25 = 40
[REACT-AGENT] === COMANDO REACT COMPLETADO ===
[REACT-AGENT] === PROCESANDO COMANDO REACT ===
[REACT-AGENT] Comando: prueba tus otras funciones
[REACT-AGENT] === ANÁLISIS CON JSON ESTRUCTURADO ===
[REACT-AGENT] Comando: prueba tus otras funciones
[REACT-AGENT] Intentando structured output nativo...
[REACT-AGENT] Respuesta structured output recibida: {
  "status": "success",
  "analysis": "El usuario solicita probar las funciones disponibles del asistente.",
  "steps": [
    {
      "action": "TestAutoCADFunction",
      "parameters": {},
      "r...
[REACT-AGENT] ✅ Structured output deserializado exitosamente
[REACT-AGENT] ✅ Structured output exitoso con 1 pasos
[REACT-AGENT] Plan convertido: 1 pasos
[REACT-AGENT] Plan inicial creado con 1 pasos
[REACT-AGENT] Ejecutando paso: TestAutoCADFunction
[ERROR-RECOVERY] Starting TestAutoCADFunction
[REACT-AGENT] Ejecutando función: TestAutoCADFunction
[REACT-AGENT] Parámetros recibidos: 
[REACT-AGENT] Ejecutando TestAutoCADFunction
[AUTOCAD-TOOLS-IMPROVED] === FUNCIÓN DE PRUEBA EJECUTADA ===
[AUTOCAD-TOOLS-IMPROVED] Timestamp: 2025-08-05 12:32:14.624
[ERROR-RECOVERY] TestAutoCADFunction succeeded on attempt 1
[AGENT-STATE] Action recorded: ✅ TestAutoCADFunction: ✅ Función de prueba ejecutada correctamente
[REACT-AGENT] === COMANDO REACT COMPLETADO ===