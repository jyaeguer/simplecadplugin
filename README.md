# BlockListerPlugin para AutoCAD

## Descripción General

`BlockListerPlugin` es un plugin para AutoCAD (desarrollado y probado con AutoCAD 2026 y .NET 8) que proporciona una paleta acoplable para listar en tiempo real los bloques definidos por el usuario en el dibujo activo. La paleta muestra el icono, el nombre y la cantidad de instancias de cada bloque.

Esta herramienta está diseñada para ayudar a los usuarios de AutoCAD a obtener una visión rápida y organizada de los bloques utilizados en sus dibujos, facilitando la gestión y el análisis de los componentes del diseño.

## Características Principales

*   **Listado en Tiempo Real:** La lista de bloques se actualiza automáticamente a medida que se realizan cambios en el dibujo (añadir, borrar, modificar bloques o sus instancias) o cuando se cambia a un nuevo dibujo.
*   **Visualización Detallada:**
    *   Icono/Vista previa del bloque.
    *   Nombre del bloque.
    *   Cantidad de instancias del bloque en el dibujo.
*   **Interfaz de Usuario WPF Acoplable:** La paleta se integra de forma no modal en el entorno de AutoCAD, permitiendo al usuario trabajar en el dibujo mientras la lista de bloques está visible.
*   **Sistema Avanzado de Filtros y Ordenación:**
    *   **Filtrar por Nombre:**
        *   Búsqueda textual (contiene, empieza por, etc.).
        *   Selección múltiple de nombres de bloque específicos.
    *   **Filtrar por Cantidad:**
        *   Condiciones numéricas (igual a, mayor que, menor que, entre, etc.).
    *   **Ordenar:**
        *   Por nombre (ascendente/descendente).
        *   Por cantidad (ascendente/descendente).
*   **Optimización de Rendimiento:** Incluye mecanismos de "debounce" y control de carga para asegurar una buena responsividad incluso con dibujos grandes o durante operaciones que generan múltiples eventos.

## Tecnologías Utilizadas

*   **.NET 8.0** (específicamente `net8.0-windows` para la UI)
*   **C#**
*   **WPF (Windows Presentation Foundation)** para la interfaz de usuario de la paleta.
*   **API .NET de AutoCAD** para la interacción con el entorno de AutoCAD.
*   **MVVM (Model-View-ViewModel)** como patrón de diseño para la UI.

## Estructura del Proyecto

El código fuente del plugin se encuentra en la carpeta `BlockListerPlugin/` y está organizado de la siguiente manera:

*   **`BlockListerPlugin.csproj`**: Archivo de proyecto .NET.
*   **`Commands.cs`**: Define el comando de AutoCAD para mostrar la paleta (`ShowBlockLister`).
*   **`Core/`**: Contiene la lógica de negocio principal.
    *   `BlockInfo.cs`: Modelo de datos para un bloque.
    *   `BlockManager.cs`: Lógica para obtener y contar bloques.
*   **`UI/`**: Contiene los componentes de la interfaz de usuario (WPF).
    *   `BlockListerPalette.cs`: Gestiona la `PaletteSet` de AutoCAD.
    *   `BlockListerView.xaml` / `BlockListerView.xaml.cs`: El `UserControl` WPF que define la apariencia y el code-behind de la paleta.
    *   `BlockListerViewModel.cs`: El ViewModel que maneja la lógica de presentación y los datos para la vista, incluyendo la funcionalidad de filtros y ordenación.
    *   `ValueConverters.cs`: Contiene los `IValueConverter`s y `MarkupExtension`s utilizados en los enlaces XAML.
*   **`.vscode/`**: Configuraciones para Visual Studio Code (`tasks.json`, `launch.json`).

## Compilación y Carga

1.  **Requisitos:**
    *   .NET 8 SDK.
    *   AutoCAD 2026 (o la versión para la que se haya configurado `AutoCADBasePath` en el `.csproj`).
2.  **Compilación:**
    *   Abrir una terminal en la raíz del proyecto (`c:\APPS\.netautocad\hi\`).
    *   Ejecutar: `dotnet build BlockListerPlugin/BlockListerPlugin.csproj`
    *   Asegurarse de que AutoCAD esté cerrado durante la compilación para evitar errores de bloqueo de archivos DLL.
3.  **Carga en AutoCAD:**
    *   Abrir AutoCAD.
    *   Ejecutar el comando `NETLOAD`.
    *   Navegar a `BlockListerPlugin/bin/Debug/net8.0-windows/` (o la ruta de salida correspondiente) y seleccionar `BlockListerPlugin.dll`.
    *   Asegurarse de que la carpeta de la DLL esté en las `TRUSTEDPATHS` de AutoCAD si `SECURELOAD` está activado.
4.  **Ejecución:**
    *   Escribir el comando `ShowBlockLister` en la línea de comandos de AutoCAD para mostrar la paleta.

## Documentación Adicional

*   **Contexto del Proyecto:** `Documentación/Contexto/BlockListerPluginContext.md`
*   **Lecciones Aprendidas:** `Documentación/Lecciones Aprendidas/lesson.md`
*   **Propuesta de Filtros:** `Documentación/Desarrollos/PropuestaFiltrosBlockLister.md`
*   **Guía Técnica API AutoCAD .NET:** `Documentación/Guía Técnica/guia_tecnica_autocad_net_api.md`

---
Este README proporciona una visión general del plugin BlockLister. Para detalles más técnicos sobre la implementación y el desarrollo, consultar los documentos en la carpeta `Documentación`.