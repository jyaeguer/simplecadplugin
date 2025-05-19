using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using BlockListerPlugin.UI; // Para BlockListerPalette

// Asegúrate de que el namespace coincida con el de la clase Commands
[assembly: CommandClass(typeof(BlockListerPlugin.Commands))]

namespace BlockListerPlugin
{
    public class Commands
    {
        // Comando para mostrar la paleta de bloques
        [CommandMethod("ShowBlockLister")]
        public void ShowBlockListerCommand()
        {
            // Editor ed = Application.DocumentManager.MdiActiveDocument.Editor; // Ya no es necesario para este comando
            // ed.WriteMessage("\nComando ShowBlockLister ejecutado.\n");
            BlockListerPalette.Show();
        }
    }
}