# Lecciones Aprendidas: Desarrollo de Plugins para AutoCAD con .NET y VS Code

Este documento resume las lecciones clave aprendidas durante la configuración de un entorno de desarrollo y la creación de un plugin básico para AutoCAD 2026 utilizando .NET 8 y Visual Studio Code.

## 1. Configuración del Proyecto (`.csproj`)

*   **Framework de Destino:** Para plugins de AutoCAD 2026, se requiere `.NET 8.0`.
    *   Si el plugin no tiene interfaz de usuario (UI): `<TargetFramework>net8.0</TargetFramework>`
    *   Si el plugin incluye UI (Windows Forms o WPF): `<TargetFramework>net8.0-windows</TargetFramework>`.
*   **Plataforma de Destino:** AutoCAD es una aplicación de 64 bits, por lo que el plugin debe compilarse para `x64`.
    *   Añadir: `<PlatformTarget>x64</PlatformTarget>`.
*   **Referencias a DLLs de AutoCAD:**
    *   Las DLLs principales son `AcMgd.dll`, `AcDbMgd.dll`, y `AcCoreMgd.dll`.
    *   Deben referenciarse con `<Private>false</Private>` para evitar que se copien a la carpeta de salida del plugin, ya que AutoCAD ya las tiene.
    *   Es útil definir una propiedad como `<AutoCADBasePath>C:\Program Files\Autodesk\AutoCAD 2026\</AutoCADBasePath>` para gestionar fácilmente la ruta a estas DLLs. Esta ruta debe ajustarse a la instalación local.
*   **Habilitar UI (Windows Forms/WPF):**
    *   Además de cambiar el `TargetFramework` a `net8.0-windows`, se debe añadir:
        *   Para Windows Forms: `<UseWindowsForms>true</UseWindowsForms>`
        *   Para WPF: `<UseWPF>true</UseWPF>`
    *   La referencia explícita `<FrameworkReference Include="Microsoft.WindowsDesktop.App.WindowsForms" ... />` puede generar una advertencia (`NETSDK1086`) ya que es implícita con las configuraciones anteriores. Se puede comentar o eliminar.

## 2. Definición de Comandos de AutoCAD

*   **Atributo de Ensamblado:** Es crucial declarar a nivel de ensamblado qué clases contienen comandos:
    *   `[assembly: CommandClass(typeof(TuNamespace.TuClaseDeComandos))]`
*   **Atributo de Método:** Cada método público que represente un comando debe ser decorado:
    *   `[CommandMethod("NOMBRE_DEL_COMANDO_EN_AUTOCAD")]`

## 3. Interacción con la API de AutoCAD

*   **Objetos Principales:**
    *   `Autodesk.AutoCAD.ApplicationServices.Application`: Punto de entrada para muchas funcionalidades globales.
    *   `Application.DocumentManager.MdiActiveDocument`: Para obtener el documento activo.
    *   `doc.Editor`: Para interactuar con el usuario (línea de comandos, prompts).
    *   `doc.Database`: Para acceder y modificar la base de datos del dibujo.
*   **Transacciones:** Cualquier operación de lectura o escritura en la `Database` debe estar encapsulada en una `Transaction`.
    *   `using (Transaction tr = db.TransactionManager.StartTransaction()) { ... tr.Commit(); // o tr.Abort(); }`
*   **Ambigüedad de `Application`:** Al usar Windows Forms, el namespace `System.Windows.Forms` también tiene una clase `Application`. Esto crea ambigüedad con `Autodesk.AutoCAD.ApplicationServices.Application`. Se debe calificar explícitamente:
    *   `Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(...)`
    *   `Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager...`

## 4. Configuración de Visual Studio Code

*   **`tasks.json`:** Define cómo compilar el proyecto. Se usa `dotnet build` apuntando al archivo `.csproj`.
*   **`launch.json`:** Configura la depuración. Para plugins de AutoCAD, se usa una configuración de tipo `coreclr` con `request: "attach"` y `processName: "acad.exe"`.
*   **Carpeta Raíz del Espacio de Trabajo:** Para que VS Code detecte correctamente la configuración de `launch.json` (y aparezca en el menú de depuración), la carpeta que contiene el subdirectorio `.vscode` (es decir, la carpeta del proyecto del plugin, ej. `MiPrimerPluginAutoCAD`) debe estar abierta como la carpeta raíz en VS Code.
*   **Recargar Ventana:** A veces, después de crear o modificar `launch.json` o `tasks.json`, es necesario recargar la ventana de VS Code (`Developer: Reload Window`) para que los cambios surtan efecto.

## 5. Carga y Recarga de Plugins en AutoCAD

*   **Comando `NETLOAD`:** Es el comando estándar para cargar ensamblados .NET en AutoCAD.
*   **Error "Assembly with same name is already loaded":**
    *   Este error ocurre porque AutoCAD carga la DLL en su AppDomain y no la descarga automáticamente. Al intentar cargar una nueva versión con `NETLOAD` sin reiniciar, se produce un conflicto.
    *   **Solución más simple (especialmente durante el desarrollo inicial):** Cerrar AutoCAD completamente y volver a abrirlo antes de usar `NETLOAD` con la nueva versión de la DLL.
*   **Variables de Seguridad `SECURELOAD` y `TRUSTEDPATHS`:**
    *   Si un plugin no carga, podría ser debido a estas configuraciones de seguridad. La carpeta que contiene la DLL del plugin debe estar en `TRUSTEDPATHS`, o `SECURELOAD` debe estar configurado apropiadamente (ej. `0` o `1` para desarrollo, aunque `0` es menos seguro).

## 6. Manejo de Advertencias de Compilación y Nulabilidad

*   **Conflictos de Versión (`MSB3277`):** Comunes al referenciar DLLs de AutoCAD que pueden depender de versiones diferentes de ensamblados de .NET Framework (como `WindowsBase`, `System.Drawing`). Generalmente, si las DLLs de AutoCAD se referencian con `<Private>false</Private>`, estas advertencias no impiden la funcionalidad.
*   **Advertencias de Nulabilidad (C#):**
    *   `CS8618`: "Non-nullable field/property must contain a non-null value when exiting constructor." Si los campos se inicializan en un método llamado desde el constructor (como `InitializeComponent` en WinForms), se pueden declarar como anulables (ej. `Button? btnOk;`) o inicializar la propiedad a un valor por defecto (ej. `ValorIngresado = string.Empty;`).
    *   `CS8622`: "Nullability of reference types in type of parameter ... doesn't match target delegate". Asegurar que las firmas de los manejadores de eventos coincidan con la nulabilidad esperada por el delegado (ej. `object? sender` en lugar de `object sender` para `EventHandler`).

## 7. Codificación de Archivos

*   **Byte Order Mark (BOM):** En algunos casos, un BOM al inicio de los archivos de código C# (visible como `ï»¿` o similar si se abre con una codificación incorrecta) puede causar problemas sutiles o ser simplemente innecesario. Asegurar una codificación consistente (UTF-8 sin BOM es común) puede ayudar. (En este caso, el usuario lo corrigió).

Estas lecciones cubren los aspectos fundamentales encontrados y resueltos durante el proceso, sirviendo como una buena base para futuros desarrollos de plugins para AutoCAD.
---

## 8. Interfaz de Usuario Avanzada (PaletteSet y WPF)

*   **`Autodesk.AutoCAD.Windows.PaletteSet`:**
    *   Se utiliza para crear interfaces de usuario no modales (paletas) que pueden permanecer abiertas mientras el usuario trabaja en AutoCAD.
    *   **Identificación Única:** El constructor de `PaletteSet` requiere un nombre (string) y un `System.Guid` único. Es crucial generar un nuevo GUID para cada `PaletteSet` distinto para evitar conflictos.
        *   Ejemplo: `new PaletteSet("Mi Paleta", new System.Guid("TU-GUID-UNICO-AQUI"));`
    *   **Añadir Contenido WPF:** Se pueden alojar controles `System.Windows.Controls.UserControl` (WPF) en una `PaletteSet` usando el método `AddVisual()`.
        *   Ejemplo: `miPaletteSet.AddVisual("Título de la Pestaña", miUserControlWPF);`
    *   **Visibilidad y Acoplamiento:**
        *   La visibilidad se controla con la propiedad `Visible`: `miPaletteSet.Visible = true;`.
        *   El estado de acoplamiento se puede establecer con la propiedad `Dock`: `miPaletteSet.Dock = Autodesk.AutoCAD.Windows.DockSides.Right;` (Corrección: `SetDockingSide` no es el método correcto, se asigna a la propiedad `Dock`).
    *   **Manejo de Eventos `StateChanged` y Suscripción Inicial:**
        *   El evento `StateChanged` de `PaletteSet` es útil para detectar cambios de visibilidad (Visible, Hidden, Closed) y suscribir/desuscribir eventos de la base de datos del documento en consecuencia.
        *   **Importante:** Para la carga inicial de datos y la suscripción a eventos cuando la paleta se muestra por primera vez (ej. mediante un comando), puede ser necesario llamar explícitamente a los métodos de suscripción y carga de datos dentro del método que hace visible la paleta (ej. `Show()`), además de la lógica en `StateChanged`. Esto asegura la inicialización incluso si el primer evento `StateChanged` a `Visible` no se dispara o se comporta de forma inesperada inmediatamente después de la creación y primera visualización de la paleta.
    *   **Gestión de Instancia Única:** Es una buena práctica gestionar una única instancia de `PaletteSet` (por ejemplo, a través de un miembro estático en una clase contenedora) para asegurar que solo se muestre una paleta de ese tipo.
    *   **Referencia Necesaria:** Para usar `PaletteSet` y otras clases relacionadas con la UI de AutoCAD, se debe referenciar `AcWindows.dll` en el archivo `.csproj`, con `<Private>false</Private>`.
*   **Integración de UserControls WPF:**
    *   El `UserControl` de WPF se diseña como de costumbre (XAML y code-behind).
    *   El `DataContext` del `UserControl` se puede asignar a un ViewModel (patrón MVVM) para separar la lógica de la presentación.
    *   Las interacciones entre el ViewModel y la API de AutoCAD (ej. para obtener datos del dibujo) deben seguir las reglas de threading (ej. usar `Dispatcher.Invoke` si se actualiza la UI desde un hilo que no es el de la UI, aunque los eventos de AutoCAD suelen estar en el hilo principal).
---

## 9. Resolución de Errores de Compilación Persistentes

Durante el desarrollo, pueden surgir errores de compilación que persisten a pesar de que el código fuente parezca correcto. Un ejemplo fue el error `CS0234` (tipo o espacio de nombres no encontrado) que aparecía para `Autodesk.AutoCAD.Windows.PaletteSetState`, reportando un supuesto error tipográfico (`Palet teSetState`) que no era visible en el archivo.

Estrategias para abordar estos problemas:

*   **Verificación Estándar:**
    *   Asegurarse de que todas las directivas `using` necesarias estén presentes.
    *   Confirmar que las referencias a ensamblados (ej. `AcWindows.dll` para `PaletteSetState`) estén correctamente configuradas en el archivo `.csproj` y que las DLLs existan en las rutas especificadas.
*   **Limpieza del Entorno de Compilación:**
    *   **Cerrar la aplicación anfitriona (AutoCAD):** Si el plugin estaba previamente cargado, AutoCAD puede bloquear los archivos DLL, impidiendo que `dotnet clean` o el proceso de compilación los eliminen o sobrescriban. Esto puede llevar a que el compilador trabaje con versiones desactualizadas o corruptas de los artefactos de compilación. Siempre cerrar AutoCAD antes de una limpieza profunda o si se sospecha de bloqueo de archivos.
    *   **`dotnet clean`:** Ejecutar este comando para eliminar los artefactos de compilación de la carpeta `bin` y `obj`.
    *   **Eliminación manual de la carpeta `obj`:** Si `dotnet clean` no resuelve el problema (a veces no puede eliminar archivos bloqueados), eliminar manualmente la carpeta `obj` completa del proyecto (con AutoCAD cerrado) puede forzar una reconstrucción más completa de los archivos intermedios.
*   **Verificación del Código Fuente:**
    *   **Reescritura completa del archivo:** Si se sospecha de caracteres invisibles o corrupción sutil del archivo, copiar el contenido a un editor de texto plano, verificarlo y luego pegarlo de nuevo en un archivo nuevo o sobrescribir el existente puede ayudar. Usar la herramienta `write_to_file` con el contenido completo puede lograr un efecto similar.
    *   **`search_and_replace`:** Para confirmar que un supuesto error tipográfico (como el reportado por el compilador) no existe realmente en el archivo.
    *   **Comentar código problemático:** Aislar la sección de código que el compilador marca como errónea comentándola temporalmente. Si el proyecto compila sin esa sección, confirma que el problema está localizado allí, incluso si la sintaxis parece correcta. Esto puede ayudar a enfocar la depuración.
*   **Reiniciar Herramientas de Desarrollo:**
    *   **Reiniciar VS Code:** Puede limpiar cachés internas del editor o del servidor de lenguaje C#.
    *   **Reiniciar la computadora:** Como último recurso para problemas de caché a nivel de sistema o procesos "zombie".
*   **Consideraciones Adicionales:**
    *   **Errores tipográficos sutiles:** A veces, el error reportado por el compilador puede ser ligeramente diferente al error real, o un error tipográfico en una parte del código puede tener efectos en cascada. Revisar cuidadosamente el código alrededor de la línea reportada.
    *   **Versiones del SDK de .NET:** Asegurarse de que el SDK de .NET correcto esté siendo utilizado y que no haya conflictos entre versiones si hay múltiples SDKs instalados.
    *   **Codificación de archivos:** Aunque menos probable para errores `CS0234`, asegurar una codificación consistente (UTF-8 es estándar) puede prevenir problemas de análisis.

En el caso del error persistente con `PaletteSetState`, la solución final fue comentar la sección de código que lo utilizaba (`PaletteSet_StateChanged` y la suscripción al evento `StateChanged`). Esto permitió que el proyecto compilara, indicando que el problema estaba intrínsecamente ligado a cómo el compilador interpretaba esas líneas específicas, a pesar de que parecían sintácticamente correctas en múltiples revisiones. La causa exacta del "error fantasma" del compilador no se determinó completamente, pero el aislamiento del código fue clave para avanzar.
---

## 10. Lecciones del Plugin BlockLister (Actualización en Tiempo Real)

El desarrollo del plugin `BlockListerPlugin` con una `PaletteSet` que se actualiza en tiempo real reforzó y añadió las siguientes lecciones:

*   **Manejo de Eventos de `PaletteSet` (`StateChanged`):**
    *   El evento `StateChanged` es crucial para gestionar la suscripción y desuscripción a eventos de la base de datos del documento (ej. `ObjectAppended`, `ObjectErased`, `ObjectModified`) y eventos del `DocumentManager` (ej. `DocumentActivated`).
    *   Se deben suscribir los eventos cuando la paleta se hace visible (`PaletteSetState.Visible`) y desuscribir cuando se oculta o cierra (`PaletteSetState.Hidden`, `PaletteSetState.Closed`).
    *   **Solución para Errores Persistentes del Compilador (`CS0234`):** En casos donde el compilador reporta errores persistentes con tipos de enumeración de la API de AutoCAD (como `PaletteSetState`) a pesar de que la sintaxis parece correcta, una solución alternativa (aunque menos ideal) es convertir el estado de la enumeración a su valor entero subyacente y comparar con esos enteros.
        *   Ejemplo: `int newStateValue = (int)e.NewState; if (newStateValue == 0) { /* Visible */ }`. Esto requiere conocer los valores enteros de la enumeración.
    *   **Inicialización Explícita en `Show()`:** Para asegurar que la carga inicial de datos y la suscripción a eventos ocurran de manera fiable la primera vez que se muestra la paleta, es una buena práctica llamar explícitamente a los métodos de suscripción y carga de datos dentro del método que hace visible la paleta (ej. `Show()`), además de la lógica en `StateChanged`. Esto añade robustez si el primer evento `StateChanged` a `Visible` no se comporta como se espera.
*   **Actualización de UI desde Eventos de AutoCAD:**
    *   Cuando se actualiza una UI de WPF (como una `ObservableCollection` vinculada a un `DataGrid`) desde un manejador de eventos de AutoCAD, es esencial usar `Dispatcher.Invoke` para asegurar que la actualización ocurra en el hilo de la UI.
        *   Ejemplo: `_blockListerViewInstance.Dispatcher.Invoke(() => { viewModel.LoadBlocks(); });`
*   **Filtrado de Bloques:**
    *   Al listar bloques de un dibujo, es común necesitar filtrar para excluir bloques no deseados como:
        *   Bloques anónimos (cuyo nombre usualmente comienza con `*`).
        *   Bloques de referencias externas (`BlockTableRecord.IsFromExternalReference`).
        *   Bloques de layout (`BlockTableRecord.IsLayout`).
        *   Bloques anónimos (verificando también `BlockTableRecord.IsAnonymous`).
*   **Conteo de Instancias de Bloques:**
    *   El método `BlockTableRecord.GetBlockReferenceIds(true, false)` es una forma eficiente de obtener todas las `ObjectId` de las referencias directas a un bloque que no han sido borradas. El `Count` de esta colección da el número de instancias.
*   **Depuración de Eventos:**
    *   Usar `Editor.WriteMessage()` dentro de los manejadores de eventos es una técnica simple pero efectiva para verificar si los eventos se están disparando y en qué secuencia, ayudando a diagnosticar problemas con la lógica de eventos.
*   **Importancia de Cerrar AutoCAD Durante la Compilación:**
    *   Reiterado: AutoCAD bloquea las DLLs de los plugins cargados. Es imprescindible cerrar AutoCAD completamente (verificando el Administrador de Tareas si es necesario) antes de compilar para evitar errores `MSB3021` y `MSB3027` (archivo bloqueado) y asegurar que `dotnet clean` funcione correctamente.
---

## 11. Lecciones Avanzadas de UI y Depuración en BlockListerPlugin

La mejora de la interfaz de `BlockListerPlugin` para incluir iconos y un estilo oscuro, junto con la resolución de problemas de carga de datos, proporcionó las siguientes lecciones detalladas:

### 11.1 Obtención y Visualización de Iconos de Bloques

*   **Diagnóstico Inicial de `BlockTableRecord.PreviewIcon`:**
    *   Se descubrió que `BlockTableRecord.PreviewIcon` devuelve un `System.Drawing.Bitmap` (no un `System.Drawing.Icon` como se supuso inicialmente).
    *   La propiedad `BlockTableRecord.HasPreviewIcon` es crucial para el diagnóstico. Si esta propiedad es `false`, `PreviewIcon` consistentemente devolverá `null`. Esto puede ocurrir incluso si herramientas como DesignCenter muestran una vista previa (sugiriendo que DesignCenter podría tener mecanismos de generación de vistas previas más robustos o bajo demanda).
    *   En el caso de `BlockListerPlugin`, se confirmó que `HasPreviewIcon` era `false` para los bloques del dibujo de prueba.

*   **Solución Robusta: `CMLContentSearchPreviews.GetBlockTRThumbnail()`:**
    *   Cuando `PreviewIcon` no está disponible o es `null`, el método `Autodesk.AutoCAD.Windows.Data.CMLContentSearchPreviews.GetBlockTRThumbnail(BlockTableRecord btr)` demostró ser una alternativa eficaz.
    *   Este método devuelve directamente un `System.Windows.Media.ImageSource`, que es ideal para enlazar en WPF (ej., a un control `Image`) y evita la conversión manual desde `System.Drawing.Bitmap`.
    *   Se debe añadir `using Autodesk.AutoCAD.Windows.Data;`.
    *   Ejemplo de implementación:
        ```csharp
        // Dentro de BlockManager.cs, método GetBlockCounts
        ImageSource? iconImage = null;
        bool btrHasPreviewIconProperty = btr.HasPreviewIcon; // Para logging
        try
        {
            iconImage = CMLContentSearchPreviews.GetBlockTRThumbnail(btr);
            iconImage?.Freeze(); // Buena práctica para rendimiento y uso entre hilos.
        }
        catch (System.Exception ex)
        {
            // Loguear el error, ej.
            // Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[ERROR] Icono para {btr.Name}: {ex.Message}");
            iconImage = null;
        }
        // Asignar iconImage a la propiedad del modelo (ej. BlockInfo.IconImageSource)
        ```

*   **Visualización en WPF:**
    *   Usar un control `Image` en el `DataTemplate` de un `ItemsControl` o `ListBox`:
        `<Image Source="{Binding IconImageSource}" Width="48" Height="48" ... />`
    *   Ajustar `Width` y `Height` según las necesidades visuales.

### 11.2 Depuración y Solución de Cargas Múltiples/Listas Repetidas en `PaletteSet`

El problema de que la lista de bloques apareciera repetida se debió a múltiples llamadas al método de carga de datos (`RefreshBlockList` -> `LoadBlocks`).

*   **Diagnóstico con Logs Detallados:**
    *   Es fundamental añadir mensajes de depuración (`Editor.WriteMessage`) en puntos clave para rastrear el flujo de ejecución:
        *   Inicio del método `Show()` de la paleta.
        *   Antes y después de establecer `PaletteSet.Visible = true;`.
        *   Entrada y puntos de decisión clave dentro de `PaletteSet_StateChanged` (registrando `e.NewState` y su valor entero `(int)e.NewState`).
        *   Inicio de `RefreshBlockList()` y `LoadBlocks()`.
    *   Estos logs ayudaron a identificar que `PaletteSet_StateChanged` se disparaba con `e.NewState.ToString()` reportando "Show" pero con un valor entero de `1` (que corresponde a `Hidden`), impidiendo la carga inicial desde este evento.
    *   También revelaron múltiples llamadas a `RefreshBlockList` provenientes de diferentes puntos.

*   **Causas Identificadas para Múltiples Cargas:**
    1.  Llamada a `LoadBlocks()` en el constructor del `ViewModel`: Causa una carga antes de que la UI esté completamente lista o sea visible.
    2.  Llamada explícita a `RefreshBlockList()` en el método `Show()` de la paleta: Si no se controla adecuadamente, puede sumarse a otras cargas.
    3.  Comportamiento del evento `PaletteSet_StateChanged`: Puede dispararse varias veces o con estados inesperados durante la inicialización de la paleta.
    4.  Otros eventos (`OnDocumentActivated`, `ObjectAppended`, etc.): Si están suscritos, también pueden llamar a `RefreshBlockList()`.

*   **Estrategia de Solución Implementada:**
    1.  **Eliminar Carga del Constructor del ViewModel:** Se comentó la llamada a `LoadBlocks()` en el constructor de `BlockListerViewModel` para que la paleta controle cuándo se cargan los datos por primera vez.
    2.  **Carga Inicial Controlada en `Show()`:** Se restauró una llamada explícita a `SubscribeToDocumentEvents()` y `RefreshBlockList()` dentro del método `Show()` de `BlockListerPalette`, pero condicionada a que la paleta se acabe de crear (`justCreated == true`). Esto asegura que haya al menos una carga cuando la paleta se muestra por primera vez, especialmente si `StateChanged` no es fiable para la visualización inicial inmediata.
    3.  **Prevenir Reentrada con Bandera `_isLoading`:** Se introdujo una bandera booleana estática `_isLoading` en `BlockListerPalette`:
        ```csharp
        private static bool _isLoading = false;

        private static void RefreshBlockList()
        {
            if (_isLoading)
            {
                // Log opcional: Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\n[PALETTE_DEBUG] RefreshBlockList SKIPPED (already loading)");
                return;
            }
            _isLoading = true;
            // ... (resto de la lógica de RefreshBlockList, incluyendo Dispatcher.Invoke) ...
            _isLoading = false; // Restablecer después de que la operación de carga se complete.
                                // Colocar después de Dispatcher.Invoke si la operación dentro es síncrona para la UI.
            // Log opcional: Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\n[PALETTE_DEBUG] RefreshBlockList COMPLETED, _isLoading set to false");
        }
        ```
        Esta bandera previene que `RefreshBlockList` se ejecute si ya hay una carga en curso, evitando así las repeticiones causadas por múltiples eventos que se disparan en rápida sucesión.

### 11.3 Errores de Compilación Adicionales y Notas

*   **Ambigüedad de `Application` (CS0104):** Al añadir `using Autodesk.AutoCAD.ApplicationServices;` en un archivo que también puede "ver" `System.Windows.Application` (común en proyectos WPF), las llamadas a `Application.DocumentManager...` deben calificarse completamente como `Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager...` para resolver la ambigüedad.
*   **`PaletteSetState` y CS0103:** Al comparar `PaletteSetStateEventArgs.NewState` con miembros de la enumeración `Autodesk.AutoCAD.Windows.PaletteSetState` (ej. `PaletteSetState.Visible`), si el compilador no encuentra el tipo (CS0103), se debe recurrir a comparar el valor entero: `int newStateValue = (int)e.NewState; if (newStateValue == 0) { /* Visible */ }`. Es crucial conocer los valores enteros correctos de la enumeración.
*   **Bloqueo de DLL por AutoCAD (MSB302x):** Se reitera la importancia crítica de cerrar completamente todas las instancias de AutoCAD (verificando el Administrador de Tareas si es necesario) antes de compilar. De lo contrario, la DLL del plugin puede estar bloqueada, impidiendo que el proceso de compilación la sobrescriba en el directorio `bin/`, lo que lleva a que se prueben versiones desactualizadas del código.
*   **Advertencia de Nulabilidad (CS8600):** Al asignar una propiedad que puede ser nula (ej. `MdiActiveDocument`) a una variable local declarada como no nullable, se debe declarar la variable local como nullable (ej. `Document? doc`).
*   **Variable no Usada (CS0219):** Eliminar variables que se asignan pero cuyos valores nunca se usan (ej. `justCreated` después de refactorizar la lógica de `Show()`).
---

## 12. Gestión de Rendimiento con Eventos de Base de Datos (Debounce y Control de Carga)

Cuando un plugin se suscribe a eventos de la base de datos de AutoCAD (como `ObjectAppended`, `ObjectModified`, `ObjectErased`) o eventos de cambio de documento (`DocumentActivated`) para actualizar una interfaz de usuario en tiempo real, operaciones como copiar múltiples objetos pueden disparar una gran cantidad de estos eventos en rápida sucesión. Si cada evento provoca una actualización costosa de la UI (ej., recargar una lista completa de bloques con generación de miniaturas), esto puede degradar significativamente el rendimiento de AutoCAD.

*   **Problema:** Múltiples y frecuentes llamadas a métodos de actualización de UI debido a una ráfaga de eventos de AutoCAD, causando lentitud y posible repetición de datos si las cargas se superponen.

*   **Solución Combinada Implementada en `BlockListerPlugin`:**

    1.  **Control de Carga con Bandera (`_isLoading`):**
        *   Se introdujo una bandera booleana estática (ej., `private static bool _isLoading = false;`) en la clase que maneja la paleta (`BlockListerPalette.cs`).
        *   El método principal de actualización (`RefreshBlockList()`) verifica esta bandera al inicio. Si es `true`, la ejecución se omite para prevenir reentradas o ejecuciones concurrentes.
        *   La bandera se establece a `true` inmediatamente después de la verificación y a `false` una vez que la operación de actualización (incluyendo cualquier llamada a `Dispatcher.Invoke`) se considera completa.
        ```csharp
        // En BlockListerPalette.cs
        private static bool _isLoading = false;

        private static void RefreshBlockList()
        {
            if (_isLoading)
            {
                // Log opcional para depuración:
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\n[PALETTE_DEBUG] RefreshBlockList SKIPPED (already loading)");
                return;
            }
            _isLoading = true;
            // Log opcional: Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\n[PALETTE_DEBUG] RefreshBlockList CALLED");
            
            if (_blockListerViewInstance?.DataContext is BlockListerViewModel viewModel)
            {
                _blockListerViewInstance.Dispatcher.Invoke(() =>
                {
                    viewModel.LoadBlocks();
                });
            }
            _isLoading = false; 
            // Log opcional: Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\n[PALETTE_DEBUG] RefreshBlockList COMPLETED, _isLoading set to false");
        }
        ```

    2.  **Mecanismo de "Debounce" con `DispatcherTimer`:**
        *   Para los eventos que se disparan con alta frecuencia (eventos de base de datos, `DocumentActivated`), se implementó un `DispatcherTimer` para agrupar múltiples solicitudes de actualización en una sola.
        *   **Campos y Constante:**
            ```csharp
            private static DispatcherTimer? _debounceTimer;
            private const int DebounceTimeMilliseconds = 500; // Ajustable (ej. 250-500ms)
            ```
        *   **Inicialización del Temporizador (perezosa):**
            ```csharp
            private static void InitializeDebounceTimer()
            {
                if (_debounceTimer == null)
                {
                    _debounceTimer = new DispatcherTimer();
                    _debounceTimer.Interval = TimeSpan.FromMilliseconds(DebounceTimeMilliseconds);
                    _debounceTimer.Tick += DebounceTimer_Tick;
                }
            }
            ```
        *   **Manejador del `Tick`:**
            ```csharp
            private static void DebounceTimer_Tick(object? sender, EventArgs e)
            {
                _debounceTimer?.Stop();
                RefreshBlockList(); // Llama al método de actualización real (que ya tiene la guarda _isLoading)
            }
            ```
        *   **Método para Solicitar Actualización con Debounce:**
            ```csharp
            private static void RequestRefreshWithDebounce()
            {
                InitializeDebounceTimer(); 
                _debounceTimer?.Stop(); // Reinicia el temporizador si ya está corriendo
                _debounceTimer?.Start(); // Inicia/reinicia el temporizador
            }
            ```
        *   **Modificación de Manejadores de Eventos:** Los manejadores como `OnDatabaseObjectChanged`, `OnDatabaseObjectErased`, y `OnDocumentActivated` se modificaron para llamar a `RequestRefreshWithDebounce()` en lugar de `RefreshBlockList()` directamente.
            ```csharp
            private static void OnDatabaseObjectChanged(object? sender, ObjectEventArgs e)
            {
                RequestRefreshWithDebounce();
            }
            // Similar para OnDatabaseObjectErased y OnDocumentActivated.
            ```

*   **Consideraciones para la Carga Inicial:**
    *   Las cargas que deben ser inmediatas (ej., la primera vez que se muestra la paleta a través de `Show()` o cuando `PaletteSet_StateChanged` indica que se ha vuelto visible) pueden seguir llamando a `RefreshBlockList()` directamente. La bandera `_isLoading` dentro de `RefreshBlockList` ayudará a prevenir problemas si estos eventos directos coinciden con un tick del debounce timer o múltiples eventos de estado.
    *   En `BlockListerPlugin`, la llamada explícita a `RefreshBlockList()` en `Show()` (cuando `justCreated` es `true`) y la llamada desde `PaletteSet_StateChanged` (cuando `newStateValue == 0`) se mantuvieron para la respuesta inicial, confiando en `_isLoading` para gestionar la concurrencia.

Esta combinación de un control de carga (`_isLoading`) y un "debounce" para eventos frecuentes mejora significativamente la responsividad de AutoCAD y previene la sobrecarga de la UI y la duplicación de datos.