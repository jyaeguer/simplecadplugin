# SimpleCADPlugin

Un plugin simple y limpio para AutoCAD 2026 que integra inteligencia artificial usando **llamadas HTTP directas** a la **Google Gemini API**.

## 🎯 Características

- **Interfaz Simple**: Chat limpio y fácil de usar
- **Integración AI**: Llamadas HTTP directas a Gemini API (sin dependencias externas)
- **Herramientas Básicas**: Líneas, círculos, rectángulos, texto, arcos
- **Sin Complejidad**: Arquitectura directa sin estrategias prediseñadas
- **Function Calling**: Reconocimiento automático de comandos de dibujo

## 🚀 Instalación

1. **Prerrequisitos**:
   - AutoCAD 2026
   - .NET 8.0
   - API Key de Google Gemini

2. **Configuración**:
   - ✅ API Key ya configurada en el código
   - ✅ Modelo Gemini 2.5 Flash configurado por defecto

3. **Compilación**:
   ```bash
   dotnet build SimpleCADPlugin.csproj
   ```

4. **Cargar en AutoCAD**:
   - Abrir AutoCAD 2026
   - Comando: `NETLOAD`
   - Seleccionar: `bin\Debug\net8.0-windows\SimpleCADPlugin.dll`
   - Comando: `ShowSimpleCAD`

## 🛠️ Herramientas Disponibles

### Dibujo Básico
- **DrawLine**: Dibuja líneas rectas
- **DrawCircle**: Dibuja círculos
- **DrawRectangle**: Dibuja rectángulos
- **DrawPolyline**: Dibuja polilíneas con múltiples puntos
- **DrawArc**: Dibuja arcos

### Texto y Utilidades
- **AddText**: Añade texto al dibujo
- **ClearDrawing**: Limpia todo el dibujo
- **GetDrawingInfo**: Información sobre entidades existentes

## 💬 Ejemplos de Uso

- *"Dibuja un círculo en el centro con radio 10"*
- *"Crea un rectángulo de 20x15 en la posición 0,0"*
- *"Añade el texto 'Plano Principal' en 10,10"*
- *"Dibuja una línea desde 0,0 hasta 50,30"*

## 🏗️ Arquitectura

```
SimpleCADPlugin/
├── Commands.cs              # Comando ShowSimpleCAD
├── Core/
│   ├── AutoCADTools.cs     # Herramientas básicas de dibujo
│   └── AIService.cs        # Integración Semantic Kernel + Gemini
├── UI/
│   ├── SimpleCADView.xaml  # Interfaz de usuario
│   └── SimpleCADView.xaml.cs # Lógica de la interfaz
└── Properties/
    └── AssemblyInfo.cs     # Metadatos del assembly
```

## 🔧 Extensión

Para añadir nuevas herramientas:

1. Añadir método estático en `AutoCADTools.cs` con atributo `[KernelFunction]`
2. Implementar la lógica usando AutoCAD .NET API
3. Compilar - Semantic Kernel lo detecta automáticamente

Ejemplo:
```csharp
[KernelFunction, Description("Tu nueva herramienta")]
public static async Task<string> TuNuevaHerramienta(
    [Description("Parámetro")] double parametro)
{
    // Tu implementación aquí
}
```

## 📋 Diferencias con ChatCadPlugin Original

- ❌ **Removido**: Estrategias complejas, multi-agentes, sesiones
- ❌ **Removido**: AgentOrchestrator, SessionManagement
- ✅ **Simplificado**: Una sola clase de herramientas
- ✅ **Directo**: Semantic Kernel maneja la orquestación
- ✅ **Limpio**: Arquitectura minimalista pero funcional

## ✅ Configuración Completada

- **API Key**: Ya configurada directamente en el código
- **Modelo**: Gemini 2.5 Flash (última versión)  
- **Listo para usar**: Solo compilar y cargar en AutoCAD

## 📝 Licencia

Este proyecto es una implementación simplificada basada en el patrón funcional de ChatCadPlugin.