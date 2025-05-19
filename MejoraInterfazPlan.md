# Plan de Mejora de Interfaz para BlockListerPlugin (Revisado con Lecciones Aprendidas)

El objetivo es rediseñar la interfaz de usuario del plugin para que se asemeje al estilo visual de la imagen de destino proporcionada, manteniendo la funcionalidad actual de listar los bloques del dibujo activo y sus cantidades. No se implementarán agrupaciones.

## 1. Actualizar el Modelo de Datos (`BlockInfo.cs`)
*   Se añadirá una nueva propiedad a la clase `BlockInfo` ([`BlockListerPlugin/Core/BlockInfo.cs`](BlockListerPlugin/Core/BlockInfo.cs)) para almacenar la imagen de vista previa del bloque. Esta propiedad será de tipo `System.Windows.Media.ImageSource?` (nullable para manejar casos donde no se pueda generar un icono, en línea con la Lección 6 sobre nulabilidad de [`lesson.md`](lesson.md)).
*   **Archivo a modificar:** [`BlockListerPlugin/Core/BlockInfo.cs`](BlockListerPlugin/Core/BlockInfo.cs)

## 2. Mejorar el Gestor de Bloques (`BlockManager.cs`)
*   El método `GetBlockCounts` en `BlockManager.cs` ([`BlockListerPlugin/Core/BlockManager.cs`](BlockListerPlugin/Core/BlockManager.cs)) se modificará para:
    *   Generar una vista previa (icono) para cada `BlockTableRecord` procesado. Esto se hará dentro de la transacción existente (Lección 3 de [`lesson.md`](lesson.md)).
    *   Poblar la nueva propiedad de imagen en el objeto `BlockInfo`.
    *   Se investigará la forma más eficiente de obtener esta vista previa usando la API de AutoCAD. Se considerará el impacto en el rendimiento y si se requieren optimizaciones o manejo especial si la generación de iconos es lenta, aunque la llamada se hace actualmente vía `Dispatcher.Invoke`.
*   **Archivo a modificar:** [`BlockListerPlugin/Core/BlockManager.cs`](BlockListerPlugin/Core/BlockManager.cs)

## 3. Ajustar el ViewModel (`BlockListerViewModel.cs`)
*   Se asegurará que la `ObservableCollection<BlockInfo>` en `BlockListerViewModel.cs` ([`BlockListerPlugin/UI/BlockListerViewModel.cs`](BlockListerPlugin/UI/BlockListerViewModel.cs)) maneje correctamente la nueva propiedad de imagen.
*   Las actualizaciones a la colección que contengan los nuevos datos de imagen seguirán siendo manejadas a través de `Dispatcher.Invoke` desde `BlockListerPalette.cs` ([`BlockListerPlugin/UI/BlockListerPalette.cs`](BlockListerPlugin/UI/BlockListerPalette.cs)) para cumplir con los requisitos de threading de WPF (Lecciones 8 y 10 de [`lesson.md`](lesson.md)).
*   **Archivo a modificar:** [`BlockListerPlugin/UI/BlockListerViewModel.cs`](BlockListerPlugin/UI/BlockListerViewModel.cs)

## 4. Rediseñar la Vista WPF (`BlockListerView.xaml`)
*   El `DataGrid` actual en `BlockListerView.xaml` ([`BlockListerPlugin/UI/BlockListerView.xaml`](BlockListerPlugin/UI/BlockListerView.xaml)) será reemplazado por un `ItemsControl` o `ListBox` con un `ItemTemplate` personalizado.
*   El `ItemTemplate` definirá la estructura para cada bloque:
    *   Un control `Image` para mostrar el icono del bloque.
    *   Un `TextBlock` para el nombre del bloque.
    *   Un `TextBlock` para la cantidad.
*   Se aplicarán estilos para la apariencia deseada (fondos oscuros, texto claro, etc.).
*   **Archivo a modificar:** [`BlockListerPlugin/UI/BlockListerView.xaml`](BlockListerPlugin/UI/BlockListerView.xaml)
*   **Archivo de code-behind (si es necesario):** [`BlockListerPlugin/UI/BlockListerView.xaml.cs`](BlockListerPlugin/UI/BlockListerView.xaml.cs)

## 5. Consideraciones Adicionales de `lesson.md` Durante la Implementación
*   **Depuración:** Se utilizará `Editor.WriteMessage()` si es necesario para rastrear la generación de iconos o el flujo de datos (Lección 10 de [`lesson.md`](lesson.md)).
*   **Ciclo de Desarrollo:** Se recordará cerrar AutoCAD completamente antes de compilar para evitar problemas de bloqueo de archivos (Lecciones 5 y 10 de [`lesson.md`](lesson.md)).
*   **Errores de Compilación:** Si surgen errores persistentes, se consultarán las estrategias de la Lección 9 de [`lesson.md`](lesson.md).

## Diagrama Conceptual del Flujo de Datos y Componentes:

```mermaid
graph TD
    subgraph AutoCAD
        A[Dibujo Activo (.dwg)]
        B[API de AutoCAD]
    end

    subgraph BlockListerPlugin
        subgraph Core
            C[BlockManager.cs]
            D[BlockInfo.cs <br>+ Name <br>+ Count <br>+ IconImageSource]
        end
        subgraph UI
            E[BlockListerViewModel.cs <br> ObservableCollection<BlockInfo>]
            F[BlockListerView.xaml <br> (ItemsControl/ListBox con ItemTemplate)]
            G[BlockListerPalette.cs]
        end
        H[Commands.cs]
    end

    A -- Acceso a Bloques --> B;
    B -- Info de Bloques y Vista Previa --> C#GetBlockCounts;
    C -- Crea Instancias de --> D;
    D -- Poblada en Colección --> E#Blocks;
    E -- Enlaza Datos a --> F;
    F -- Define Presentación Visual --> G#AddVisual;
    H -- Invoca --> G#Show;

    style D fill:#f9f,stroke:#333,stroke-width:2px;
    style F fill:#ccf,stroke:#333,stroke-width:2px;