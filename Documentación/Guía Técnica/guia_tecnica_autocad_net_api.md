# Guía Técnica Completa de la API de AutoCAD .NET 2026

Esta guía técnica proporciona información detallada sobre la API de AutoCAD .NET 2026, diseñada específicamente para servir como contexto para el desarrollo de plugins y aplicaciones para AutoCAD.

## Índice

1. [Fundamentals](#fundamentals)
2. [Basics](#basics)
3. [Intermediate](#intermediate)
4. [Enlaces de Referencia](#enlaces-de-referencia)

---

# Fundamentals

## Introducción

La API de AutoCAD .NET proporciona un conjunto completo de herramientas para desarrolladores que desean crear aplicaciones y plugins para AutoCAD. Esta sección cubre los conceptos fundamentales necesarios para comenzar a trabajar con la API.

## Getting Started with Microsoft Visual Studio (.NET)

Este capítulo introduce la API de AutoCAD .NET y algunos de los conceptos básicos del entorno de desarrollo Microsoft Visual Studio. Junto con una introducción al entorno de desarrollo, también aprenderá sobre el comando NETLOAD en AutoCAD y parte de la terminología utilizada en esta guía.

### Conceptos relacionados:
- [Understand Microsoft Visual Studio Projects (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Define the Components in a Project (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [View Project Information (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)
- [Work with Microsoft Visual Studio Projects (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Edit an Existing Project or Solution (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)
- [Load an Assembly (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [Access and Search Referenced Libraries with the Object Browser (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)
- [Related AutoCAD Commands and Terminology (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [More Information About Microsoft Visual Studio (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)
- [Exercises: Create Your First Project (.NET)](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-CD733E01-7E42-45E8-AAC9-63B6EC39FF4E)

## Overview of the AutoCAD .NET API

La API de AutoCAD .NET proporciona acceso programático a los objetos, métodos y propiedades de AutoCAD. Permite a los desarrolladores crear aplicaciones personalizadas que pueden automatizar tareas, extender la funcionalidad de AutoCAD y crear flujos de trabajo específicos para diferentes industrias.

### Características principales:
- Acceso completo al modelo de objetos de AutoCAD
- Soporte para lenguajes .NET como C# y VB.NET
- Capacidad para crear comandos personalizados
- Integración con el entorno de AutoCAD
- Manipulación de entidades y geometría
- Gestión de documentos y dibujos
- Personalización de la interfaz de usuario

### Ventajas de implementar una API .NET para AutoCAD:

* El acceso programático a los dibujos se abre a más entornos de programación. Antes de la API .NET, los desarrolladores estaban limitados a ActiveX Automation y lenguajes que admitían COM, AutoLISP y C++ con ObjectARX.
* La integración con otras aplicaciones basadas en Windows, como Microsoft Excel y Word, se facilita enormemente mediante el uso de la API .NET nativa de una aplicación o la biblioteca ActiveX/COM expuesta.
* .NET está diseñado para sistemas operativos de 32 y 64 bits (a partir de AutoCAD 2020, ya no está disponible el soporte de 32 bits).
* Permite el acceso a interfaces de programación avanzadas con una curva de aprendizaje menor que la de los lenguajes de programación más tradicionales como C++.

### Bloques de construcción principales:

Los objetos son los principales bloques de construcción de la API de AutoCAD .NET. Cada objeto expuesto representa una parte precisa del programa o un dibujo, y se agrupan en diferentes ensamblados y espacios de nombres. Hay muchos tipos diferentes de objetos en la API de AutoCAD .NET, por ejemplo:

* Objetos gráficos como líneas, arcos, texto y dimensiones
* Configuraciones de estilo como estilos de texto y dimensión
* Estructuras organizativas como capas, grupos y bloques
* Las visualizaciones de dibujo como vista y ventana gráfica
* El dibujo y la aplicación

### Mapeo de clases no administradas a administradas:

La mayoría de las clases ObjectARX se asignan a una clase contenedora administrada. Aunque hay excepciones, las primeras cuatro letras del nombre de una clase ObjectARX frecuentemente proporcionan una pista del espacio de nombres administrado correspondiente.

| Prefijo no administrado | Espacio de nombres administrado |
|------------------------|--------------------------------|
| AcAp | Autodesk.AutoCAD.ApplicationServices |
| AcBr | Autodesk.AutoCAD.BoundaryRepresentation |
| AcCm | Autodesk.AutoCAD.Colors |
| AcDb | Autodesk.AutoCAD.DatabaseServices |
| AcGe | Autodesk.AutoCAD.Geometry |
| AcGi | Autodesk.AutoCAD.GraphicsInterface |
| AcLy | Autodesk.AutoCAD.LayerManager |
| AcPl | Autodesk.AutoCAD.PlottingServices |
| AcRx | Autodesk.AutoCAD.Runtime |
| AcUt | Autodesk.AutoCAD.DatabaseServices, Autodesk.AutoCAD.ApplicationServices |

## Components of the AutoCAD .NET API

La API de AutoCAD .NET está compuesta por varios componentes que permiten diferentes niveles de interacción con AutoCAD:

### Componentes principales:
1. **Autodesk.AutoCAD.Runtime**: Proporciona clases para la integración con el entorno de AutoCAD, incluyendo comandos, eventos y gestión de excepciones.
2. **Autodesk.AutoCAD.ApplicationServices**: Permite acceder a la aplicación de AutoCAD, documentos y otros servicios a nivel de aplicación.
3. **Autodesk.AutoCAD.DatabaseServices**: Proporciona acceso a la base de datos de dibujo de AutoCAD, incluyendo entidades, tablas y transacciones.
4. **Autodesk.AutoCAD.Geometry**: Contiene clases para trabajar con geometría 2D y 3D, como puntos, vectores y matrices de transformación.
5. **Autodesk.AutoCAD.GraphicsInterface**: Permite personalizar la visualización gráfica de objetos en AutoCAD.
6. **Autodesk.AutoCAD.Colors**: Proporciona clases para trabajar con colores en AutoCAD.
7. **Autodesk.AutoCAD.PlottingServices**: Permite acceder a las funcionalidades de trazado y publicación.
8. **Autodesk.AutoCAD.EditorInput**: Facilita la interacción con el usuario a través del editor de AutoCAD.

## Overview of Microsoft Visual Studio

Microsoft Visual Studio es el entorno de desarrollo integrado (IDE) recomendado para desarrollar aplicaciones con la API de AutoCAD .NET. Proporciona herramientas para escribir, depurar y compilar código, así como para gestionar proyectos y soluciones.

### Características principales de Visual Studio para desarrollo en AutoCAD:
- Editor de código con resaltado de sintaxis y autocompletado
- Depurador integrado
- Diseñador de interfaces de usuario
- Herramientas de refactorización
- Gestión de proyectos y soluciones
- Integración con control de versiones
- Extensibilidad a través de plugins

## Sample Code

La documentación de la API de AutoCAD .NET incluye numerosos ejemplos de código que ilustran cómo utilizar diferentes aspectos de la API. Estos ejemplos cubren desde tareas básicas hasta operaciones más complejas, y están disponibles en C# y VB.NET.

### Ejemplos comunes:
- Creación de comandos personalizados
- Manipulación de entidades
- Trabajo con la base de datos de dibujo
- Interacción con el usuario
- Personalización de la interfaz
- Automatización de tareas

## Transition from ActiveX Automation to .NET

Para desarrolladores que han trabajado previamente con la API de ActiveX Automation de AutoCAD, esta sección proporciona información sobre cómo migrar a la API de .NET.

### Principales diferencias:
- Modelo de objetos más completo y coherente en .NET
- Mejor rendimiento y estabilidad
- Soporte para lenguajes modernos como C# y VB.NET
- Mejor integración con el entorno de desarrollo
- Acceso más directo a la base de datos de dibujo
- Mejor manejo de excepciones y errores

## More Information

Esta sección proporciona recursos adicionales para aprender más sobre la API de AutoCAD .NET, incluyendo enlaces a documentación, foros, blogs y otros recursos en línea.

### Recursos recomendados:
- Documentación oficial de Autodesk
- Foros de desarrolladores de Autodesk
- Blogs y artículos técnicos
- Ejemplos de código y proyectos de muestra
- Cursos y tutoriales en línea
- Libros y publicaciones especializadas

---

# Basics

## Understand the AutoCAD Object Hierarchy

La API de AutoCAD .NET está organizada en una jerarquía de objetos que representa los diferentes componentes y funcionalidades de AutoCAD. Comprender esta jerarquía es fundamental para desarrollar aplicaciones eficientes.

## Access the Object Hierarchy

Para acceder a la jerarquía de objetos de AutoCAD desde una aplicación .NET, es necesario entender cómo navegar desde la aplicación hasta los objetos específicos que se desean manipular.

### Puntos de entrada principales:

1. **Application**: El objeto Application es el punto de entrada principal a la API de AutoCAD. Proporciona acceso a documentos, preferencias y otros servicios a nivel de aplicación.

2. **Document**: Representa un dibujo abierto en AutoCAD. Desde aquí, se puede acceder a la base de datos del dibujo, el editor y otros componentes específicos del documento.

3. **Database**: Contiene todos los objetos gráficos y no gráficos en un dibujo de AutoCAD. Es el contenedor principal para entidades, capas, estilos y otros elementos.

4. **Editor**: Proporciona métodos para interactuar con el usuario, como solicitar puntos, seleccionar objetos o mostrar mensajes.

### Ejemplo de acceso a la jerarquía:

```csharp
// Acceder a la aplicación actual
Application acApp = Application.AcadApplication;

// Obtener el documento activo
Document acDoc = Application.DocumentManager.MdiActiveDocument;

// Acceder a la base de datos del documento
Database acDb = acDoc.Database;

// Obtener el editor del documento
Editor acEd = acDoc.Editor;
```

## Collection Objects

Los objetos de colección en la API de AutoCAD .NET proporcionan acceso a grupos de objetos relacionados, como entidades, capas, estilos, etc. Estas colecciones facilitan la iteración y manipulación de múltiples objetos.

### Tipos comunes de colecciones:

1. **DBDictionary**: Almacena objetos con nombre como estilos, configuraciones de trazado, etc.
2. **LayerTable**: Contiene todas las definiciones de capas en un dibujo.
3. **BlockTable**: Almacena todas las definiciones de bloques.
4. **SymbolTable**: Base para tablas como LayerTable, BlockTable, etc.
5. **ObjectIdCollection**: Colección genérica de identificadores de objetos.

### Ejemplo de uso de colecciones:

```csharp
// Acceder a la tabla de capas
using (Transaction tr = db.TransactionManager.StartTransaction())
{
    LayerTable lt = tr.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;
    
    // Iterar a través de todas las capas
    foreach (ObjectId layerId in lt)
    {
        LayerTableRecord layer = tr.GetObject(layerId, OpenMode.ForRead) as LayerTableRecord;
        // Hacer algo con la capa
    }
    
    tr.Commit();
}
```

## Understand Properties and Methods

Los objetos en la API de AutoCAD .NET tienen propiedades y métodos que permiten acceder y manipular sus características y comportamientos.

### Propiedades:

Las propiedades representan características o atributos de un objeto, como color, capa, tipo de línea, etc. Pueden ser de solo lectura o de lectura/escritura.

```csharp
// Ejemplo de acceso a propiedades
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 10, 0));
line.Layer = "0";
line.Color = Color.FromColorIndex(ColorMethod.ByAci, 1);
line.Linetype = "CONTINUOUS";
```

### Métodos:

Los métodos son acciones que un objeto puede realizar, como transformarse, copiarse, borrarse, etc.

```csharp
// Ejemplo de uso de métodos
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 10, 0));
line.TransformBy(Matrix3d.Rotation(Math.PI/2, Vector3d.ZAxis, Point3d.Origin));
line.Erase();
```

## Out-of-Process versus In-Process

La API de AutoCAD .NET puede utilizarse de dos maneras principales: fuera de proceso (out-of-process) y dentro de proceso (in-process).

### Out-of-Process:

En este enfoque, la aplicación .NET se ejecuta como un proceso separado de AutoCAD y se comunica con él a través de COM Interop.

**Ventajas:**
- Mayor estabilidad (un fallo en la aplicación no afecta a AutoCAD)
- Puede ejecutarse independientemente de AutoCAD
- Útil para aplicaciones que necesitan controlar AutoCAD desde fuera

**Desventajas:**
- Rendimiento más lento debido a la comunicación entre procesos
- Funcionalidad limitada en comparación con in-process
- Mayor complejidad en la configuración

### In-Process:

En este enfoque, el código .NET se carga directamente en el proceso de AutoCAD como un ensamblado.

**Ventajas:**
- Mayor rendimiento
- Acceso completo a la API de AutoCAD
- Integración más sencilla con el entorno de AutoCAD

**Desventajas:**
- Un fallo en el código puede afectar a la estabilidad de AutoCAD
- Dependencia del ciclo de vida de AutoCAD

### Cuándo usar cada enfoque:

- **Out-of-Process**: Para aplicaciones independientes que necesitan controlar AutoCAD desde fuera, o cuando la estabilidad es crítica.
- **In-Process**: Para plugins, comandos personalizados y extensiones que necesitan integrarse estrechamente con AutoCAD y requieren alto rendimiento.

## Define Commands and AutoLISP Functions

La API de AutoCAD .NET permite definir comandos personalizados y funciones que pueden ser llamadas desde la línea de comandos de AutoCAD o desde scripts de AutoLISP.

### Definición de comandos:

Para definir un comando, se utiliza el atributo `CommandMethod` del espacio de nombres `Autodesk.AutoCAD.Runtime`.

```csharp
using Autodesk.AutoCAD.Runtime;

[CommandMethod("MiComando")]
public void MiComandoMethod()
{
    // Implementación del comando
}
```

### Opciones del atributo CommandMethod:

- **Nombre del comando**: El nombre que se utilizará para invocar el comando desde la línea de comandos.
- **Flags**: Opciones adicionales como SessionCmd, Modal, NoHistory, etc.
- **Grupo de comandos**: Para organizar comandos relacionados.

### Definición de funciones para AutoLISP:

Para exponer una función .NET a AutoLISP, se utiliza el atributo `LispFunction`.

```csharp
using Autodesk.AutoCAD.Runtime;

[LispFunction("MiFuncion")]
public ResultBuffer MiFuncionLisp(ResultBuffer args)
{
    // Implementación de la función
    return new ResultBuffer(new TypedValue((int)LispDataType.Text, "Resultado"));
}
```

### Integración con AutoLISP:

Las funciones definidas con `LispFunction` pueden ser llamadas desde código AutoLISP utilizando la función `(vl-acad-defun)` para registrarlas y luego invocándolas normalmente.

## Controlling the AutoCAD Environment

La API de AutoCAD .NET proporciona herramientas para controlar el entorno de AutoCAD, incluyendo la ventana de la aplicación, las ventanas de dibujo, la creación y manipulación de documentos, y más.

### Control the Application Window

Permite manipular la ventana principal de la aplicación AutoCAD, incluyendo su tamaño, posición, visibilidad y estado.

### Control the Drawing Windows

Proporciona acceso a las ventanas de dibujo individuales, permitiendo controlar su disposición, tamaño, visibilidad y otras propiedades.

### Create, Open, Save, and Close Drawings

Permite crear nuevos dibujos, abrir dibujos existentes, guardar cambios y cerrar documentos programáticamente.

### Lock and Unlock a Document

Proporciona mecanismos para bloquear y desbloquear documentos, lo que es útil para operaciones que requieren acceso exclusivo.

### Set AutoCAD Preferences

Permite modificar las preferencias y configuraciones de AutoCAD programáticamente.

### Set and Return System Variables

Proporciona acceso a las variables de sistema de AutoCAD, permitiendo leer y modificar su valor.

### Draw with Precision

Ofrece herramientas para dibujar con precisión, incluyendo el uso de coordenadas, rejillas, referencias a objetos y más.

### Prompt for User Input

Permite solicitar entrada del usuario, como puntos, distancias, ángulos, selección de objetos y más.

### Access the AutoCAD Command Line

Proporciona acceso a la línea de comandos de AutoCAD, permitiendo ejecutar comandos y recibir resultados programáticamente.

## Creating and Editing Entities

La API de AutoCAD .NET permite crear y editar entidades gráficas en dibujos de AutoCAD.

### Open and Close Objects

Proporciona mecanismos para abrir objetos para lectura o escritura y cerrarlos adecuadamente después de su uso.

### Create Objects

Permite crear nuevos objetos gráficos y no gráficos en la base de datos de dibujo.

### Work with Selection Sets

Proporciona herramientas para crear y manipular conjuntos de selección de objetos.

### Edit Named and 2D Objects

Permite editar objetos con nombre y entidades 2D, modificando sus propiedades y geometría.

### Use Layers, Colors, and Linetypes

Proporciona acceso a capas, colores y tipos de línea, permitiendo su creación, modificación y aplicación a entidades.

### Save and Restore Layer States

Permite guardar y restaurar estados de capa, lo que es útil para mantener configuraciones específicas.

### Add Text to Drawings

Proporciona herramientas para añadir y manipular texto en dibujos, incluyendo texto simple, texto multilínea y campos.

## Adding Dimensions and Tolerances

La API de AutoCAD .NET permite crear y manipular dimensiones y tolerancias en dibujos.

### Dimensioning Concepts

Introduce los conceptos básicos de dimensionamiento en AutoCAD y cómo se implementan en la API .NET.

### Create Dimensions

Permite crear diferentes tipos de dimensiones, como lineales, radiales, angulares, etc.

### Edit Dimensions

Proporciona herramientas para modificar dimensiones existentes, cambiando su geometría, texto y otras propiedades.

### Work with Dimension Styles

Permite crear, modificar y aplicar estilos de dimensión para mantener la consistencia en los dibujos.

### Dimension in Model Space and Paper Space

Explica cómo trabajar con dimensiones tanto en el espacio modelo como en el espacio papel.

### Create Leaders and Annotation

Proporciona herramientas para crear líneas de referencia y anotaciones asociadas.

### Use Geometric Tolerances

Permite crear y manipular tolerancias geométricas según estándares de dibujo técnico.

---

# Intermediate

## Working in Three-Dimensional Space

La API de AutoCAD .NET proporciona un conjunto completo de herramientas para trabajar en el espacio tridimensional, permitiendo a los desarrolladores crear y manipular objetos 3D con precisión.

### Specify 3D Coordinates

En AutoCAD .NET, las coordenadas 3D se especifican utilizando la clase `Point3d` del espacio de nombres `Autodesk.AutoCAD.Geometry`. Esta clase representa un punto en el espacio tridimensional con coordenadas X, Y y Z.

```csharp
// Crear un punto 3D
Point3d point = new Point3d(10.0, 20.0, 30.0);

// Acceder a las coordenadas individuales
double x = point.X;
double y = point.Y;
double z = point.Z;
```

Además de `Point3d`, existen otras clases importantes para trabajar con geometría 3D:

- **Vector3d**: Representa un vector en el espacio 3D con dirección y magnitud.
- **Line3d**: Define una línea infinita en el espacio 3D.
- **Ray3d**: Define un rayo semi-infinito en el espacio 3D.
- **LineSegment3d**: Define un segmento de línea finito en el espacio 3D.

### Define a User Coordinate System

El Sistema de Coordenadas del Usuario (UCS) permite definir un sistema de coordenadas personalizado para facilitar el trabajo en diferentes planos y orientaciones en el espacio 3D.

En la API de AutoCAD .NET, se puede manipular el UCS mediante la clase `Editor` y sus métodos relacionados con UCS:

```csharp
// Obtener el editor del documento activo
Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;

// Definir un nuevo UCS basado en tres puntos
Point3d origin = new Point3d(0, 0, 0);
Point3d xAxisPoint = new Point3d(10, 0, 0);
Point3d yAxisPoint = new Point3d(0, 10, 0);

// Crear un sistema de coordenadas
CoordinateSystem3d cs = new CoordinateSystem3d(
    origin,
    xAxisPoint - origin,
    yAxisPoint - origin
);

// Establecer el UCS actual
ed.CurrentUserCoordinateSystem = cs;
```

### Convert Coordinates

La conversión entre diferentes sistemas de coordenadas es esencial para el trabajo en 3D. La API de AutoCAD .NET proporciona métodos para convertir coordenadas entre:

- Sistema de Coordenadas Mundial (WCS)
- Sistema de Coordenadas del Usuario (UCS)
- Sistema de Coordenadas de Visualización (DCS)
- Sistema de Coordenadas de Papel (PCS)

```csharp
// Convertir un punto de UCS a WCS
Point3d ucsPoint = new Point3d(10, 20, 0);
Point3d wcsPoint = ed.CurrentUserCoordinateSystem.CoordinateSystem3d.TransformBy(ucsPoint);

// Convertir un punto de WCS a UCS
Point3d wcsPoint2 = new Point3d(15, 25, 5);
Point3d ucsPoint2 = ed.CurrentUserCoordinateSystem.CoordinateSystem3d.InverseTransformBy(wcsPoint2);
```

### Create 3D Objects

La API de AutoCAD .NET permite crear una amplia variedad de objetos 3D, desde formas básicas hasta geometrías complejas.

#### Objetos 3D básicos:

```csharp
// Crear una línea 3D
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 10, 10));

// Crear un círculo 3D
Circle circle = new Circle(new Point3d(0, 0, 0), Vector3d.ZAxis, 5.0);

// Crear un arco 3D
Arc arc = new Arc(new Point3d(0, 0, 0), Vector3d.ZAxis, 5.0, 0, Math.PI);
```

#### Objetos 3D sólidos:

```csharp
// Crear una caja
Solid3d box = new Solid3d();
box.CreateBox(10, 20, 30);

// Crear una esfera
Solid3d sphere = new Solid3d();
sphere.CreateSphere(10);

// Crear un cilindro
Solid3d cylinder = new Solid3d();
cylinder.CreateCylinder(5, 20);

// Crear un cono
Solid3d cone = new Solid3d();
cone.CreateCone(10, 5, 15);
```

### Edit in 3D

La edición de objetos 3D implica manipular su geometría, propiedades y posición en el espacio tridimensional.

#### Transformaciones 3D:

```csharp
// Trasladar un objeto
Matrix3d translationMatrix = Matrix3d.Displacement(new Vector3d(10, 20, 30));
entity.TransformBy(translationMatrix);

// Rotar un objeto alrededor del eje Z
Matrix3d rotationMatrix = Matrix3d.Rotation(Math.PI/2, Vector3d.ZAxis, Point3d.Origin);
entity.TransformBy(rotationMatrix);

// Escalar un objeto
Matrix3d scaleMatrix = Matrix3d.Scaling(2.0, Point3d.Origin);
entity.TransformBy(scaleMatrix);
```

#### Modificación de propiedades:

```csharp
// Cambiar el color de un objeto 3D
entity.Color = Color.FromColorIndex(ColorMethod.ByAci, 1);

// Cambiar la capa de un objeto 3D
entity.Layer = "Capa3D";

// Cambiar el tipo de línea
entity.Linetype = "CONTINUOUS";
```

### Edit 3D Solids

Los sólidos 3D en AutoCAD .NET pueden ser editados mediante operaciones booleanas y otras manipulaciones específicas.

#### Operaciones booleanas:

```csharp
// Unión de sólidos
Solid3d solidA = new Solid3d();
solidA.CreateBox(10, 10, 10);

Solid3d solidB = new Solid3d();
solidB.CreateBox(5, 5, 5);
solidB.TransformBy(Matrix3d.Displacement(new Vector3d(5, 5, 5)));

solidA.BooleanOperation(BooleanOperationType.BoolUnite, solidB);

// Sustracción de sólidos
Solid3d solidC = new Solid3d();
solidC.CreateBox(10, 10, 10);

Solid3d solidD = new Solid3d();
solidD.CreateSphere(3);
solidD.TransformBy(Matrix3d.Displacement(new Vector3d(5, 5, 5)));

solidC.BooleanOperation(BooleanOperationType.BoolSubtract, solidD);

// Intersección de sólidos
Solid3d solidE = new Solid3d();
solidE.CreateBox(10, 10, 10);

Solid3d solidF = new Solid3d();
solidF.CreateSphere(8);
solidF.TransformBy(Matrix3d.Displacement(new Vector3d(5, 5, 5)));

solidE.BooleanOperation(BooleanOperationType.BoolIntersect, solidF);
```

#### Otras operaciones de edición:

```csharp
// Crear un chaflán en un sólido
Solid3d solid = new Solid3d();
solid.CreateBox(10, 10, 10);
solid.Chamfer(1.0, 1.0, new EdgeRef(/* edge reference */));

// Crear un empalme (filete) en un sólido
solid.Fillet(2.0, new EdgeRef(/* edge reference */));

// Extruir una cara
solid.ExtrudeFaces(5.0, 0.0, new FaceRef(/* face reference */));
```

## Drawing and Organizational Techniques

La API de AutoCAD .NET proporciona herramientas para organizar y estructurar dibujos complejos, facilitando su gestión y manipulación.

### Work with Raster Images

Las imágenes raster pueden ser insertadas y manipuladas en dibujos de AutoCAD utilizando la API .NET.

```csharp
// Insertar una imagen raster
RasterImage image = new RasterImage();
image.ImageFile = "C:\\ruta\\a\\imagen.jpg";
image.Origin = new Point3d(0, 0, 0);
image.Orientation = Vector3d.XAxis;
image.Scale = 1.0;

// Ajustar propiedades de la imagen
image.Brightness = 50;
image.Contrast = 50;
image.Fade = 0;

// Recortar la imagen
Point2dCollection points = new Point2dCollection();
points.Add(new Point2d(0, 0));
points.Add(new Point2d(100, 0));
points.Add(new Point2d(100, 100));
points.Add(new Point2d(0, 100));
image.ClipBoundary = points;
image.ClipOn = true;
```

### Use Blocks and Attributes

Los bloques son una herramienta poderosa para reutilizar geometría y organizar dibujos. Los atributos permiten asociar datos a los bloques.

#### Crear y manipular bloques:

```csharp
// Crear una definición de bloque
BlockTableRecord blockDef = new BlockTableRecord();
blockDef.Name = "MiBloque";

// Añadir entidades al bloque
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 10, 0));
Circle circle = new Circle(new Point3d(5, 5, 0), Vector3d.ZAxis, 3.0);
blockDef.AppendEntity(line);
blockDef.AppendEntity(circle);

// Añadir la definición de bloque a la tabla de bloques
BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
ObjectId blockId = bt.Add(blockDef);
tr.AddNewlyCreatedDBObject(blockDef, true);

// Insertar una referencia de bloque
BlockReference blockRef = new BlockReference(new Point3d(0, 0, 0), blockId);
blockRef.ScaleFactors = new Scale3d(2.0);
blockRef.Rotation = Math.PI / 4;
```

#### Trabajar con atributos:

```csharp
// Definir un atributo en un bloque
AttributeDefinition attDef = new AttributeDefinition();
attDef.Position = new Point3d(0, 0, 0);
attDef.Tag = "NOMBRE";
attDef.Prompt = "Ingrese un nombre:";
attDef.TextString = "Valor predeterminado";
blockDef.AppendEntity(attDef);

// Establecer valores de atributos en una referencia de bloque
BlockReference blockRef = new BlockReference(new Point3d(0, 0, 0), blockId);
foreach (ObjectId id in blockRef.AttributeCollection)
{
    AttributeReference attRef = (AttributeReference)tr.GetObject(id, OpenMode.ForWrite);
    if (attRef.Tag == "NOMBRE")
    {
        attRef.TextString = "Nuevo valor";
    }
}
```

### Use External References

Las referencias externas (xrefs) permiten vincular o adjuntar dibujos externos al dibujo actual.

```csharp
// Adjuntar una referencia externa
Database db = HostApplicationServices.WorkingDatabase;
string xrefPath = "C:\\ruta\\a\\xref.dwg";
ObjectId xrefId = db.AttachXref(xrefPath, "NombreXref");

// Cargar una referencia externa
db.ReloadXrefs(new ObjectIdCollection { xrefId });

// Descargar una referencia externa
db.UnloadXrefs(new ObjectIdCollection { xrefId });

// Vincular una referencia externa
ObjectId xrefId2 = db.OverlayXref(xrefPath, "NombreXrefVinculada");
```

### Assign and Retrieve Extended Data

Los datos extendidos (XData) permiten asociar información personalizada a objetos de AutoCAD.

```csharp
// Asignar datos extendidos a un objeto
RegAppTable regAppTable = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForWrite);
if (!regAppTable.Has("MIAPP"))
{
    RegAppTableRecord regApp = new RegAppTableRecord();
    regApp.Name = "MIAPP";
    regAppTable.Add(regApp);
    tr.AddNewlyCreatedDBObject(regApp, true);
}

Entity entity = /* obtener entidad */;
ResultBuffer rb = new ResultBuffer(
    new TypedValue((int)DxfCode.ExtendedDataRegAppName, "MIAPP"),
    new TypedValue((int)DxfCode.ExtendedDataAsciiString, "Datos personalizados")
);
entity.XData = rb;

// Recuperar datos extendidos
Entity entity2 = /* obtener entidad */;
ResultBuffer xdata = entity2.GetXDataForApplication("MIAPP");
if (xdata != null)
{
    foreach (TypedValue tv in xdata)
    {
        if (tv.TypeCode == (int)DxfCode.ExtendedDataAsciiString)
        {
            string data = (string)tv.Value;
            // Procesar los datos
        }
    }
}
```

## Defining Layouts and Plotting/Publishing

La API de AutoCAD .NET permite trabajar con layouts (presentaciones), configurar la impresión y publicar dibujos.

### Understand the Relationship Between Layouts and Blocks

En AutoCAD, cada layout está asociado con un bloque especial llamado *BlockTableRecord*. Comprender esta relación es fundamental para manipular layouts programáticamente.

```csharp
// Acceder al layout actual
Layout layout = (Layout)tr.GetObject(LayoutManager.Current.GetLayoutId(LayoutManager.Current.CurrentLayout), OpenMode.ForRead);

// Obtener el BlockTableRecord asociado al layout
BlockTableRecord btr = (BlockTableRecord)tr.GetObject(layout.BlockTableRecordId, OpenMode.ForRead);

// Iterar a través de las entidades en el layout
foreach (ObjectId entId in btr)
{
    Entity ent = (Entity)tr.GetObject(entId, OpenMode.ForRead);
    // Procesar la entidad
}
```

### Work with Layouts

La API permite crear, modificar y gestionar layouts en un dibujo.

```csharp
// Crear un nuevo layout
LayoutManager layoutMgr = LayoutManager.Current;
ObjectId layoutId = layoutMgr.CreateLayout("NuevoLayout");

// Establecer un layout como actual
layoutMgr.CurrentLayout = "NuevoLayout";

// Copiar un layout
layoutMgr.CopyLayout("LayoutExistente", "CopiaLayout");

// Eliminar un layout
layoutMgr.DeleteLayout("LayoutAEliminar");
```

### Change Layout Settings

Los ajustes de layout incluyen tamaño de papel, márgenes, escala, etc.

```csharp
// Modificar configuración de layout
Layout layout = (Layout)tr.GetObject(layoutId, OpenMode.ForWrite);
layout.TabOrder = 1;
layout.TabSelected = true;
layout.PlotPaperSize = new Size(297, 210); // A4 en mm
layout.PlotOrigin = new Point2d(10, 10);
layout.PlotRotation = PlotRotation.Degrees090;
layout.PlotType = PlotType.Layout;
layout.StandardScale = StandardScaleType.ScaleToFit;
layout.PlotWithPlotStyles = true;
layout.PlotWithLineweights = true;
layout.ShowPlotStyles = true;
```

### Understand Model Space and Paper Space

AutoCAD distingue entre el espacio modelo (model space) y el espacio papel (paper space). La API .NET permite trabajar con ambos espacios.

```csharp
// Determinar si estamos en espacio modelo o papel
Database db = HostApplicationServices.WorkingDatabase;
bool isModelSpace = db.TileMode;

// Cambiar entre espacio modelo y papel
db.TileMode = !isModelSpace;

// Obtener el BlockTableRecord del espacio modelo
BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
BlockTableRecord modelSpace = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

// Obtener el BlockTableRecord del espacio papel actual
BlockTableRecord paperSpace = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.PaperSpace], OpenMode.ForWrite);
```

### Change Viewport Views and Content

Las ventanas gráficas (viewports) permiten mostrar diferentes vistas del espacio modelo en el espacio papel.

```csharp
// Crear una nueva ventana gráfica
Viewport viewport = new Viewport();
viewport.Width = 200;
viewport.Height = 150;
viewport.CenterPoint = new Point3d(100, 100, 0);
viewport.On = true;

// Configurar la vista en la ventana gráfica
viewport.ViewCenter = new Point2d(0, 0);
viewport.ViewHeight = 100;
viewport.ViewTarget = new Point3d(0, 0, 0);
viewport.ViewDirection = new Vector3d(0, 0, 1);
viewport.TwistAngle = 0;

// Establecer la escala de la ventana gráfica
viewport.CustomScale = 0.5; // Escala 1:2
```

### Create Paper Space Viewports

Las ventanas gráficas del espacio papel son objetos especiales que muestran vistas del espacio modelo.

```csharp
// Crear una ventana gráfica rectangular
Viewport viewport = new Viewport();
viewport.Width = 200;
viewport.Height = 150;
viewport.CenterPoint = new Point3d(100, 100, 0);
viewport.On = true;

// Crear una ventana gráfica poligonal
Point2dCollection points = new Point2dCollection();
points.Add(new Point2d(0, 0));
points.Add(new Point2d(100, 0));
points.Add(new Point2d(100, 100));
points.Add(new Point2d(0, 100));
Polyline poly = new Polyline();
for (int i = 0; i < points.Count; i++)
{
    poly.AddVertexAt(i, points[i], 0, 0, 0);
}
poly.Closed = true;

// Convertir el polígono en una ventana gráfica
ObjectId vpId = ViewportHelper.CreateViewportFromClosedPolyline(db, poly.ObjectId);
```

### Plot Settings and Page Setups

La API .NET permite configurar ajustes de impresión y configuraciones de página.

```csharp
// Crear una nueva configuración de página
PlotSettingsValidator psv = PlotSettingsValidator.Current;
PlotSettings ps = new PlotSettings(true);
psv.SetPlotConfigurationName(ps, "NombreImpresora", "NombrePC3");
psv.SetPlotPaperSize(ps, new Size(297, 210)); // A4 en mm
psv.SetPlotOrigin(ps, new Point2d(10, 10));
psv.SetPlotRotation(ps, PlotRotation.Degrees090);
psv.SetPlotType(ps, PlotType.Layout);
psv.SetStdScaleType(ps, StdScaleType.ScaleToFit);
psv.SetPlotWithPlotStyles(ps, true);
psv.SetPlotWithLineweights(ps, true);
psv.SetShowPlotStyles(ps, true);

// Guardar la configuración de página
DBDictionary pageSetups = (DBDictionary)tr.GetObject(db.PlotSettingsDictionaryId, OpenMode.ForWrite);
PlotSettings psToSave = new PlotSettings(true);
psToSave.CopyFrom(ps);
pageSetups.SetAt("MiConfiguracion", psToSave);
tr.AddNewlyCreatedDBObject(psToSave, true);
```

### Plot Your Drawing

La API .NET permite imprimir dibujos programáticamente.

```csharp
// Imprimir el layout actual
PlotInfo plotInfo = new PlotInfo();
plotInfo.Layout = layoutId;

PlotInfoValidator piv = new PlotInfoValidator();
piv.MediaMatchingPolicy = MatchingPolicy.MatchEnabled;
piv.Validate(plotInfo);

// Configurar el dispositivo de impresión
PlotEngine pe = PlotFactory.CreatePublishEngine();
PlotProgressDialog ppd = new PlotProgressDialog(false, 1, true);

ppd.PlotMsgString(PlotMessageIndex.DialogTitle, "Imprimiendo dibujo");
ppd.PlotMsgString(PlotMessageIndex.CancelJobButtonMessage, "Cancelar impresión");
ppd.PlotMsgString(PlotMessageIndex.CancelSheetButtonMessage, "Cancelar hoja");
ppd.PlotMsgString(PlotMessageIndex.SheetSetProgressCaption, "Imprimiendo hoja");
ppd.PlotMsgString(PlotMessageIndex.SheetProgressCaption, "Procesando hoja");

ppd.IsVisible = true;
pe.BeginPlot(ppd, null);
pe.BeginDocument(plotInfo, "NombreDocumento", null, 1, true, "MiDirectorio");

// Imprimir la hoja
pe.BeginPage(new PlotPageInfo(), plotInfo, true, null);
pe.BeginGenerateGraphics(null);
pe.EndGenerateGraphics(null);
pe.EndPage(null);

// Finalizar la impresión
pe.EndDocument(null);
pe.EndPlot(null);
ppd.IsVisible = false;
```

### Publish Layouts

La publicación permite generar archivos PDF, DWF o imprimir múltiples layouts en un solo proceso.

```csharp
// Crear una colección de layouts para publicar
ObjectIdCollection layoutIds = new ObjectIdCollection();
layoutIds.Add(layoutId1);
layoutIds.Add(layoutId2);

// Configurar opciones de publicación
PublishUIOptions puOptions = new PublishUIOptions();
puOptions.PublishToFile = true;
puOptions.FileName = "C:\\ruta\\a\\publicacion.pdf";
puOptions.PublishInBackground = false;

// Publicar los layouts
Publisher publisher = Application.Publisher;
publisher.PublishExecute(layoutIds, puOptions);
```

## Registering Events

La API de AutoCAD .NET permite registrar manejadores de eventos para responder a diversas acciones y cambios en la aplicación y los documentos.

### Understand AutoCAD Events

AutoCAD proporciona varios tipos de eventos que pueden ser capturados y manejados:

1. **Eventos de aplicación**: Relacionados con la aplicación de AutoCAD en general.
2. **Eventos de documento**: Relacionados con documentos específicos.
3. **Eventos de colección de documentos**: Relacionados con la colección de documentos abiertos.
4. **Eventos de objeto**: Relacionados con objetos específicos en la base de datos.
5. **Eventos COM**: Eventos expuestos a través de la interfaz COM.

### Guidelines for Event Handlers

Al trabajar con eventos en AutoCAD .NET, es importante seguir estas pautas:

1. **Rendimiento**: Los manejadores de eventos deben ser eficientes para no afectar el rendimiento de AutoCAD.
2. **Excepciones**: Capturar todas las excepciones dentro de los manejadores para evitar que AutoCAD se cierre inesperadamente.
3. **Registro/Anulación de registro**: Registrar eventos al iniciar y anular el registro al finalizar para evitar fugas de memoria.
4. **Contexto**: Tener en cuenta el contexto en el que se ejecuta el manejador (hilo principal vs. hilo de fondo).

```csharp
// Ejemplo de manejo seguro de eventos
try
{
    // Código del manejador de eventos
}
catch (Exception ex)
{
    // Manejar la excepción
    Application.ShowAlertDialog("Error en el manejador de eventos: " + ex.Message);
}
```

### Register and Unregister Events

El registro y anulación de registro de eventos es fundamental para un correcto funcionamiento de las aplicaciones.

```csharp
// Declarar el delegado para el evento
private void OnDocumentCreated(object sender, DocumentCollectionEventArgs e)
{
    // Código para manejar el evento
}

// Registrar el evento
Application.DocumentManager.DocumentCreated += OnDocumentCreated;

// Anular el registro del evento
Application.DocumentManager.DocumentCreated -= OnDocumentCreated;
```

### Handle Application Events

Los eventos de aplicación permiten responder a acciones a nivel de la aplicación AutoCAD.

```csharp
// Registrar eventos de aplicación
Application.SystemVariableChanged += OnSystemVariableChanged;
Application.PreTranslateMessage += OnPreTranslateMessage;
Application.Idle += OnIdle;
Application.QuitWillStart += OnQuitWillStart;
Application.QuitAborted += OnQuitAborted;

// Manejador de evento de cambio de variable de sistema
private void OnSystemVariableChanged(object sender, SystemVariableChangedEventArgs e)
{
    // Responder al cambio de variable de sistema
    if (e.Name == "LTSCALE")
    {
        // Hacer algo cuando cambia LTSCALE
    }
}
```

### Handle Document Events

Los eventos de documento permiten responder a cambios en documentos específicos.

```csharp
// Obtener el documento activo
Document doc = Application.DocumentManager.MdiActiveDocument;

// Registrar eventos de documento
doc.CommandEnded += OnCommandEnded;
doc.CommandCancelled += OnCommandCancelled;
doc.CommandFailed += OnCommandFailed;
doc.LispCancelled += OnLispCancelled;
doc.UnknownCommand += OnUnknownCommand;

// Manejador de evento de finalización de comando
private void OnCommandEnded(object sender, CommandEventArgs e)
{
    // Responder a la finalización del comando
    if (e.GlobalCommandName == "LINE")
    {
        // Hacer algo cuando finaliza el comando LINE
    }
}
```

### Handle DocumentCollection Events

Los eventos de colección de documentos permiten responder a cambios en el conjunto de documentos abiertos.

```csharp
// Registrar eventos de colección de documentos
Application.DocumentManager.DocumentCreated += OnDocumentCreated;
Application.DocumentManager.DocumentToBeDestroyed += OnDocumentToBeDestroyed;
Application.DocumentManager.DocumentDestroyed += OnDocumentDestroyed;
Application.DocumentManager.DocumentActivated += OnDocumentActivated;
Application.DocumentManager.DocumentBecameCurrent += OnDocumentBecameCurrent;

// Manejador de evento de activación de documento
private void OnDocumentActivated(object sender, DocumentCollectionEventArgs e)
{
    // Responder a la activación del documento
    Document doc = e.Document;
    // Hacer algo con el documento activado
}
```

### Handle Object Events

Los eventos de objeto permiten responder a cambios en objetos específicos de la base de datos.

```csharp
// Registrar eventos de objeto
Database db = doc.Database;
db.ObjectAppended += OnObjectAppended;
db.ObjectErased += OnObjectErased;
db.ObjectModified += OnObjectModified;
db.ObjectOpenedForModify += OnObjectOpenedForModify;
db.ObjectReappended += OnObjectReappended;
db.ObjectUnappended += OnObjectUnappended;

// Manejador de evento de objeto añadido
private void OnObjectAppended(object sender, ObjectEventArgs e)
{
    // Responder a la adición de un objeto
    ObjectId objId = e.DBObject.ObjectId;
    // Hacer algo con el objeto añadido
}
```

### Register COM Based Events

Para aplicaciones que utilizan COM Interop, es posible registrar eventos basados en COM.

```csharp
// Obtener la aplicación de AutoCAD a través de COM
AcadApplication acadApp = (AcadApplication)Application.AcadApplication;

// Registrar eventos COM
acadApp.BeginCommand += OnBeginCommand;
acadApp.EndCommand += OnEndCommand;
acadApp.BeginLisp += OnBeginLisp;
acadApp.EndLisp += OnEndLisp;
acadApp.BeginOpen += OnBeginOpen;
acadApp.EndOpen += OnEndOpen;
acadApp.BeginSave += OnBeginSave;
acadApp.EndSave += OnEndSave;

// Manejador de evento COM
private void OnBeginCommand(object sender, object commandName)
{
    // Responder al inicio de un comando
    string cmd = commandName as string;
    // Hacer algo con el comando
}
```

## Customizing the User Interface

La API de AutoCAD .NET permite personalizar la interfaz de usuario mediante la manipulación de menús, barras de herramientas, cintas y otros elementos de la interfaz.

### Customize User Interface (CUI) Managed API

La API CUI administrada proporciona acceso programático a los archivos de personalización de la interfaz de usuario.

```csharp
// Acceder al administrador de CUI
UIManager uiMgr = Application.UIManager;

// Obtener el archivo CUI actual
CustomizationSection cs = uiMgr.Customization;

// Guardar cambios en el archivo CUI
uiMgr.SaveCustomization();
```

### Customization Sections

Las secciones de personalización permiten organizar y estructurar los elementos de la interfaz de usuario.

```csharp
// Acceder a diferentes secciones de personalización
CustomizationSection cs = uiMgr.Customization;

// Acceder a las barras de herramientas
ToolbarCollection toolbars = cs.Toolbars;

// Acceder a los menús
MenuGroupCollection menuGroups = cs.MenuGroups;

// Acceder a la cinta
RibbonRoot ribbon = cs.Ribbon;

// Acceder a los espacios de trabajo
WorkspaceCollection workspaces = cs.Workspaces;
```

### Menu Macros

Las macros de menú son comandos que se ejecutan cuando se selecciona un elemento de menú.

```csharp
// Crear una nueva macro
MacroCollection macros = cs.MenuGroup.ElementMacros;
MenuMacro macro = new MenuMacro();
macro.Command = "^C^C_line;\\n;\\n;";
macro.Name = "MiMacro";
macros.Add(macro);

// Asignar la macro a un elemento de menú
MenuItem menuItem = new MenuItem();
menuItem.Name = "MiElementoMenu";
menuItem.Macro = macro;
menuGroup.Menus[0].Items.Add(menuItem);
```

### CUI Elements

Los elementos CUI incluyen barras de herramientas, menús, cintas y otros componentes de la interfaz.

```csharp
// Crear una nueva barra de herramientas
Toolbar toolbar = new Toolbar();
toolbar.Name = "MiBarraHerramientas";
cs.Toolbars.Add(toolbar);

// Añadir un botón a la barra de herramientas
ToolbarButton button = new ToolbarButton();
button.Name = "MiBoton";
button.Macro = macro;
button.HelpString = "Ayuda para mi botón";
toolbar.Items.Add(button);

// Crear un nuevo panel de cinta
RibbonPanel panel = new RibbonPanel();
panel.Name = "MiPanel";
cs.Ribbon.Tabs[0].Panels.Add(panel);

// Añadir un botón al panel de cinta
RibbonButton ribbonButton = new RibbonButton();
ribbonButton.Name = "MiBotonCinta";
ribbonButton.Macro = macro;
ribbonButton.Text = "Mi Botón";
panel.Items.Add(ribbonButton);
```

---

# Enlaces de Referencia

## Fundamentals
- [Introduction](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-C3F3C736-40CF-44A0-9210-55F6A939B6F2)
- [Developer's Guide Organization](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Overview of the AutoCAD .NET API](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [Components of the AutoCAD .NET API](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)
- [Overview of Microsoft Visual Studio](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Sample Code](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)
- [Transition from ActiveX Automation to .NET](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [More Information](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)

## Getting Started with Microsoft Visual Studio
- [Understand Microsoft Visual Studio Projects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Define the Components in a Project](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [View Project Information](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)
- [Work with Microsoft Visual Studio Projects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Edit an Existing Project or Solution](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)
- [Load an Assembly](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [Access and Search Referenced Libraries with the Object Browser](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)
- [Exercises: Create Your First Project](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-CD733E01-7E42-45E8-AAC9-63B6EC39FF4E)

## Develop Applications with VB.NET and C#
- [Handle Errors](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-0A29EBB7-C010-4C4E-A712-334731DADAB4)
- [Distribute Your Application](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-61F01DC0-F385-43A2-8040-140C051B171E)
- [Securing Managed .NET Applications](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-80B7C7EA-0CDC-488D-B10F-783302234998)

## Resources
- [Related AutoCAD Commands and Terminology](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [VBA to VB.NET and C# Comparison](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A43BA3F1-513E-42E5-A21F-633FAF97B5C9)
- [ResultBuffer Data Type](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1FE982C2-EAFF-4737-A786-CD54053597D5)

## Basics
### Using the AutoCAD Managed .NET API
- [Understand the AutoCAD Object Hierarchy](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-390A47DB-77AF-433A-994C-2AFBBE9996AE)
- [Access the Object Hierarchy](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-8657D153-0120-4881-A3C8-E00ED139E0D3)
- [Collection Objects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-381ADCF4-57D6-47FD-AB31-251A895BAD6B)
- [Understand Properties and Methods](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-577EDC34-0A10-4D63-BED4-ECA4570355A3)
- [Out-of-Process versus In-Process](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-5E161BE8-6F26-4A82-98B3-F062E865827C)
- [Define Commands and AutoLISP Functions](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-8986A7BC-7B76-4272-A159-3605DC8E977C)

### Controlling the AutoCAD Environment
- [Control the Application Window](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-8495F47A-04DF-479C-9C0D-A5EE214E92F1)
- [Control the Drawing Windows](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A8D3738F-6B2F-4BF0-ABC9-717EA4A22E38)
- [Create, Open, Save, and Close Drawings](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-90CB88A3-ABD2-477D-8176-1CA39001E3AF)
- [Lock and Unlock a Document](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1CC02D8C-78F3-4B2D-81FA-40DB3E89D601)
- [Set AutoCAD Preferences](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-5B0B3B8A-DF3C-4053-B669-FA3137ECA128)
- [Set and Return System Variables](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [Draw with Precision](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A43BA3F1-513E-42E5-A21F-633FAF97B5C9)
- [Prompt for User Input](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1FE982C2-EAFF-4737-A786-CD54053597D5)
- [Access the AutoCAD Command Line](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-C3F3C736-40CF-44A0-9210-55F6A939B6F2)

### Creating and Editing Entities
- [Open and Close Objects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Create Objects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [Work with Selection Sets](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)
- [Edit Named and 2D Objects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Use Layers, Colors, and Linetypes](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)
- [Save and Restore Layer States](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [Add Text to Drawings](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)

### Adding Dimensions and Tolerances
- [Dimensioning Concepts](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-CD733E01-7E42-45E8-AAC9-63B6EC39FF4E)
- [Create Dimensions](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-0A29EBB7-C010-4C4E-A712-334731DADAB4)
- [Edit Dimensions](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-61F01DC0-F385-43A2-8040-140C051B171E)
- [Work with Dimension Styles](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-80B7C7EA-0CDC-488D-B10F-783302234998)
- [Dimension in Model Space and Paper Space](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [Create Leaders and Annotation](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A43BA3F1-513E-42E5-A21F-633FAF97B5C9)
- [Use Geometric Tolerances](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1FE982C2-EAFF-4737-A786-CD54053597D5)

## Intermediate
### Working in Three-Dimensional Space
- [Specify 3D Coordinates](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-C3F3C736-40CF-44A0-9210-55F6A939B6F2)
- [Define a User Coordinate System](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Convert Coordinates](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [Create 3D Objects](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)
- [Edit in 3D](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Edit 3D Solids](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)

### Drawing and Organizational Techniques
- [Work with Raster Images](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [Use Blocks and Attributes](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)
- [Use External References](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-CD733E01-7E42-45E8-AAC9-63B6EC39FF4E)
- [Assign and Retrieve Extended Data](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-0A29EBB7-C010-4C4E-A712-334731DADAB4)

### Defining Layouts and Plotting/Publishing
- [Understand the Relationship Between Layouts and Blocks](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-61F01DC0-F385-43A2-8040-140C051B171E)
- [Work with Layouts](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-80B7C7EA-0CDC-488D-B10F-783302234998)
- [Change Layout Settings](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [Understand Model Space and Paper Space](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A43BA3F1-513E-42E5-A21F-633FAF97B5C9)
- [Change Viewport Views and Content](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1FE982C2-EAFF-4737-A786-CD54053597D5)
- [Create Paper Space Viewports](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-C3F3C736-40CF-44A0-9210-55F6A939B6F2)
- [Plot Settings and Page Setups](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-4E1AAFA9-740E-4097-800C-CAED09CDFF12)
- [Plot Your Drawing](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71683E52-850F-434E-AD8C-3DB20BCBAD14)
- [Publish Layouts](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-79A4A44C-DF4C-46CC-B05C-311C8BD226C2)

### Registering Events
- [Understand AutoCAD Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-B9D5DD07-846E-418F-A346-0CEB35E724F7)
- [Guidelines for Event Handlers](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-F5601807-2FA9-486F-A212-E693D452D81F)
- [Register and Unregister Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-EE3C2664-3C9F-4702-96AB-CCE5C71C43D9)
- [Handle Application Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-2529789F-5C69-4457-A161-CB9AF2133920)
- [Handle Document Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-CD733E01-7E42-45E8-AAC9-63B6EC39FF4E)
- [Handle DocumentCollection Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-0A29EBB7-C010-4C4E-A712-334731DADAB4)
- [Handle Object Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-61F01DC0-F385-43A2-8040-140C051B171E)
- [Register COM Based Events](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-80B7C7EA-0CDC-488D-B10F-783302234998)

### Customizing the User Interface
- [Customize User Interface (CUI) Managed API](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-71554E76-8FD5-4853-82CD-3587764CBCAC)
- [Customization Sections](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-A43BA3F1-513E-42E5-A21F-633FAF97B5C9)
- [Menu Macros](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-1FE982C2-EAFF-4737-A786-CD54053597D5)
- [CUI Elements](https://help.autodesk.com/view/OARX/2026/ENU/?guid=GUID-C3F3C736-40CF-44A0-9210-55F6A939B6F2)
