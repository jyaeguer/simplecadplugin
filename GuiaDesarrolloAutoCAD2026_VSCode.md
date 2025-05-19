# Guía Exhaustiva: Desarrollo de Plugins para AutoCAD 2026 con .NET 8 y VS Code

## 1. Introducción

**Propósito:**
Esta guía proporciona un recorrido paso a paso para configurar un entorno de desarrollo completo utilizando Visual Studio Code (VS Code) con el objetivo de crear plugins para AutoCAD 2026 mediante su API .NET, específicamente con .NET 8.0.

**Audiencia:**
Está dirigida a desarrolladores que ya tienen familiaridad con Visual Studio Code pero que podrían ser nuevos en el desarrollo de extensiones para AutoCAD. Se asume un conocimiento básico de C#.

**Tecnologías Clave:**
*   AutoCAD 2026
*   .NET 8.0
*   C#
*   Visual Studio Code (VS Code)
*   ObjectARX SDK para AutoCAD 2026 (que incluye los ensamblados .NET)

---

## 2. Prerrequisitos de Software e Instalación

Antes de comenzar, asegúrate de tener instalado el siguiente software:

*   **AutoCAD 2026:**
    *   Debe estar instalado y funcionando correctamente en tu sistema.
*   **Microsoft Visual Studio 2022 (v17.14.0 o superior):**
    *   Aunque usaremos VS Code para la codificación principal, Visual Studio 2022 es necesario para el SDK de .NET 8 y las herramientas de compilación C++ que el SDK de ObjectARX 2026 podría requerir indirectamente o para la instalación de ciertos componentes de .NET.
    *   Durante la instalación de Visual Studio 2022, asegúrate de incluir las siguientes cargas de trabajo:
        *   ".NET desktop development"
        *   "Desktop development with C++" (recomendado por la documentación de ObjectARX)
*   **.NET 8 SDK:**
    *   AutoCAD 2026 requiere **.NET 8.0** para el desarrollo de plugins.
    *   Verifica tu versión instalada abriendo una terminal y ejecutando: `dotnet --version`.
    *   Si tienes una versión más reciente del SDK de .NET instalada (ej. .NET 9.0), esto generalmente no es un problema, ya que puedes seguir compilando para .NET 8.0. Es crucial asegurarse de que el **targeting pack de .NET 8.0** esté instalado. Esto se puede verificar y gestionar a través del Visual Studio Installer (modificando tu instalación de Visual Studio 2022 y asegurándote de que ".NET 8.0 Runtime" y ".NET 8.0 Targeting Pack" estén seleccionados bajo "Componentes individuales" o como parte de la carga de trabajo de desarrollo de escritorio de .NET).
    *   Si necesitas instalarlo, descárgalo desde [https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0).
*   **Visual Studio Code (VS Code):**
    *   Descarga e instala la última versión desde [https://code.visualstudio.com/](https://code.visualstudio.com/).
*   **ObjectARX 2026 SDK (incluye ensamblados .NET de AutoCAD):**
    *   Este SDK contiene las bibliotecas .NET cruciales (`AcMgd.dll`, `AcDbMgd.dll`, `AcCoreMgd.dll`) necesarias para interactuar con AutoCAD.
    *   Descárgalo desde el sitio oficial de Autodesk, generalmente a través de Autodesk Platform Services (APS) o Autodesk Developer Network (ADN). Un punto de partida es: [https://aps.autodesk.com/developer/overview/objectarx-autocad-sdk](https://aps.autodesk.com/developer/overview/objectarx-autocad-sdk).
    *   Es probable que necesites una cuenta de Autodesk para la descarga.
    *   Durante la instalación del SDK, toma nota de la ubicación donde se instalan los ensamblados .NET. A menudo se encuentran en una subcarpeta `inc` dentro del directorio de instalación del SDK, o directamente en el directorio de instalación de AutoCAD 2026 (ej. `C:\Program Files\Autodesk\AutoCAD 2026\`).

---

## 3. Configuración de Visual Studio Code

Optimiza tu VS Code para el desarrollo en C# y .NET con las siguientes extensiones:

*   **C# (ms-dotnettools.csharp):**
    *   Proporciona soporte enriquecido para C#, incluyendo IntelliSense, depuración, y más. Es esencial.
*   **C# Dev Kit (ms-dotnettools.csdevkit):** (Opcional, pero recomendado)
    *   Extiende las capacidades de la extensión C# con una gestión de soluciones y proyectos mejorada, un explorador de pruebas, etc.
*   **(Opcional) NuGet Gallery (NuGet):**
    *   Si planeas utilizar paquetes NuGet adicionales en tu proyecto.
*   **(Opcional) EditorConfig for VS Code (editorconfig.editorconfig):**
    *   Ayuda a mantener la consistencia del estilo de código en diferentes editores y IDEs.
*   **(Opcional) XML Tools (DotJoshJohnson.xml):**
    *   Útil para editar archivos de proyecto `.csproj` y otros archivos XML.

Puedes instalar estas extensiones desde la pestaña "Extensions" (Ctrl+Shift+X) en VS Code.

---

## 4. Creación del Proyecto de Plugin (Biblioteca de Clases .NET)

Vamos a crear un nuevo proyecto de biblioteca de clases que será nuestro plugin.

1.  **Abrir una Terminal en VS Code:**
    *   Puedes usar la terminal integrada de VS Code (`View > Terminal` o `Ctrl+\``).
2.  **Crear y Navegar a la Carpeta del Proyecto:**
    ```bash
    mkdir MiPrimerPluginAutoCAD
    cd MiPrimerPluginAutoCAD
    ```
3.  **Crear el Proyecto de Biblioteca de Clases .NET:**
    *   Ejecuta el siguiente comando. El flag `-f net8.0` es crucial para asegurar la compatibilidad con AutoCAD 2026.
    ```bash
    dotnet new classlib -f net8.0 -n MiPluginAutoCAD
    ```
    Esto creará una nueva solución y un proyecto llamado `MiPluginAutoCAD` que tiene como destino .NET 8.0.

4.  **Estructura Inicial del Proyecto:**
    Deberías ver una estructura de archivos similar a esta:
    ```
    MiPrimerPluginAutoCAD/
    ├── MiPluginAutoCAD/
    │   ├── MiPluginAutoCAD.csproj
    │   ├── Class1.cs
    │   └── obj/
    └── MiPluginAutoCAD.sln (si usas C# Dev Kit o creas una solución explícitamente)
    ```
    (Nota: `dotnet new classlib` por sí solo no crea un archivo `.sln` a menos que se especifique. Si usas la extensión C# Dev Kit, puede que te gestione esto de forma más integrada).

5.  **Referenciar las DLLs de AutoCAD en `MiPluginAutoCAD.csproj`:**
    *   Abre el archivo `MiPluginAutoCAD/MiPluginAutoCAD.csproj`.
    *   Modifícalo para incluir las referencias a las DLLs de AutoCAD y establecer la plataforma de destino.

    ```xml
    <Project Sdk="Microsoft.NET.Sdk">

      <PropertyGroup>
        <TargetFramework>net8.0</TargetFramework> 
        <!-- Si vas a usar UI (WinForms/WPF), cambia a: <TargetFramework>net8.0-windows</TargetFramework> -->
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
        <PlatformTarget>x64</PlatformTarget> <!-- MUY IMPORTANTE: AutoCAD es una aplicación de 64 bits -->
        
        <!-- Define la ruta base de AutoCAD 2026. AJUSTA ESTA RUTA SEGÚN TU INSTALACIÓN. -->
        <AutoCADBasePath>C:\Program Files\Autodesk\AutoCAD 2026\</AutoCADBasePath>
        <!-- Alternativamente, si las DLLs están en la carpeta del SDK de ObjectARX: -->
        <!-- <ObjectARXSDKPath>C:\Ruta\Al\SDK\ObjectARX_for_AutoCAD_2026_Win_64bit_dlm\inc\</ObjectARXSDKPath> -->
      </PropertyGroup>

      <ItemGroup>
        <!-- Referencias a los ensamblados .NET de AutoCAD -->
        <!-- Asegúrate de que la ruta (HintPath) sea correcta para tu sistema. -->
        <Reference Include="AcMgd">
          <HintPath>$(AutoCADBasePath)AcMgd.dll</HintPath>
          <Private>false</Private> <!-- No copiar estas DLLs a la carpeta de salida del plugin -->
        </Reference>
        <Reference Include="AcDbMgd">
          <HintPath>$(AutoCADBasePath)AcDbMgd.dll</HintPath>
          <Private>false</Private>
        </Reference>
        <Reference Include="AcCoreMgd">
          <HintPath>$(AutoCADBasePath)AcCoreMgd.dll</HintPath>
          <Private>false</Private>
        </Reference>
        
        <!-- Si usas Windows Forms para UI, descomenta y asegúrate que TargetFramework es net8.0-windows -->
        <!-- <FrameworkReference Include="Microsoft.WindowsDesktop.App.WindowsForms" Condition="'$(TargetFramework)' == 'net8.0-windows'" /> -->
        
        <!-- Si usas WPF para UI, descomenta y asegúrate que TargetFramework es net8.0-windows -->
        <!-- <FrameworkReference Include="Microsoft.WindowsDesktop.App.WPF" Condition="'$(TargetFramework)' == 'net8.0-windows'" /> -->
      </ItemGroup>

      <!-- Si usas WinForms o WPF, añade esto para habilitar sus características específicas -->
      <!-- <PropertyGroup Condition="'$(TargetFramework)' == 'net8.0-windows'"> -->
      <!--   <UseWindowsForms>true</UseWindowsForms> --> <!-- Habilita si usas WinForms -->
      <!--   <UseWPF>true</UseWPF> --> <!-- Habilita si usas WPF -->
      <!-- </PropertyGroup> -->

    </Project>
    ```

    **Notas Importantes sobre `.csproj`:**
    *   **`<TargetFramework>`:** Debe ser `net8.0`. Si planeas usar Windows Forms o WPF para la interfaz de usuario, cámbialo a `net8.0-windows` y descomenta las líneas correspondientes para `UseWindowsForms` o `UseWPF`.
    *   **`<PlatformTarget>`:** Debe ser `x64`. AutoCAD es una aplicación de 64 bits y tu plugin debe compilarse para esta arquitectura.
    *   **`<AutoCADBasePath>`:** **DEBES AJUSTAR ESTA RUTA** para que apunte al directorio de instalación de AutoCAD 2026 en tu máquina, o a la ubicación de las DLLs del SDK.
    *   **`<Private>false</Private>`:** Esto es crucial. Indica a MSBuild que no copie estas DLLs de AutoCAD a la carpeta de salida de tu plugin. AutoCAD ya las tiene cargadas en su propio directorio. Copiarlas podría causar conflictos de versiones y errores.

---

## 5. Escribir un Comando Básico de AutoCAD

Ahora, vamos a escribir un comando simple que se pueda ejecutar dentro de AutoCAD.

1.  **Renombrar `Class1.cs`:**
    *   En el explorador de archivos de VS Code, renombra `MiPluginAutoCAD/Class1.cs` a `MisComandos.cs`.
2.  **Código de Ejemplo para `MisComandos.cs`:**
    Reemplaza el contenido de `MisComandos.cs` con el siguiente código:

    ```csharp
    // Necesario para los atributos de AutoCAD
    using Autodesk.AutoCAD.Runtime;
    // Necesario para interactuar con la aplicación, documentos, editor
    using Autodesk.AutoCAD.ApplicationServices;
    // Necesario para la base de datos, entidades (líneas, círculos, etc.)
    using Autodesk.AutoCAD.DatabaseServices;
    // Necesario para la entrada del editor (prompts, selecciones)
    using Autodesk.AutoCAD.EditorInput;
    // Necesario para puntos 3D, vectores, etc.
    using Autodesk.AutoCAD.Geometry;

    // Este atributo es crucial. Le dice a AutoCAD que esta clase contiene métodos de comando.
    [assembly: CommandClass(typeof(MiPluginAutoCAD.MisComandos))]

    // Opcional: Si quieres ejecutar código cuando tu plugin se carga/descarga.
    // [assembly: ExtensionApplication(typeof(MiPluginAutoCAD.MiAplicacion))]

    namespace MiPluginAutoCAD
    {
        /*
        // Clase opcional para manejar eventos de carga/descarga del plugin
        public class MiAplicacion : IExtensionApplication
        {
            public void Initialize()
            {
                Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nMiPluginAutoCAD cargado!\n");
                // Aquí puedes añadir inicializaciones, como cargar menús personalizados, etc.
            }

            public void Terminate()
            {
                // Código de limpieza al descargar el plugin
            }
        }
        */

        public class MisComandos
        {
            // Este atributo define un nuevo comando en AutoCAD llamado "HOLAUNIVERSO"
            [CommandMethod("HOLAUNIVERSO")]
            public void HolaUniversoComando() // El nombre del método puede ser cualquiera
            {
                Document doc = Application.DocumentManager.MdiActiveDocument;
                Editor ed = doc?.Editor;

                if (doc == null || ed == null)
                {
                    Application.ShowAlertDialog("No hay un documento activo o el editor no está disponible.");
                    return;
                }

                ed.WriteMessage("\n¡Hola Universo desde VS Code y .NET 8 en AutoCAD 2026!\n");

                // Ejemplo: Dibujar una línea simple
                Database db = doc.Database; // Obtener la base de datos del documento actual

                // Todas las operaciones de modificación de la base de datos DEBEN estar en una transacción
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    try
                    {
                        // Obtener la tabla de bloques para acceder al espacio modelo
                        BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                        // Obtener el registro del espacio modelo para escritura
                        BlockTableRecord btrModelSpace = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                        // Crear una nueva línea
                        Point3d startPoint = new Point3d(0, 0, 0);
                        Point3d endPoint = new Point3d(100, 100, 0);
                        Line line = new Line(startPoint, endPoint);

                        // Añadir la nueva línea al espacio modelo
                        btrModelSpace.AppendEntity(line);
                        // Informar a la transacción sobre el nuevo objeto
                        tr.AddNewlyCreatedDBObject(line, true);

                        // Confirmar los cambios en la base de datos
                        tr.Commit();

                        ed.WriteMessage($"Línea creada desde ({startPoint.X},{startPoint.Y}) hasta ({endPoint.X},{endPoint.Y}).\n");
                    }
                    catch (System.Exception ex)
                    {
                        ed.WriteMessage($"\nError al crear la línea: {ex.Message}\n");
                        // Si hay un error, abortar la transacción para deshacer cambios parciales
                        tr.Abort();
                    }
                }
            }

            [CommandMethod("OTROCOMANDO")]
            public void OtroComandoEjemplo()
            {
                Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nEste es otro comando de ejemplo.\n");
            }
        }
    }
    ```

    **Explicación del Código:**
    *   **`using Autodesk.AutoCAD...`**: Importa los namespaces necesarios de la API de AutoCAD.
    *   **`[assembly: CommandClass(typeof(MiPluginAutoCAD.MisComandos))]`**: Este atributo a nivel de ensamblado es vital. Registra la clase `MisComandos` para que AutoCAD busque métodos de comando en ella.
    *   **`[CommandMethod("HOLAUNIVERSO")]`**: Este atributo marca el método `HolaUniversoComando` como un comando que se puede invocar en AutoCAD escribiendo `HOLAUNIVERSO` en la línea de comandos.
    *   **`Application.DocumentManager.MdiActiveDocument`**: Obtiene el documento activo.
    *   **`doc.Editor`**: Obtiene el objeto Editor para interactuar con el usuario (escribir mensajes, solicitar entradas).
    *   **`Database` y `Transaction`**: El acceso a la base de datos de dibujo (para crear, modificar o leer entidades) debe realizarse dentro de una transacción. El bloque `using` asegura que la transacción se cierre y se disponga correctamente. `tr.Commit()` guarda los cambios, `tr.Abort()` los descarta.
    *   **`BlockTable` y `BlockTableRecord`**: Se utilizan para acceder a diferentes partes del dibujo, como el Espacio Modelo (`BlockTableRecord.ModelSpace`), donde se dibujan las entidades.
    *   **`Line`**: Un ejemplo de una entidad de AutoCAD.
    *   **`btrModelSpace.AppendEntity(line)` y `tr.AddNewlyCreatedDBObject(line, true)`**: Añaden la entidad al espacio modelo y la registran en la transacción.

---

## 6. Creación de Interfaces de Usuario (UI) para Plugins

Los plugins a menudo requieren interfaces gráficas para interactuar con el usuario. Las opciones más comunes en .NET para AutoCAD son Windows Forms (WinForms) y Windows Presentation Foundation (WPF).

**Importante:** Para usar WinForms o WPF, debes modificar tu archivo `.csproj`:
1.  Cambia `<TargetFramework>net8.0</TargetFramework>` a `<TargetFramework>net8.0-windows</TargetFramework>`.
2.  Añade `<UseWindowsForms>true</UseWindowsForms>` si usas WinForms, o `<UseWPF>true</UseWPF>` si usas WPF, dentro del bloque `<PropertyGroup>`.

```xml
<!-- Ejemplo de .csproj para UI -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0-windows</TargetFramework> <!-- Clave para UI -->
    <UseWindowsForms>true</UseWindowsForms> <!-- Habilitar para WinForms -->
    <!-- <UseWPF>true</UseWPF> --> <!-- Habilitar para WPF -->
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <PlatformTarget>x64</PlatformTarget>
    <AutoCADBasePath>C:\Program Files\Autodesk\AutoCAD 2026\</AutoCADBasePath>
  </PropertyGroup>
  <!-- ... Referencias a AcMgd, AcDbMgd, AcCoreMgd ... -->
</Project>
```

### 6.1. Usando Windows Forms (WinForms)

WinForms es una tecnología madura y más sencilla para crear interfaces de usuario tradicionales.

*   **Crear un Formulario Simple:**
    VS Code no tiene un diseñador visual de WinForms como Visual Studio. Generalmente, se crea el archivo `.cs` para el formulario y, si es necesario, el archivo `.Designer.cs` se gestiona manualmente o se copia/adapta de un proyecto creado en Visual Studio.

    *   Crea un nuevo archivo, por ejemplo, `MiFormularioWinForms.cs`:
        ```csharp
        using System.Windows.Forms;

        namespace MiPluginAutoCAD
        {
            public partial class MiFormularioWinForms : Form
            {
                private Button btnOk;
                private TextBox txtEntrada;
                private Label lblMensaje;

                public string ValorIngresado { get; private set; }

                public MiFormularioWinForms()
                {
                    InitializeComponent();
                }

                private void InitializeComponent()
                {
                    this.btnOk = new Button();
                    this.txtEntrada = new TextBox();
                    this.lblMensaje = new Label();
                    this.SuspendLayout();

                    // lblMensaje
                    this.lblMensaje.AutoSize = true;
                    this.lblMensaje.Location = new System.Drawing.Point(12, 15);
                    this.lblMensaje.Name = "lblMensaje";
                    this.lblMensaje.Size = new System.Drawing.Size(100, 13);
                    this.lblMensaje.Text = "Ingrese un valor:";

                    // txtEntrada
                    this.txtEntrada.Location = new System.Drawing.Point(118, 12);
                    this.txtEntrada.Name = "txtEntrada";
                    this.txtEntrada.Size = new System.Drawing.Size(154, 20);

                    // btnOk
                    this.btnOk.Location = new System.Drawing.Point(197, 50);
                    this.btnOk.Name = "btnOk";
                    this.btnOk.Size = new System.Drawing.Size(75, 23);
                    this.btnOk.Text = "Aceptar";
                    this.btnOk.UseVisualStyleBackColor = true;
                    this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);

                    // MiFormularioWinForms
                    this.AcceptButton = this.btnOk;
                    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                    this.AutoScaleMode = AutoScaleMode.Font;
                    this.ClientSize = new System.Drawing.Size(284, 85);
                    this.Controls.Add(this.txtEntrada);
                    this.Controls.Add(this.lblMensaje);
                    this.Controls.Add(this.btnOk);
                    this.FormBorderStyle = FormBorderStyle.FixedDialog;
                    this.MaximizeBox = false;
                    this.MinimizeBox = false;
                    this.Name = "MiFormularioWinForms";
                    this.StartPosition = FormStartPosition.CenterParent; // O CenterScreen
                    this.Text = "Mi Formulario";
                    this.ResumeLayout(false);
                    this.PerformLayout();
                }

                private void BtnOk_Click(object sender, System.EventArgs e)
                {
                    this.ValorIngresado = this.txtEntrada.Text;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
        ```

*   **Mostrar el Formulario desde un Comando de AutoCAD:**
    Añade este método a tu clase `MisComandos.cs`:
    ```csharp
    [CommandMethod("MOSTRARFORMULARIO")]
    public void MostrarFormularioCmd()
    {
        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        MiFormularioWinForms miForm = new MiFormularioWinForms();

        // Usar Application.ShowModalDialog para la correcta gestión del foco en AutoCAD
        // y para asegurar que el formulario se comporte como un diálogo modal.
        DialogResult result = Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(miForm);

        if (result == System.Windows.Forms.DialogResult.OK)
        {
            ed.WriteMessage($"\nValor ingresado en el formulario: {miForm.ValorIngresado}\n");
        }
        else
        {
            ed.WriteMessage("\nOperación cancelada por el usuario.\n");
        }
    }
    ```

### 6.2. Usando Windows Presentation Foundation (WPF)

WPF es una tecnología más moderna y flexible para UIs, utilizando XAML para la definición declarativa de la interfaz.

*   **Crear una Ventana WPF Simple:**
    *   Crea un nuevo archivo XAML, por ejemplo, `MiVentanaWPF.xaml`:
        ```xml
        <Window x:Class="MiPluginAutoCAD.MiVentanaWPF"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                Title="Mi Ventana WPF" Height="150" Width="300"
                WindowStartupLocation="CenterScreen" ResizeMode="NoResize">
            <Grid Margin="10">
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                </Grid.RowDefinitions>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="Auto"/>
                    <ColumnDefinition Width="*"/>
                </Grid.ColumnDefinitions>

                <Label Content="Ingrese un valor:" Grid.Row="0" Grid.Column="0" VerticalAlignment="Center"/>
                <TextBox x:Name="txtEntradaWPF" Grid.Row="0" Grid.Column="1" Margin="5,0,0,0" VerticalAlignment="Center"/>

                <Button Content="Aceptar" Grid.Row="2" Grid.Column="1" HorizontalAlignment="Right" Width="75" Click="BtnAceptar_Click"/>
            </Grid>
        </Window>
        ```
    *   Crea el archivo code-behind `MiVentanaWPF.xaml.cs`:
        ```csharp
        using System.Windows;

        namespace MiPluginAutoCAD
        {
            public partial class MiVentanaWPF : Window
            {
                public string ValorIngresadoWPF { get; private set; }

                public MiVentanaWPF()
                {
                    InitializeComponent();
                }

                private void BtnAceptar_Click(object sender, RoutedEventArgs e)
                {
                    this.ValorIngresadoWPF = this.txtEntradaWPF.Text;
                    this.DialogResult = true; // Para ventanas modales
                    this.Close();
                }
            }
        }
        ```

*   **Mostrar la Ventana WPF desde un Comando de AutoCAD:**
    Añade este método a tu clase `MisComandos.cs`:
    ```csharp
    [CommandMethod("MOSTRARVENTANAWPF")]
    public void MostrarVentanaWpfCmd()
    {
        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        MiVentanaWPF miVentana = new MiVentanaWPF();

        // Usar Application.ShowModalWindow para WPF.
        // Esto maneja correctamente la propiedad de la ventana y la modalidad.
        bool? result = Autodesk.AutoCAD.ApplicationServices.Application.ShowModalWindow(miVentana);

        if (result == true)
        {
            ed.WriteMessage($"\nValor ingresado en la ventana WPF: {miVentana.ValorIngresadoWPF}\n");
        }
        else
        {
            ed.WriteMessage("\nOperación cancelada por el usuario (WPF).\n");
        }
    }
    ```

### 6.3. Paletas de AutoCAD (UI No Modal con `PaletteSet`)

Para interfaces no modales que pueden permanecer abiertas mientras el usuario trabaja en AutoCAD, se utilizan las `PaletteSet`.
*   Son más complejas de implementar que los diálogos modales.
*   Permiten alojar controles WinForms o WPF.
*   Consulta la documentación oficial de ObjectARX y los ejemplos del SDK para una guía detallada sobre `Autodesk.AutoCAD.Windows.PaletteSet`.

### 6.4. Consideraciones Importantes para UI en AutoCAD

*   **Modalidad:** `Application.ShowModalDialog()` (WinForms) y `Application.ShowModalWindow()` (WPF) son esenciales para que los diálogos se comporten correctamente en el entorno de AutoCAD.
*   **Threading:** Las interacciones con la API de AutoCAD deben ocurrir en el hilo principal de AutoCAD. Si tu UI realiza operaciones en segundo plano que necesitan actualizar la base de datos de AutoCAD, debes usar mecanismos para ejecutar ese código en el hilo principal (ej. `Application.DocumentManager.MdiActiveDocument.Database.ExecuteInMainThread()` o `SynchronizationContext`). Para una guía introductoria, mantén las interacciones con la API de AutoCAD directas desde los manejadores de eventos de la UI que ya están en el hilo principal o desde el comando que muestra la UI.
*   **Limpieza de Recursos:** Asegúrate de que tus formularios y ventanas se dispongan correctamente (`Dispose()` para WinForms) para evitar fugas de memoria.

---

## 7. Configuración de `tasks.json` y `launch.json` en VS Code

Para facilitar la compilación y depuración desde VS Code, configuraremos dos archivos especiales en una carpeta `.vscode` dentro de la raíz de tu proyecto (`MiPrimerPluginAutoCAD/.vscode/`).

1.  **Crear la Carpeta `.vscode`:**
    *   En la raíz de tu proyecto `MiPrimerPluginAutoCAD`, crea una nueva carpeta llamada `.vscode`.

2.  **Archivo `.vscode/tasks.json` (para Compilar):**
    Este archivo define tareas personalizadas, como compilar tu proyecto.
    Crea `tasks.json` con el siguiente contenido:

    ```json
    {
        "version": "2.0.0",
        "tasks": [
            {
                "label": "build",
                "command": "dotnet",
                "type": "process",
                "args": [
                    "build",
                    // Asegúrate de que la ruta al archivo .csproj sea correcta
                    "${workspaceFolder}/MiPluginAutoCAD/MiPluginAutoCAD.csproj", 
                    "/property:GenerateFullPaths=true",
                    "/consoleloggerparameters:NoSummary"
                ],
                "problemMatcher": "$msCompile",
                "group": {
                    "kind": "build",
                    "isDefault": true // Hace que Ctrl+Shift+B ejecute esta tarea
                },
                "detail": "Compila el plugin de AutoCAD MiPluginAutoCAD."
            }
        ]
    }
    ```
    *   **`label`**: Nombre de la tarea.
    *   **`command`**: `dotnet` para usar el CLI de .NET.
    *   **`args`**: Argumentos para `dotnet build`, incluyendo la ruta a tu archivo `.csproj`. **Asegúrate de que esta ruta sea correcta.**
    *   **`problemMatcher`**: Ayuda a VS Code a interpretar los errores de compilación.
    *   **`group`**: Define esta tarea como la tarea de compilación predeterminada.

3.  **Archivo `.vscode/launch.json` (para Depurar):**
    Este archivo configura cómo VS Code inicia una sesión de depuración. Nos adjuntaremos al proceso de AutoCAD.
    Crea `launch.json` con el siguiente contenido:

    ```json
    {
        "version": "0.2.0",
        "configurations": [
            {
                "name": "Attach to AutoCAD 2026",
                "type": "coreclr", // Tipo de depurador para .NET (Core) y .NET 5+
                "request": "attach", // Nos adjuntaremos a un proceso existente
                "processName": "acad.exe", // Nombre del proceso ejecutable de AutoCAD
                "justMyCode": true, // Depurar solo tu código, no el de .NET o AutoCAD
                "preLaunchTask": "build" // Opcional: Ejecuta la tarea 'build' antes de intentar adjuntar
            }
        ]
    }
    ```
    *   **`name`**: Nombre de la configuración de depuración que aparecerá en VS Code.
    *   **`type`**: `coreclr` para .NET.
    *   **`request`**: `attach` para adjuntarse a un proceso.
    *   **`processName`**: `acad.exe`. Este es el nombre del ejecutable principal de AutoCAD.
    *   **`preLaunchTask`: "build"**: (Opcional pero recomendado) Ejecuta automáticamente la tarea "build" definida en `tasks.json` antes de cada intento de depuración.

---

## 8. Compilación, Carga y Depuración

Con todo configurado, veamos el flujo de trabajo.

### 8.1. Compilar el Plugin

*   **Desde VS Code:**
    *   Presiona `Ctrl+Shift+B` (o ve a `Terminal > Run Build Task...` y selecciona "build").
    *   Esto ejecutará la tarea "build" que definimos en `tasks.json`.
    *   Si todo va bien, verás un mensaje de "Build Succeeded" en la terminal.
*   **Verificar la DLL:**
    *   La DLL compilada de tu plugin se encontrará en:
        `MiPrimerPluginAutoCAD/MiPluginAutoCAD/bin/Debug/net8.0/MiPluginAutoCAD.dll`
        (La ruta puede variar ligeramente si usas `net8.0-windows`).

### 8.2. Cargar el Plugin en AutoCAD 2026

1.  **Abre AutoCAD 2026.**
2.  Una vez que AutoCAD esté abierto y tengas un dibujo activo (o crea uno nuevo).
3.  Escribe el comando `NETLOAD` en la línea de comandos de AutoCAD y presiona Enter.
4.  Se abrirá un cuadro de diálogo para seleccionar un ensamblado. Navega a la ubicación de tu DLL compilada (ej. `.../bin/Debug/net8.0/MiPluginAutoCAD.dll`) y selecciónala.
5.  Haz clic en "Open".

    *   **Consideraciones de Seguridad (`SECURELOAD` y `TRUSTEDPATHS`):**
        *   AutoCAD tiene variables de sistema para controlar la carga de ejecutables:
            *   `SECURELOAD`: Si es 1 o 2 (predeterminado), AutoCAD solo cargará ejecutables desde ubicaciones de confianza.
            *   `TRUSTEDPATHS`: Especifica las carpetas consideradas de confianza.
        *   **Si tu plugin no carga:**
            *   **Opción 1 (Recomendada para desarrollo):** Añade la carpeta donde se encuentra tu DLL (ej. `.../bin/Debug/net8.0/`) a las `TRUSTEDPATHS`. Ve a `Options > Files > Trusted Locations` en AutoCAD.
            *   **Opción 2 (Menos segura, solo para desarrollo local):** Puedes establecer `SECURELOAD` a `0` temporalmente. **No se recomienda para entornos de producción.**
        *   Si el plugin se carga correctamente, deberías ver el mensaje "MiPluginAutoCAD cargado!" en la línea de comandos de AutoCAD (si incluiste la clase `MiAplicacion`).

### 8.3. Ejecutar tu Comando en AutoCAD

*   En la línea de comandos de AutoCAD, escribe el nombre de tu comando, por ejemplo, `HOLAUNIVERSO`, y presiona Enter.
*   Deberías ver el mensaje "¡Hola Universo desde VS Code y .NET 8 en AutoCAD 2026!" y la línea dibujada.

### 8.4. Depurar el Plugin desde VS Code

1.  **Asegúrate de que AutoCAD 2026 esté en ejecución.**
2.  **Asegúrate de que tu plugin (`MiPluginAutoCAD.dll`) ya haya sido cargado en AutoCAD usando `NETLOAD`.**
3.  **Establece Puntos de Interrupción en tu Código:**
    *   En VS Code, abre `MisComandos.cs` y haz clic en el margen izquierdo de una línea de código (por ejemplo, dentro del método `HolaUniversoComando`) para establecer un punto de interrupción (aparecerá un punto rojo).
4.  **Inicia la Depuración en VS Code:**
    *   Ve a la vista "Run and Debug" (Ctrl+Shift+D).
    *   En el menú desplegable de la parte superior, selecciona la configuración "Attach to AutoCAD 2026".
    *   Presiona el botón de reproducción verde (o F5).
    *   VS Code intentará adjuntarse al proceso `acad.exe`. Si tienes varias instancias de AutoCAD abiertas, puede que te pida seleccionar a cuál adjuntarte.
5.  **Ejecuta el Comando en AutoCAD:**
    *   Vuelve a AutoCAD y ejecuta tu comando (ej. `HOLAUNIVERSO`).
6.  **Depuración en VS Code:**
    *   Si todo está configurado correctamente, la ejecución se detendrá en el punto de interrupción que estableciste en VS Code.
    *   Ahora puedes usar las herramientas de depuración de VS Code: inspeccionar variables, avanzar paso a paso (F10, F11), continuar (F5), etc.

### 8.5. Diagramas de Flujo (Mermaid)

**Flujo de Compilación y Carga:**
```mermaid
graph TD
    A[Escribir Código en VS Code] --> B{Guardar Cambios};
    B --> C[VS Code: Ejecutar Tarea 'build' (Ctrl+Shift+B)];
    C --> D{Compilación Exitosa?};
    D -- Sí --> E[DLL Generada en 'bin/Debug/net8.0/'];
    D -- No --> F[Revisar Errores en VS Code];
    F --> A;
    E --> G[Abrir AutoCAD 2026];
    G --> H[Comando 'NETLOAD' en AutoCAD];
    H --> I[Seleccionar DLL del Plugin];
    I --> J{Plugin Cargado Correctamente? (Verificar TRUSTEDPATHS/SECURELOAD)};
    J -- Sí --> K[Ejecutar Comando del Plugin en AutoCAD];
    J -- No --> L[Revisar Errores en AutoCAD / Configuración de Seguridad];
    L --> G;
```

**Flujo de Depuración:**
```mermaid
graph TD
    A[AutoCAD 2026 Abierto y Plugin Cargado] --> B[VS Code: Establecer Puntos de Interrupción];
    B --> C[VS Code: Iniciar Depuración 'Attach to AutoCAD 2026' (F5)];
    C --> D{VS Code Adjuntado a acad.exe?};
    D -- Sí --> E[Ejecutar Comando del Plugin en AutoCAD];
    E --> F[Punto de Interrupción Alcanzado en VS Code];
    F --> G[Depurar: Inspeccionar Variables, Paso a Paso, etc.];
    D -- No --> H[Verificar 'processName' en launch.json, Errores, AutoCAD ejecutándose];
    H --> C;
```

---

## 9. Estructura del Proyecto y Buenas Prácticas Iniciales

*   **Organización:** Mantén tu código organizado en clases y namespaces lógicos.
*   **Manejo de Excepciones:** Usa bloques `try-catch` para manejar errores de forma robusta, especialmente alrededor de operaciones de la API de AutoCAD.
*   **Transacciones:** Siempre usa transacciones para cualquier modificación de la base de datos. Mantenlas lo más cortas posible.
*   **Nomenclatura:** Sigue las convenciones de nomenclatura de C# y .NET.
*   **Comentarios:** Comenta tu código, especialmente las partes complejas o las interacciones específicas con la API de AutoCAD.
*   **Pruebas Incrementales:** Compila, carga y prueba tu plugin con frecuencia a medida que añades nuevas funcionalidades.

---

## 10. Contexto Esencial para el Desarrollo del Código del Plugin

Esta sección resume los puntos críticos de configuración y API para tener presentes durante la codificación.

*   **Framework de Destino:** `.NET 8.0`.
    *   `.csproj`: `<TargetFramework>net8.0</TargetFramework>` (o `net8.0-windows` para UI).
*   **Plataforma de Destino:** `x64`.
    *   `.csproj`: `<PlatformTarget>x64</PlatformTarget>`.
*   **SDK de .NET:** .NET 8.0 SDK (o superior, con targeting pack de .NET 8.0).
*   **Referencias Clave de AutoCAD (en `.csproj`):**
    *   `AcMgd.dll`
    *   `AcDbMgd.dll`
    *   `AcCoreMgd.dll`
    *   Todas con `<Private>false</Private>`.
*   **Definición de Comandos:**
    *   Atributo de método: `[CommandMethod("NOMBRECOMANDO")]`
    *   Atributo de ensamblado: `[assembly: CommandClass(typeof(TuNamespace.TuClase))]`
*   **Objetos Principales de API:**
    *   `Application.DocumentManager.MdiActiveDocument`
    *   `doc.Editor`
    *   `doc.Database`
*   **Transacciones:** Obligatorias para acceso a `Database`.
    *   `using (Transaction tr = db.TransactionManager.StartTransaction()) { ... tr.Commit(); }`
*   **UI (WinForms/WPF):**
    *   `.csproj`: `<TargetFramework>net8.0-windows</TargetFramework>`, `<UseWindowsForms>true</UseWindowsForms>` o `<UseWPF>true</UseWPF>`.
    *   Mostrar con: `Application.ShowModalDialog()` (WinForms), `Application.ShowModalWindow()` (WPF).
*   **Compilación:** Tarea "build" en VS Code (`Ctrl+Shift+B`).
*   **Carga:** `NETLOAD` en AutoCAD.
*   **Depuración:** "Attach to AutoCAD 2026" (`acad.exe`) en VS Code.
*   **Seguridad AutoCAD:** `SECURELOAD`, `TRUSTEDPATHS`.

---

## 11. Solución de Problemas Comunes

*   **Plugin no carga / Comando no reconocido:**
    *   Verifica `SECURELOAD` y `TRUSTEDPATHS`.
    *   Asegúrate de que el `.csproj` apunta a `net8.0` y `x64`.
    *   Confirma que las rutas a `AcMgd.dll`, etc., en `.csproj` son correctas y `<Private>false</Private>`.
    *   Verifica que `[assembly: CommandClass(...)]` y `[CommandMethod("...")]` estén correctamente aplicados.
    *   Revisa si hay errores de tipeo en el nombre del comando.
*   **El depurador no se adjunta o no alcanza los puntos de interrupción:**
    *   Asegúrate de que `processName` en `launch.json` es `acad.exe`.
    *   Confirma que AutoCAD 2026 está en ejecución.
    *   Asegúrate de haber cargado la versión más reciente de tu DLL en AutoCAD (`NETLOAD`) *antes* de adjuntar el depurador.
    *   Verifica que la DLL cargada en AutoCAD es la misma que estás depurando (revisa la ruta de la DLL en `NETLOAD` y la salida de compilación).
    *   Asegúrate de que los símbolos de depuración (archivos `.pdb`) se estén generando y estén junto a tu DLL. La configuración de compilación "Debug" generalmente hace esto.
*   **Errores de "File not found" para ensamblados de AutoCAD al compilar:**
    *   La ruta `$(AutoCADBasePath)` en tu `.csproj` es incorrecta o las DLLs no están allí.
*   **Conflictos de versión o comportamiento inesperado:**
    *   Asegúrate de que `<Private>false</Private>` esté en todas las referencias a DLLs de AutoCAD para evitar copiar versiones conflictivas.

---

## 12. Recursos Adicionales y Pasos Siguientes

*   **Documentación Oficial de ObjectARX y .NET para AutoCAD:**
    *   El SDK de ObjectARX usualmente incluye documentación detallada de la API.
    *   Busca en el sitio de Autodesk Developer Network (ADN) o Autodesk Platform Services (APS).
*   **Foros de Autodesk:**
    *   Un gran lugar para hacer preguntas y encontrar soluciones: [Foros de Personalización de AutoCAD](https://forums.autodesk.com/t5/autocad-customization/ct-p/autocadcustomization)
*   **Blogs Relevantes:**
    *   **Through the Interface (Kean Walmsley):** [https://www.keanw.com/](https://www.keanw.com/) (Un recurso invaluable).
    *   **ADN DevBlog (AutoCAD):** Busca blogs de desarrolladores de Autodesk.
*   **Ejemplos de Código:**
    *   El SDK de ObjectARX a menudo incluye proyectos de ejemplo.
    *   GitHub: Busca proyectos de plugins de AutoCAD para ver cómo otros estructuran su código.
        *   `gileCAD/AutoCAD-Csharp-Project-Template`
        *   `cadwiki/cadwiki-nuget-examples`
*   **Despliegue Avanzado (`.bundle` y `PackageContents.xml`):**
    *   Para una carga automática de tu plugin sin `NETLOAD` manual y para una distribución más profesional, investiga cómo crear un paquete `.bundle` para AutoCAD. Esto implica crear un archivo `PackageContents.xml` que describe tu plugin.
    *   Recurso: [How to set up Visual Studio so you can deploy your AutoCAD .net DLL via an MSI file or .exe Installer](https://benkoshy.github.io/2022/11/14/how-to-deploy.autocad-dll-visual-studio-setup.html) (Aunque para VS, los principios del `.bundle` son los mismos).

---

¡Feliz desarrollo de plugins para AutoCAD!