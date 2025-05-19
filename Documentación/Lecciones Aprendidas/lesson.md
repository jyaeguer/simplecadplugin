# Lecciones Aprendidas: Desarrollo de Plugins para AutoCAD con .NET y VS Code

Este documento resume las lecciones clave aprendidas durante la configuración de un entorno de desarrollo y la creación de plugins para AutoCAD utilizando .NET y Visual Studio Code.

## 1. Configuración del Proyecto (`.csproj`)

*   **Framework de Destino:** Para plugins de AutoCAD 2026, se requiere `.NET 8.0`.
    *   Si el plugin no tiene interfaz de usuario (UI): `<TargetFramework>net8.0</TargetFramework>`
    *   Si el plugin incluye UI (Windows Forms o WPF): `<TargetFramework>net8.0-windows</TargetFramework>`.
*   **Plataforma de Destino:** AutoCAD es una aplicación de 64 bits, por lo que el plugin debe compilarse para `x64`.
    *   Añadir: `<PlatformTarget>x64</PlatformTarget>`.
*   **Referencias a DLLs de AutoCAD:**
    *   Las DLLs principales son `AcMgd.dll`, `AcDbMgd.dll`, y `AcCoreMgd.dll`. Para UI con `PaletteSet`, también se necesita `AcWindows.dll`.
    *   Deben referenciarse con `<Private>false</Private>` para evitar que se copien a la carpeta de salida del plugin, ya que AutoCAD ya las tiene.
    *   Es útil definir una propiedad como `<AutoCADBasePath>C:\Program Files\Autodesk\AutoCAD 2026\</AutoCADBasePath>` para gestionar fácilmente la ruta a estas DLLs. Esta ruta debe ajustarse a la instalación local.
*   **Habilitar UI (Windows Forms/WPF):**
    *   Además de cambiar el `TargetFramework` a `net8.0-windows`, se debe añadir:
        *   Para Windows Forms: `<UseWindowsForms>true</UseWindowsForms>`
        *   Para WPF: `<UseWPF>true</UseWPF>`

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
*   **Ambigüedad de `Application`:** Al usar Windows Forms o WPF, el namespace `System.Windows` también tiene una clase `Application`. Esto crea ambigüedad con `Autodesk.AutoCAD.ApplicationServices.Application`. Se debe calificar explícitamente.

## 4. Configuración de Visual Studio Code

*   **`tasks.json`:** Define cómo compilar el proyecto. Se usa `dotnet build` apuntando al archivo `.csproj`.
*   **`launch.json`:** Configura la depuración. Para plugins de AutoCAD, se usa una configuración de tipo `coreclr` con `request: "attach"` y `processName: "acad.exe"`.
*   **Recargar Ventana:** A veces, después de crear o modificar `launch.json` o `tasks.json`, es necesario recargar la ventana de VS Code (`Developer: Reload Window`).

## 5. Carga y Recarga de Plugins en AutoCAD

*   **Comando `NETLOAD`:** Es el comando estándar para cargar ensamblados .NET en AutoCAD.
*   **Error "Assembly with same name is already loaded":**
    *   Ocurre porque AutoCAD carga la DLL en su AppDomain y no la descarga automáticamente.
    *   **Solución:** Cerrar AutoCAD completamente y volver a abrirlo antes de usar `NETLOAD` con la nueva versión de la DLL.
*   **Variables de Seguridad `SECURELOAD` y `TRUSTEDPATHS`:**
    *   Si un plugin no carga, podría ser debido a estas configuraciones. La carpeta de la DLL debe estar en `TRUSTEDPATHS`.

## 6. Manejo de Advertencias y Errores de Compilación

*   **Conflictos de Versión (`MSB3277`):** Comunes al referenciar DLLs de AutoCAD. Generalmente, si las DLLs de AutoCAD se referencian con `<Private>false</Private>`, estas advertencias no impiden la funcionalidad.
*   **Advertencias de Nulabilidad (C# CS86xx):**
    *   `CS8618`: "Non-nullable field/property must contain a non-null value...". Inicializar en constructor o declarar como anulable.
    *   `CS8600/CS8601/CS8602/CS8603/CS8604`: Relacionadas con la conversión o desreferencia de tipos que aceptan valores NULL. Revisar y ajustar el código para manejar correctamente la nulabilidad.
*   **Errores de Bloqueo de Archivos (`MSB3021`, `MSB3027`):**
    *   Ocurren si AutoCAD tiene la DLL del plugin bloqueada durante la compilación (ej. `The process cannot access the file '...\BlockListerPlugin.dll' because it is being used by another process. El archivo se ha bloqueado por: "AutoCAD Application (PID)"`).
    *   **Solución:** Asegurarse de que todas las instancias de AutoCAD estén cerradas completamente (verificar en el Administrador de Tareas si es necesario) antes de compilar.
*   **Errores de XAML (`System.Windows.Markup.XamlParseException`):**
    *   **`Can only base on a Style with target type that is base type 'ControlName'`**:
        *   **Causa:** Ocurre si un `Style` con `BasedOn="{StaticResource {x:Type SomeBaseControl}}"` intenta heredar de un estilo implícito de un tipo base de una manera que el motor XAML no puede resolver correctamente, especialmente si las plantillas de control o propiedades predeterminadas no son directamente compatibles.
        *   **Ejemplo:** Un `Style TargetType="ToggleButton"` con `BasedOn="{StaticResource {x:Type Button}}"` puede causar este error.
        *   **Solución:** En lugar de usar `BasedOn` para heredar de un tipo base implícito, replicar las propiedades deseadas del estilo base directamente en el estilo del control derivado, o crear un estilo explícito con `x:Key` para el control base y luego usar `BasedOn="{StaticResource KeyDelEstiloBase}"`. Para el ejemplo del `ToggleButton`, se eliminó el `BasedOn` y se definieron explícitamente las propiedades `Background`, `Foreground`, `BorderBrush` y `Padding`.
    *   **`Cannot find resource named 'ResourceName'. Resource names are case sensitive.`**:
        *   **Causa:** Ocurre si un `StaticResource` (ej. `Converter={StaticResource MiConvertidor}`) no está definido en los diccionarios de recursos accesibles para el control actual.
        *   **Solución:** Asegurarse de que el recurso (ej. una instancia de un `IValueConverter`) esté definido con un `x:Key` en la sección `<UserControl.Resources>`, `<Window.Resources>`, `<Application.Resources>` o en un `ResourceDictionary` fusionado, antes de que se intente usar.
            ```xml
            <UserControl.Resources>
                <local:MiConvertidor x:Key="MiConvertidor"/>
                <!-- Otros recursos -->
            </UserControl.Resources>
            ```
    *   **`'Provide value on 'System.Windows.StaticResourceExtension' threw an exception.' ... ---> System.Exception: Cannot find resource named 'SomeConverter'.`**: Este es a menudo el mismo problema que el anterior, donde el recurso estático no se encuentra. La solución es la misma: definir el recurso con `x:Key` en un ámbito accesible.
    *   **Error de XAML `MC3050: no se puede encontrar el tipo 'TypeName'` (ej. `ListSortDirection`) al usar `x:Static` en `ConverterParameter`:**
        *   **Causa:** El compilador de XAML puede tener problemas para resolver tipos de enumeración directamente con `x:Static SomeNamespace:EnumType.Member` dentro de un `ConverterParameter`, especialmente si los espacios de nombres XML no están perfectamente alineados o por otras complejidades del motor XAML.
        *   **Solución:** En lugar de pasar el miembro del enum directamente con `x:Static`, pasar el nombre del miembro del enum como un string (ej. `ConverterParameter="Ascending"`). Luego, modificar el `IValueConverter` para que en sus métodos `Convert` y `ConvertBack` pueda parsear este string al tipo de enumeración esperado (ej. `ListSortDirection`).

## 7. Interfaz de Usuario Avanzada (PaletteSet y WPF)

*   **`Autodesk.AutoCAD.Windows.PaletteSet`:** Para interfaces no modales. Requiere un nombre y un `System.Guid` único.
*   **Añadir Contenido WPF:** Usar `miPaletteSet.AddVisual("Título Pestaña", miUserControlWPF);`.
*   **Gestión de Eventos `StateChanged`:** Crucial para suscribir/desuscribir eventos de la base de datos del documento (`ObjectAppended`, `ObjectErased`, `ObjectModified`) y del `DocumentManager` (`DocumentActivated`) cuando la paleta se hace visible u oculta.
*   **Actualización de UI desde Eventos de AutoCAD:** Usar `Dispatcher.Invoke` para actualizar la UI de WPF desde hilos de eventos de AutoCAD.
*   **Filtrado de Bloques (Lógica):** Excluir bloques anónimos (`*...`), de referencias externas (`IsFromExternalReference`), de layout (`IsLayout`).
*   **Conteo de Instancias:** `BlockTableRecord.GetBlockReferenceIds(true, false).Count`.

## 8. Implementación de Filtros y Ordenación en WPF (MVVM)

*   **`ICollectionView`:**
    *   Utilizar `CollectionViewSource.GetDefaultView(ObservableCollection<T>)` para obtener una instancia de `ICollectionView` sobre la colección de datos principal.
    *   Esta vista intermedia permite aplicar filtrado, ordenación y agrupación sin modificar la colección original.
    *   Enlazar el control de lista (ej. `ListBox`) a esta `ICollectionView` (`ItemsSource="{Binding FilteredAndSortedBlocks}"`).
*   **Propiedades del ViewModel para Filtros/Ordenación:**
    *   Definir propiedades en el ViewModel para cada criterio de filtro (ej. `NameSearchText`, `QuantityFilterCondition`) y dirección de ordenación (ej. `NameSortDirection` de tipo `ListSortDirection?`).
    *   Los setters de estas propiedades deben invocar `FilteredAndSortedBlocks.Refresh()` para aplicar los filtros o llamar a un método que actualice las `SortDescriptions`.
*   **Predicado de Filtro:**
    *   Asignar un método al delegado `FilteredAndSortedBlocks.Filter`. Este método recibe un ítem de la colección y devuelve `true` si el ítem debe mostrarse, `false` en caso contrario.
    *   Implementar la lógica para evaluar el ítem contra todos los criterios de filtro activos (búsqueda de texto, selección múltiple de lista, condiciones numéricas).
*   **Ordenación:**
    *   Manipular la colección `FilteredAndSortedBlocks.SortDescriptions`.
    *   Limpiar las descripciones existentes y añadir nuevas `SortDescription("PropertyName", ListSortDirection)` según los criterios seleccionados.
    *   Usar `FilteredAndSortedBlocks.DeferRefresh()` al modificar múltiples `SortDescriptions` para mejorar el rendimiento: `using (FilteredAndSortedBlocks.DeferRefresh()) { ... }`.
*   **`SelectableItemViewModel<T>`:**
    *   Crear una clase wrapper para elementos que se mostrarán en listas de filtros con checkboxes (ej. lista de nombres de bloques únicos).
    *   Esta clase debe implementar `INotifyPropertyChanged` y tener propiedades como `IsSelected` y `ItemValue`.
    *   Cuando `IsSelected` cambia, puede ser necesario notificar al ViewModel principal para que refresque la vista filtrada (ej. llamando a un método `ParentViewModel.RefreshFilteredView()`).
*   **Value Converters (`IValueConverter`):**
    *   **`EnumToBooleanConverter`:** Para enlazar `RadioButton`s (agrupados) a una propiedad de enumeración. El `ConverterParameter` especifica el valor del enum (como string) que representa ese `RadioButton`.
    *   **`NullableEnumToBooleanConverter`:** Similar al anterior, pero maneja propiedades de enumeración que aceptan valores NULL. Un `RadioButton` puede representar el estado `null` pasando `ConverterParameter="null"` (como string).
    *   **`EnumToVisibilityConverter`:** Para mostrar u ocultar elementos de UI basados en el valor de una propiedad de enumeración. Compara el valor del enum con el `ConverterParameter` (pasado como string).
    *   **Definición en XAML:** Instanciar los convertidores en `<UserControl.Resources>` con un `x:Key` para poder usarlos como `StaticResource`.
        ```xml
        <UserControl.Resources>
            <local:EnumToBooleanConverter x:Key="EnumToBooleanConverter"/>
            <local:NullableEnumToBooleanConverter x:Key="NullableEnumToBooleanConverter"/>
            <local:EnumToVisibilityConverter x:Key="EnumToVisibilityConverter"/>
        </UserControl.Resources>
        ```
*   **`EnumBindingSource` (MarkupExtension):**
    *   Para poblar `ComboBox`es u otros `ItemsControl`s con los valores de una enumeración.
    *   Puede modificarse para extraer y mostrar `DescriptionAttribute` de los miembros del enum.
    *   Uso en XAML: `ItemsSource="{Binding Source={local:EnumBindingSource {x:Type local:MiEnum}}}"`.
*   **Manejo de Parámetros de Convertidor en XAML (Enums):**
    *   En lugar de usar `x:Static SomeNamespace:EnumType.Member` en `ConverterParameter` (que puede dar errores de resolución XAML como `MC3050`), es más robusto pasar los nombres de los miembros del enum como strings (ej. `ConverterParameter="Ascending"` o `ConverterParameter="Between"`).
    *   Los `IValueConverter`s deben ser implementados para parsear estos strings de vuelta al tipo de enumeración correspondiente en los métodos `Convert` y `ConvertBack`.

Estas lecciones cubren los aspectos fundamentales encontrados y resueltos durante el proceso, sirviendo como una buena base para futuros desarrollos de plugins para AutoCAD.