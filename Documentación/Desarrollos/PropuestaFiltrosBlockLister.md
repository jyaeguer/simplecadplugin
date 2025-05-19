# Propuesta de Mejora de Interfaz: Sistema de Filtros Avanzado para BlockListerPlugin

## 1. Introducción

El objetivo de esta propuesta es detallar la incorporación de un sistema de filtros avanzado en la paleta `BlockListerPlugin` de AutoCAD. Esta mejora permitirá a los usuarios gestionar y analizar la lista de bloques de manera más eficiente, especialmente en dibujos con una gran cantidad de definiciones de bloques. La inspiración principal para la funcionalidad y la interacción del usuario proviene de las capacidades de filtrado de Microsoft Excel.

## 2. Análisis de la Situación Actual

Actualmente, el `BlockListerPlugin` muestra una lista de bloques en una paleta (`Autodesk.AutoCAD.Windows.PaletteSet`) utilizando un control `ListBox` de WPF con un `ItemTemplate` personalizado. Cada ítem de la lista muestra:
*   Un icono o vista previa del bloque (obtenido mediante `CMLContentSearchPreviews.GetBlockTRThumbnail()`).
*   El nombre del bloque.
*   La cantidad de instancias de dicho bloque en el dibujo activo.

La lista se actualiza en tiempo real en respuesta a cambios en el dibujo y cambios de documento, con optimizaciones de rendimiento como el control de carga (`_isLoading`) y un mecanismo de "debounce" (`DispatcherTimer`).

**Limitaciones Actuales:**
*   **Sin Ordenación:** La lista no ofrece opciones para ordenar los bloques (por ejemplo, alfabéticamente por nombre o numéricamente por cantidad).
*   **Sin Filtrado:** No es posible filtrar la lista para mostrar solo bloques que cumplan ciertos criterios (por ejemplo, bloques cuyo nombre contenga un texto específico o bloques con una cantidad de instancias dentro de un rango).
*   **Navegación Limitada:** En dibujos con muchos bloques, encontrar uno específico puede requerir un desplazamiento manual considerable.

## 3. Propuesta de Sistema de Filtros Avanzado

Proponemos integrar un sistema de filtros directamente en la paleta `BlockListerPlugin`, manteniendo el estilo visual oscuro y la integración con WPF.

### 3.1. Diseño de la Interfaz de Usuario (UI)

*   **Ubicación de los Controles de Filtro:**
    *   Se añadirá una **barra de herramientas de filtros** en la parte superior de la paleta, justo encima del `ListBox` actual que muestra los bloques.
    *   Esta barra contendrá botones desplegables para cada campo principal filtrable: "Nombre del Bloque" y "Cantidad".

*   **Apariencia Visual:**
    *   **Botones de Filtro:** Cada botón en la barra de herramientas será compacto y podría mostrar un icono representativo (ej. un pequeño embudo o un icono específico del campo) junto con el nombre del campo (o solo el icono si el espacio es limitado y se usan tooltips).
        *   Cuando un filtro esté activo para un campo, el botón correspondiente cambiará su apariencia (ej. un color de fondo sutilmente diferente, o el icono del embudo se mostrará "lleno") para indicar el estado de filtrado.
    *   **Menús Desplegables de Filtro (Pop-ups):**
        *   Al hacer clic en un botón de filtro, se mostrará un control `Popup` de WPF. Este pop-up contendrá las opciones de filtrado y ordenación específicas para ese campo, estilizadas para coincidir con el tema oscuro de la paleta.
        *   La apariencia se inspirará en los desplegables de filtro de Excel.

*   **Indicadores de Filtros Activos:**
    *   Además del cambio visual en los botones de filtro, se podría añadir una pequeña área de texto debajo de la barra de herramientas de filtros que resuma los filtros activos (ej. "Nombre contiene 'ABC', Cantidad > 10").

*   **Diagrama Conceptual de la UI:**

    ```mermaid
    graph TD
        subgraph Paleta BlockLister
            direction TB
            A[Título: LISTA DE BLOQUES DEL DIBUJO]
            B(Barra de Herramientas de Filtros)
            C[Lista de Bloques (ListBox Actualizado)]

            A --> B;
            B --> C;
        end

        subgraph Barra de Herramientas de Filtros
            direction LR
            B1[Botón Filtro: Nombre]
            B2[Botón Filtro: Cantidad]
        end

        B1 -- Clic --> P1[Pop-up Filtro Nombre];
        B2 -- Clic --> P2[Pop-up Filtro Cantidad];

        subgraph Pop-up Filtro Nombre
            direction TB
            O1[Ordenación: A-Z / Z-A]
            S1[Búsqueda: Campo de Texto]
            L1[Lista de Nombres (con Checkboxes)]
            App1[Botones: Aplicar / Limpiar / Cerrar]
        end

        subgraph Pop-up Filtro Cantidad
            direction TB
            O2[Ordenación: Ascendente / Descendente]
            NumF[Tipo Filtro: =, >, <, >=, <=, Entre]
            Val1[Campo(s) Valor Numérico]
            App2[Botones: Aplicar / Limpiar / Cerrar]
        end
    ```

### 3.2. Mecanismos de Interacción

*   **Activación de Filtros:**
    *   El usuario hace clic en uno de los botones de filtro ("Nombre" o "Cantidad") en la barra de herramientas.
    *   Esto abre el pop-up correspondiente con las opciones de filtro.

*   **Selección de Criterios:**
    *   **Dentro del Pop-up:**
        *   El usuario selecciona opciones de ordenación.
        *   Ingresa texto en el campo de búsqueda (para Nombre).
        *   Marca/desmarca ítems en la lista de checkboxes (para Nombre).
        *   Selecciona un operador de comparación e ingresa valores numéricos (para Cantidad).
    *   Cada pop-up tendrá un botón "Seleccionar todo/Deseleccionar todo" para las listas de checkboxes.

*   **Aplicación y Borrado de Filtros:**
    *   **Aplicación:** Un botón "Aplicar" dentro del pop-up aplicará los criterios seleccionados y cerrará el pop-up. Opcionalmente, para filtros simples como la búsqueda de texto, la aplicación podría ser instantánea a medida que el usuario escribe (con un pequeño retraso/debounce).
    *   **Borrado:** Un botón "Limpiar Filtro" dentro del pop-up eliminará los criterios de filtro para ese campo específico. Un botón global "Limpiar Todos los Filtros" podría ubicarse en la barra de herramientas principal.
    *   **Cierre:** Un botón "Cerrar" o hacer clic fuera del pop-up lo cerrará sin aplicar nuevos cambios (o manteniendo los últimos aplicados).

### 3.3. Tipos de Filtros Disponibles

*   **Por Nombre del Bloque (`BlockInfo.Name`):**
    *   **Ordenación:**
        *   Alfabética Ascendente (A-Z).
        *   Alfabética Descendente (Z-A).
    *   **Filtro de Texto (Búsqueda):**
        *   Un campo de texto donde el usuario puede escribir.
        *   Opciones de coincidencia (implícitas o seleccionables): "Contiene", "Empieza por", "Termina por", "Es igual a". Por defecto, "Contiene" es un buen punto de partida.
    *   **Filtro por Selección Múltiple:**
        *   Una lista de todos los nombres de bloques únicos actualmente en la colección base, cada uno con un checkbox.
        *   Opción "(Seleccionar todo)" / "(Deseleccionar todo)".
        *   Esta lista se actualizaría dinámicamente si la lista base de bloques cambia.

*   **Por Cantidad de Instancias (`BlockInfo.Count`):**
    *   **Ordenación:**
        *   Numérica Ascendente.
        *   Numérica Descendente.
    *   **Filtro Numérico:**
        *   Permitir al usuario especificar condiciones como:
            *   Igual a (=)
            *   No igual a (!=)
            *   Mayor que (>)
            *   Menor que (<)
            *   Mayor o igual que (>=)
            *   Menor o igual que (<=)
            *   Entre (requiere dos campos de valor)
        *   Uno o dos campos de entrada numérica para los valores.

### 3.4. Integración Técnica

La implementación se centrará en el patrón MVVM ya utilizado en el plugin.

*   **`BlockListerViewModel.cs`:**
    *   Mantener la `ObservableCollection<BlockInfo> Blocks` actual que contiene todos los bloques (la colección "maestra").
    *   Introducir una `ICollectionView` (por ejemplo, `ListCollectionView`) que envuelva a `Blocks`. Esta `ICollectionView` será la fuente de datos para el `ListBox` en la vista.
        *   `FilteredAndSortedBlocks = CollectionViewSource.GetDefaultView(Blocks);`
    *   **Propiedades para Criterios de Filtro:**
        *   Para Nombre:
            *   `string NameSearchText { get; set; }`
            *   `SortDirection NameSortDirection { get; set; }`
            *   `ObservableCollection<SelectableItemViewModel<string>> AvailableBlockNames { get; }` (para la lista de checkboxes, donde `SelectableItemViewModel` incluye `IsSelected` y el valor).
        *   Para Cantidad:
            *   `NumericFilterCondition QuantityFilterCondition { get; set; }` (enum para =, >, <, etc.)
            *   `double? QuantityFilterValue1 { get; set; }`
            *   `double? QuantityFilterValue2 { get; set; }` (para el filtro "Entre")
            *   `SortDirection QuantitySortDirection { get; set; }`
    *   **Lógica de Filtrado y Ordenación:**
        *   Implementar el método `FilterPredicate(object item)` para la propiedad `FilteredAndSortedBlocks.Filter`. Este método evaluará un `BlockInfo` contra todos los criterios de filtro activos.
        *   Configurar `FilteredAndSortedBlocks.SortDescriptions` basándose en las propiedades de `SortDirection`.
        *   Cuando cambie cualquier criterio de filtro o la ordenación, llamar a `FilteredAndSortedBlocks.Refresh()`.
    *   **Comandos:**
        *   Comandos para abrir los pop-ups de filtro para Nombre y Cantidad.
        *   Comandos dentro de los pop-ups para "Aplicar", "Limpiar Filtro".
    *   La actualización de `Blocks` (cuando `LoadBlocks()` es llamado) debería hacer que `ICollectionView` se actualice automáticamente si está bien configurada, o se podría forzar un `Refresh()` después de `LoadBlocks()`.

*   **`BlockListerView.xaml`:**
    *   Añadir la barra de herramientas de filtros con `Button`s (o `ToggleButton`s) para cada campo filtrable.
    *   Diseñar los controles `Popup` para cada filtro, conteniendo:
        *   Para Nombre: `RadioButton`s para ordenación, `TextBox` para búsqueda, `ItemsControl` con `CheckBox`es para selección múltiple.
        *   Para Cantidad: `RadioButton`s para ordenación, `ComboBox` para el tipo de condición numérica, `TextBox`es para los valores.
    *   Enlazar todos estos controles de UI a las propiedades y comandos correspondientes en `BlockListerViewModel`.
    *   El `ListBox` principal se enlazará a `FilteredAndSortedBlocks`.

*   **`BlockManager.cs`:**
    *   Inicialmente, no se requerirían cambios. `BlockManager` seguiría siendo responsable de obtener la lista completa de bloques. El filtrado y la ordenación se manejarían en el ViewModel sobre esta lista completa.
    *   Si se identifican problemas de rendimiento con listas extremadamente grandes, se podría considerar pasar algunos criterios de filtro básicos a `GetBlockCounts()` para reducir el tamaño de la colección inicial devuelta al ViewModel.

*   **Impacto en la Lógica de Actualización en Tiempo Real:**
    *   La lógica existente en `BlockListerPalette.cs` para `RefreshBlockList()`, incluyendo `_isLoading` y el `_debounceTimer`, seguirá siendo crucial para actualizar la colección `Blocks` en el ViewModel.
    *   Una vez que `Blocks` se actualiza (por ejemplo, dentro de `viewModel.LoadBlocks()`), la `ICollectionView` (`FilteredAndSortedBlocks`) deberá reflejar estos cambios, aplicando los filtros y la ordenación actuales a la nueva lista. Esto generalmente ocurre automáticamente, pero podría necesitar una llamada explícita a `FilteredAndSortedBlocks.Refresh()` si la actualización de la colección subyacente no lo desencadena adecuadamente en todos los escenarios.

## 4. Beneficios Esperados

*   **Mejora Significativa de la Usabilidad:** Los usuarios podrán encontrar y analizar bloques específicos mucho más rápidamente.
*   **Mayor Eficiencia:** Especialmente útil en dibujos complejos con cientos o miles de bloques.
*   **Funcionalidad Profesional:** Alinea el plugin con las expectativas de herramientas de gestión de datos modernas.
*   **Personalización de la Vista:** Los usuarios pueden adaptar la visualización de la lista de bloques a sus necesidades momentáneas.

## 5. Próximos Pasos

1.  **Revisión y Aprobación:** (Este paso se considera completado con su confirmación).
2.  **Plan de Implementación Detallado:** Una vez aprobada, se puede crear un plan de tareas más granular para el desarrollo.
3.  **Desarrollo e Iteración:** Implementar la funcionalidad, preferiblemente en fases (ej. primero ordenación, luego filtros de texto, luego filtros numéricos y de selección).
4.  **Pruebas:** Probar exhaustivamente con diversos escenarios de dibujos y datos.

Esta propuesta busca transformar el `BlockListerPlugin` en una herramienta aún más poderosa y fácil de usar para los profesionales de AutoCAD.