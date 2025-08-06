# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

SimpleCADPlugin is a clean, minimal AutoCAD 2026 plugin that integrates AI capabilities using **Microsoft Semantic Kernel** and **Google Gemini API**. This project takes the working function calling pattern from ChatCadPlugin and rebuilds it from scratch with a simple, straightforward architecture without complex strategies or multi-agent systems.

## Build Commands

Since this is a .NET 8.0 AutoCAD plugin project with Semantic Kernel integration:

```bash
# Build the plugin
dotnet build SimpleCADPlugin.csproj

# Clean build outputs
dotnet clean SimpleCADPlugin.csproj

# Restore NuGet packages
dotnet restore SimpleCADPlugin.csproj

# Full rebuild sequence
dotnet clean && dotnet restore && dotnet build
```

## Architecture

### Simple and Clean Design

**Commands.cs** - Entry point for AutoCAD commands
- `ShowSimpleCAD` command creates and displays the WPF palette
- Handles document locking and UI thread synchronization
- Creates clean, dockable interface

**Core/AutoCADTools.cs** - Direct AutoCAD function implementations
- Static methods with KernelFunction attributes for Semantic Kernel
- Direct AutoCAD API calls with proper document locking
- Functions: DrawLine, DrawCircle, DrawRectangle, DrawPolyline, AddText, DrawArc, ClearDrawing, GetDrawingInfo

**Core/AIService.cs** - Simple Semantic Kernel + Gemini integration
- Direct kernel configuration with Google Gemini connector
- Auto-registration of AutoCAD tools
- Streaming and non-streaming chat capabilities
- Clean chat history management

**UI/SimpleCADView.xaml/.cs** - Minimal WPF interface
- Clean chat-like interface
- Real-time streaming responses
- Simple input/output with status indicators
- Clear history functionality

### Key Differences from ChatCadPlugin

- ❌ **Removed**: Complex agent orchestration, session management, multi-agent coordination
- ❌ **Removed**: IterativeStrategy, AgentOrchestrator, SessionManagement modules  
- ❌ **Removed**: Hybrid tool coordinators and legacy function systems
- ✅ **Simplified**: Single AutoCADTools class with direct function calls
- ✅ **Direct**: Semantic Kernel handles all AI orchestration automatically
- ✅ **Clean**: Minimal dependencies and straightforward code paths

## Dependencies

#### Core Dependencies
- **Microsoft.SemanticKernel** (1.25.0) - Core SK framework for AI orchestration
- **Microsoft.SemanticKernel.Connectors.Google** (1.25.0-alpha) - Gemini API integration

#### AutoCAD References
- AcMgd.dll - Main AutoCAD managed API
- AcDbMgd.dll - Database operations
- accoremgd.dll - Core functionality

## Setup and Configuration

### API Key Configuration

Set your Gemini API key as an environment variable:
```bash
set GEMINI_API_KEY=your_api_key_here
```

### Loading in AutoCAD

1. Build the project: `dotnet build`
2. Open AutoCAD 2026
3. Command: `NETLOAD`
4. Select: `bin\Debug\net8.0-windows\SimpleCADPlugin.dll`
5. Command: `ShowSimpleCAD`

## Available Functions

All functions are automatically available to the AI through Semantic Kernel:

### Basic Drawing
- **DrawLine** - Line between two points
- **DrawCircle** - Circle with center and radius  
- **DrawRectangle** - Rectangle from two corner points
- **DrawArc** - Arc with center, radius, and angles

### Advanced Drawing
- **DrawPolyline** - Multi-segment connected lines
- **AddText** - Text at specified position

### Utilities
- **ClearDrawing** - Remove all entities
- **GetDrawingInfo** - Information about current drawing

## Example Usage

- *"Draw a circle at 0,0 with radius 10"*
- *"Create a rectangle from 0,0 to 20,15"*
- *"Add text 'Hello World' at position 10,10"*
- *"Draw a line from 0,0 to 50,30"*

## File Structure

```
SimpleCADPlugin/
├── Commands.cs                 # AutoCAD command entry point
├── Core/
│   ├── AutoCADTools.cs        # Direct AutoCAD function implementations
│   └── AIService.cs           # Semantic Kernel + Gemini integration
├── UI/
│   ├── SimpleCADView.xaml     # WPF interface layout
│   └── SimpleCADView.xaml.cs  # Interface logic
├── Properties/
│   └── AssemblyInfo.cs        # Assembly metadata
└── SimpleCADPlugin.csproj     # Project configuration
```

## Adding New Functions

To add new AutoCAD functions:

1. Add static method to `AutoCADTools.cs` with `[KernelFunction]` attribute
2. Include `[Description]` for the function and parameters
3. Implement using AutoCAD .NET API with proper document locking
4. Build - Semantic Kernel auto-discovers the function

Example:
```csharp
[KernelFunction, Description("Your new function description")]
public static async Task<string> YourNewFunction(
    [Description("Parameter description")] double parameter)
{
    // Your AutoCAD implementation here
    await Task.Run(() => {
        var doc = Application.DocumentManager.MdiActiveDocument;
        using (doc.LockDocument())
        {
            // AutoCAD operations
        }
    });
    return "✅ Operation completed";
}
```

## Development Notes

- All AutoCAD operations must use proper document locking
- Functions return string messages for user feedback
- Async/await pattern for non-blocking operations
- Semantic Kernel automatically handles function calling
- Simple error handling with try-catch patterns
- Clean separation of concerns: UI, AI Service, AutoCAD Tools

This architecture provides a clean foundation that can be easily extended while maintaining simplicity and direct function calling patterns.