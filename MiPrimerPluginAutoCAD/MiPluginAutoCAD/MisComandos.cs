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
            Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nMiPluginAutoCAD cargado!\n");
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
            Document? doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Editor? ed = doc?.Editor;

            if (doc == null || ed == null)
            {
                Autodesk.AutoCAD.ApplicationServices.Application.ShowAlertDialog("No hay un documento activo o el editor no está disponible.");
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

[CommandMethod("MOSTRARFORMULARIO")]
        public void MostrarFormularioCmd()
        {
            Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
            MiFormularioWinForms miForm = new MiFormularioWinForms();

            // Usar Application.ShowModalDialog para la correcta gestión del foco en AutoCAD
            // y para asegurar que el formulario se comporte como un diálogo modal.
            // Es importante calificar System.Windows.Forms.Application aquí si hay ambigüedad,
            // pero como ShowModalDialog es un método de Autodesk.AutoCAD.ApplicationServices.Application,
            // no debería haber problema directo aquí. Sin embargo, el DialogResult sí es de Forms.
            System.Windows.Forms.DialogResult result = Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(miForm);

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                ed.WriteMessage($"\nValor ingresado en el formulario: {miForm.ValorIngresado}\n");
            }
            else
            {
                ed.WriteMessage("\nOperación cancelada por el usuario.\n");
            }
        }
        [CommandMethod("OTROCOMANDO")]
        public void OtroComandoEjemplo()
        {
            Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nEste es otro comando de ejemplo.\n");
        }
    }
}
