## Plan de Desarrollo: Plugin de Listado de Bloques en AutoCAD

**Objetivo:** Crear un plugin para AutoCAD 2026 que muestre una ventana acoplable (`PaletteSet`) con una tabla en tiempo real de los bloques definidos por el usuario y su cantidad de instancias en el dibujo activo. Se utilizará WPF para la interfaz de usuario.

**Documentos de Referencia:**
*   [`GuiaDesarrolloAutoCAD2026_VSCode.md`](GuiaDesarrolloAutoCAD2026_VSCode.md)
*   [`lesson.md`](lesson.md) (para lecciones aprendidas y consideraciones durante la implementación)

---

### Fase 1: Configuración del Proyecto y Entorno (Revisión y Ajustes)

1.  **Nombre del Proyecto:** `BlockListerPlugin` (o similar).
2.  **Estructura de Carpetas (sugerida dentro de `BlockListerPlugin`):**
    *   `BlockListerPlugin/`
        *   `BlockListerPlugin.csproj`
        *   `Commands.cs` (para los comandos de AutoCAD)
        *   `Core/`
            *   `BlockInfo.cs` (modelo para los datos del bloque: Nombre, Cantidad)
            *   `BlockManager.cs` (lógica para obtener y filtrar bloques)
        *   `UI/`
            *   `BlockListerPalette.cs` (clase que gestiona el `PaletteSet`)
            *   `BlockListerView.xaml` (UserControl WPF para la tabla)
            *   `BlockListerView.xaml.cs` (code-behind del UserControl)
            *   `BlockListerViewModel.cs` (ViewModel para la vista)
        *   `App.cs` (opcional, para `IExtensionApplication`)
3.  **Configuración del Archivo `.csproj`:**
    *   `<TargetFramework>net8.0-windows</TargetFramework>` (Lección 1 de `lesson.md`)
    *   `<UseWPF>true</UseWPF>` (Lección 1 de `lesson.md`)
    *   `<PlatformTarget>x64</PlatformTarget>` (Lección 1 de `lesson.md`)
    *   Referencias a DLLs de AutoCAD (Lección 1 de `lesson.md`):
        *   `AcMgd.dll`
        *   `AcDbMgd.dll`
        *   `AcCoreMgd.dll`
        *   `AcWindows.dll` (necesaria para `PaletteSet` y elementos de UI de AutoCAD)
        *   Todas con `<Private>false</Private>`.
        *   Utilizar `<AutoCADBasePath>` para la ruta.
4.  **Configuración de VS Code:**
    *   Verificar/crear `.vscode/tasks.json` para la compilación (Lección 4 de `lesson.md`).
    *   Verificar/crear `.vscode/launch.json` para adjuntar al proceso `acad.exe` (Lección 4 de `lesson.md`).

---

### Fase 2: Diseño y Creación de la Interfaz de Usuario (WPF)

1.  **Modelo de Datos (`Core/BlockInfo.cs`):**
    ```csharp
    public class BlockInfo
    {
        public string Name { get; set; }
        public int Count { get; set; }
    }
    ```
2.  **Vista (`UI/BlockListerView.xaml`):**
    *   Será un `UserControl`.
    *   Contendrá un `DataGrid` para mostrar la lista de `BlockInfo`.
        *   Columnas: "Nombre del Bloque" (bind a `Name`), "Cantidad" (bind a `Count`).
    *   (Opcional) Botón para "Actualizar Lista" manualmente.
3.  **ViewModel (`UI/BlockListerViewModel.cs`):**
    *   Implementará `INotifyPropertyChanged`.
    *   `ObservableCollection<BlockInfo> Blocks { get; set; }` para la `DataGrid`.
    *   Método `LoadBlocksAsync()` para obtener y actualizar la colección `Blocks`.
    *   (Opcional) `ICommand RefreshCommand` para el botón de actualizar.
4.  **Code-behind (`UI/BlockListerView.xaml.cs`):**
    *   Instanciar y asignar el `BlockListerViewModel` al `DataContext`.

---

### Fase 3: Implementación de la Lógica del `PaletteSet`

1.  **Clase de Paleta (`UI/BlockListerPalette.cs`):**
    *   Heredará de `Autodesk.AutoCAD.Windows.PaletteSet`.
    *   Tendrá una instancia estática para asegurar una única paleta.
    *   Constructor:
        *   Configurar título, tamaño mínimo, etc.
        *   Crear una instancia de `BlockListerView` (el UserControl WPF).
        *   Añadir el UserControl a la paleta usando `AddVisual()` o similar para contenido WPF.
    *   Método estático `Show()`:
        *   Si la paleta no existe, la crea.
        *   Establece `paletteSet.Visible = true`.
        *   Configura el estado de acoplamiento inicial (ej. `Dock = Autodesk.AutoCAD.Windows.DockSides.Right`).
2.  **Comando de AutoCAD (`Commands.cs`):**
    *   Crear un comando (ej. `SHOWBLOCKLISTER`) que llame a `BlockListerPalette.Show()`.
    *   Registrar la clase de comandos con `[assembly: CommandClass(typeof(BlockListerPlugin.Commands))]` (Lección 2 de `lesson.md`).

---

### Fase 4: Lógica de Obtención y Filtrado de Bloques

1.  **Gestor de Bloques (`Core/BlockManager.cs`):**
    *   Método `GetBlockCounts(Database db)`:
        *   Abrir la `BlockTable` para lectura dentro de una transacción (Lección 3 de `lesson.md`).
        *   Iterar sobre cada `BlockTableRecord` en la `BlockTable`.
        *   **Filtrado:**
            *   Excluir si `blockTableRecord.Name` comienza con `*` (anónimos).
            *   Excluir si `blockTableRecord.IsFromExternalReference` es `true`.
            *   Excluir si `blockTableRecord.IsLayout` es `true`.
            *   Excluir si `blockTableRecord.IsAnonymous` es `true`.
        *   Para cada bloque válido, obtener su `ObjectId`.
        *   Contar las instancias:
            *   Iterar sobre todas las `BlockReference` en el espacio modelo y espacio papel (o solo modelo si se prefiere).
            *   Comparar `BlockReference.BlockTableRecord` (o `BlockReference.DynamicBlockTableRecord` para bloques dinámicos) con el `ObjectId` del bloque actual.
            *   Alternativamente, y más eficientemente para contar, se puede usar `blockTableRecord.GetBlockReferenceIds(true, true)` y luego filtrar estas referencias si es necesario (ej. por espacio).
        *   Crear y devolver una lista de `BlockInfo`.
    *   Este método será llamado por el `BlockListerViewModel`.

---

### Fase 5: Actualización en Tiempo Real (Manejo de Eventos de AutoCAD)

1.  **Suscripción a Eventos (en `BlockListerPalette` o `App.cs`):**
    *   Cuando la paleta se hace visible o el plugin se carga.
    *   Eventos a considerar:
        *   `Database.ObjectAppended`: Para nuevos bloques o inserciones.
        *   `Database.ObjectErased`: Para bloques eliminados o inserciones.
        *   `Database.ObjectModified`: Para cambios en bloques o inserciones.
        *   `DocumentCollection.DocumentActivated`: Para cambiar de dibujo.
        *   `Document.CommandEnded`, `Document.CommandWillStart`: Para actualizar después de comandos que puedan modificar bloques.
2.  **Manejadores de Eventos:**
    *   En el manejador, verificar si el objeto afectado es relevante (ej. `BlockTableRecord`, `BlockReference`).
    *   Llamar a un método en el `BlockListerViewModel` para recargar los bloques.
    *   **Threading:** Las actualizaciones a la `ObservableCollection` desde un hilo de evento de AutoCAD deben realizarse en el hilo de la UI usando `Dispatcher.Invoke()` (para WPF).
    *   `Application.DocumentManager.MdiActiveDocument.Database.ExecuteInMainThread()` si es necesario para operaciones de API desde hilos secundarios (aunque los eventos de AutoCAD suelen estar ya en el hilo principal).
3.  **Desuscripción de Eventos:**
    *   Cuando la paleta se cierra/oculta o el plugin se descarga, para evitar fugas de memoria.

---

### Fase 6: Registro de Comandos y Carga del Plugin

1.  **Clase de Comandos (`Commands.cs`):**
    *   Asegurar el atributo `[CommandMethod("SHOWBLOCKLISTER")]` (Lección 2 de `lesson.md`).
2.  **Clase de Aplicación (`App.cs` - Opcional):**
    *   Implementar `IExtensionApplication`.
    *   `Initialize()`: Podría usarse para configuraciones iniciales o para mostrar la paleta al inicio (si se desea).
    *   `Terminate()`: Limpieza de recursos, desuscripción de eventos.
    *   Registrar con `[assembly: ExtensionApplication(typeof(BlockListerPlugin.App))]`.

---

### Fase 7: Pruebas y Depuración

1.  **Compilación:** Usar la tarea `build` en VS Code (`Ctrl+Shift+B`).
2.  **Carga en AutoCAD:**
    *   Comando `NETLOAD` (Lección 5 de `lesson.md`).
    *   Atender `SECURELOAD` y `TRUSTEDPATHS` (Lección 5 de `lesson.md`).
    *   Manejar el error "Assembly with same name is already loaded" reiniciando AutoCAD durante el desarrollo si es necesario (Lección 5 de `lesson.md`).
3.  **Depuración:**
    *   Establecer puntos de interrupción.
    *   Usar la configuración "Attach to AutoCAD 2026" en VS Code (F5) (Lección 4 de `lesson.md`).
4.  **Casos de Prueba:**
    *   Dibujo vacío.
    *   Dibujo con varios bloques y múltiples instancias.
    *   Creación de nuevos bloques mientras la paleta está visible.
    *   Inserción y eliminación de instancias de bloques.
    *   Modificación de bloques (ej. `BEDIT`).
    *   Cambio entre dibujos.
    *   Cierre y reapertura de la paleta.
    *   Presencia de bloques anónimos y XRefs (para verificar que se filtran).
5.  **Manejo de Errores:**
    *   Usar `try-catch` en interacciones con la API de AutoCAD.
    *   Mostrar mensajes de error informativos si es necesario (ej. en la línea de comandos de AutoCAD o en una sección de estado de la paleta).
6.  **Nulabilidad y Advertencias:**
    *   Prestar atención a las advertencias de compilación, especialmente las relacionadas con la nulabilidad (Lección 6 de `lesson.md`).

---

### Fase 8: Empaquetado y Distribución (Opcional/Futuro)

*   Investigar la creación de un paquete `.bundle` con un archivo `PackageContents.xml` para una carga automática y una distribución más profesional, como se menciona en la [`GuiaDesarrolloAutoCAD2026_VSCode.md:738`](GuiaDesarrolloAutoCAD2026_VSCode.md:738).

---

### Fase 9: Documentación y Lecciones Aprendidas

*   Comentar el código adecuadamente.
*   Actualizar el archivo [`lesson.md`](lesson.md) con cualquier nuevo aprendizaje o desafío específico encontrado durante el desarrollo de este plugin más complejo (especialmente en relación con `PaletteSet`, WPF en AutoCAD y manejo de eventos para UI en tiempo real).

---