# Contexto del Proyecto: BlockListerPlugin para AutoCAD

Este documento proporciona un resumen del contexto técnico y los puntos clave del proyecto `BlockListerPlugin`, diseñado para facilitar futuras modificaciones y mantenimiento.

## 1. Propósito del Plugin

El `BlockListerPlugin` es una extensión para AutoCAD 2026 que muestra una ventana acoplable (paleta) con una lista en tiempo real de los bloques definidos por el usuario presentes en el dibujo activo. La lista muestra el nombre de cada bloque y la cantidad de sus instancias.

## 2. Tecnologías Clave

*   **.NET 8.0** (con `net8.0-windows` para la UI)
*   **C#**
*   **WPF (Windows Presentation Foundation):** Para la interfaz de usuario de la paleta.
*   **API .NET de AutoCAD:** Para interactuar con AutoCAD, sus dibujos, bases de datos y eventos.
*   **Visual Studio Code:** Como entorno de desarrollo principal.

## 3. Estructura del Proyecto y Archivos Importantes

El proyecto se encuentra en la carpeta `BlockListerPlugin/` y sigue una estructura organizada:

*   **`BlockListerPlugin.csproj`**: Archivo de proyecto de .NET. Contiene la configuración del framework, referencias a DLLs de AutoCAD (`AcMgd.dll`, `AcDbMgd.dll`, `AcCoreMgd.dll`, `AcWindows.dll`), y otras configuraciones de compilación.
    *   **Importante:** La propiedad `<AutoCADBasePath>` define la ruta a la instalación de AutoCAD.
*   **`Commands.cs`**: Define los comandos de AutoCAD que el usuario puede invocar (ej. `ShowBlockLister` para mostrar la paleta).
    *   Usa `[assembly: CommandClass(typeof(...))]` y `[CommandMethod("...")]`.
*   **`App.cs` (Opcional)**: Implementa `IExtensionApplication` para código que se ejecuta al cargar (`Initialize`) y descargar (`Terminate`) el plugin.
    *   Usa `[assembly: ExtensionApplication(typeof(...))]`.
*   **`Core/`**: Contiene la lógica de negocio principal.
    *   **`BlockInfo.cs`**: Modelo de datos simple para representar un bloque en la lista (Nombre, Cantidad).
    *   **`BlockManager.cs`**: Clase responsable de obtener la lista de bloques del dibujo activo, filtrar los no deseados (anónimos, XRefs, layouts) y contar sus instancias.
        *   Método clave: `GetBlockCounts(Database db)`.
*   **`UI/`**: Contiene los componentes de la interfaz de usuario (WPF) y su lógica.
    *   **`BlockListerPalette.cs`**: Gestiona la `Autodesk.AutoCAD.Windows.PaletteSet`.
        *   Crea la paleta, añade el control de usuario WPF.
        *   Maneja el evento `StateChanged` de la paleta para suscribir/desuscribir eventos de AutoCAD y mantener la lista actualizada.
        *   Contiene el método estático `Show()` invocado por el comando.
        *   **Importante:** Contiene un `System.Guid` que debe ser único para esta paleta.
    *   **`BlockListerView.xaml`**: Control de Usuario WPF (`UserControl`) que define la apariencia de la paleta (principalmente un `DataGrid`).
    *   **`BlockListerView.xaml.cs`**: Code-behind para `BlockListerView.xaml`. Instancia el ViewModel.
    *   **`BlockListerViewModel.cs`**: ViewModel (patrón MVVM) para `BlockListerView`.
        *   Contiene la `ObservableCollection<BlockInfo>` que se enlaza al `DataGrid`.
        *   Expone el método `LoadBlocks()` que utiliza `BlockManager` para obtener los datos y actualizar la colección.
        *   Implementa `INotifyPropertyChanged`.
*   **`.vscode/`**: Carpeta de configuración para Visual Studio Code.
    *   **`tasks.json`**: Define la tarea de compilación (`dotnet build`).
    *   **`launch.json`**: Define la configuración para depurar adjuntándose al proceso `acad.exe`.

## 4. Puntos Clave de la Lógica de Funcionamiento

*   **Obtención de Bloques:**
    *   El método `BlockManager.GetBlockCounts(Database db)` itera sobre la `BlockTable` del `Database` activo.
    *   Filtra los `BlockTableRecord` para excluir anónimos, XRefs y layouts.
    *   Usa `BlockTableRecord.GetBlockReferenceIds(true, false)` para contar las instancias.
*   **Interfaz de Usuario y Actualización:**
    *   `BlockListerViewModel` mantiene una `ObservableCollection<BlockInfo> Blocks`.
    *   Cuando `LoadBlocks()` es llamado en el ViewModel, limpia y repuebla esta colección.
    *   `BlockListerView.xaml` tiene un `DataGrid` enlazado a la colección `Blocks`.
    *   Las actualizaciones a la `ObservableCollection` desde hilos de eventos de AutoCAD se realizan mediante `Dispatcher.Invoke()` en `BlockListerPalette.RefreshBlockList()` para evitar problemas de threading con la UI.
*   **Gestión de la Paleta y Eventos:**
    *   `BlockListerPalette.Show()` crea (si es necesario) y muestra la `PaletteSet`.
    *   El evento `PaletteSet.StateChanged` se usa para detectar cuándo la paleta se hace visible u oculta/cierra.
        *   **Visible:** Se suscriben los eventos de la base de datos del documento activo (`ObjectAppended`, `ObjectErased`, `ObjectModified`) y el evento `DocumentManager.DocumentActivated`. Se refresca la lista.
        *   **Hidden/Closed:** Se desuscriben los eventos para evitar fugas de memoria y errores.
    *   `OnDocumentActivated`: Cuando el usuario cambia de dibujo, se desuscriben los eventos del documento anterior y se suscriben los del nuevo documento activo, refrescando la lista.
    *   `OnDatabaseObjectChanged` / `OnDatabaseObjectErased`: Cuando estos eventos se disparan, se llama a `RefreshBlockList()` para actualizar la UI.
    *   **Solución CS0234:** Se utilizan los valores enteros de la enumeración `PaletteSetState` en las comparaciones dentro de `PaletteSet_StateChanged` para eludir un error persistente del compilador.
*   **Inicialización de Eventos:** Se realiza una llamada explícita a `SubscribeToDocumentEvents()` y `RefreshBlockList()` en el método `Show()` de la paleta para asegurar la correcta inicialización la primera vez que se muestra.

## 5. Compilación y Carga

*   **Compilación:** Desde la terminal en la raíz del proyecto (`BlockListerPlugin/`), ejecutar:
    ```bash
    dotnet build BlockListerPlugin.csproj
    ```
    O usar la tarea "build" configurada en VS Code (Ctrl+Shift+B).
*   **Carga en AutoCAD:**
    1.  Abrir AutoCAD 2026.
    2.  Ejecutar el comando `NETLOAD`.
    3.  Navegar a `BlockListerPlugin/bin/Debug/net8.0-windows/` y seleccionar `BlockListerPlugin.dll`.
    4.  Asegurarse de que la carpeta de la DLL esté en `TRUSTEDPATHS` o `SECURELOAD` esté configurado apropiadamente.
*   **Ejecución del Plugin:** Escribir el comando `ShowBlockLister` en la línea de comandos de AutoCAD.

## 6. Notas Importantes

*   **GUID de PaletteSet:** El `System.Guid` utilizado en el constructor de `PaletteSet` en `BlockListerPalette.cs` (`new System.Guid("12345678-1234-1234-1234-1234567890ab")`) es un ejemplo. **Debe ser reemplazado por un GUID real y único** si el plugin se va a usar extensivamente o distribuir.
*   **Cerrar AutoCAD:** Es crucial cerrar AutoCAD completamente antes de compilar para evitar errores de bloqueo de archivos DLL.

## 7. Referencias a Otros Documentos

*   **[`PlanPluginBloques.md`](PlanPluginBloques.md):** Contiene el plan de desarrollo original y la estructura detallada de fases.
*   **[`lesson.md`](lesson.md):** Documento con lecciones aprendidas más generales sobre el desarrollo de plugins para AutoCAD con .NET y VS Code, incluyendo la resolución de problemas de compilación y detalles de la API.

Este contexto debería servir como un buen punto de partida para entender y modificar el `BlockListerPlugin`.