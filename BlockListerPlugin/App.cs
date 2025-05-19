using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput; // Necesario para Editor

// TODO: Cambiar 'BlockListerPlugin' por el namespace real si es diferente.
[assembly: ExtensionApplication(typeof(BlockListerPlugin.App))]

namespace BlockListerPlugin
{
    public class App : IExtensionApplication
    {
        public void Initialize()
        {
            Editor? ed = Application.DocumentManager.MdiActiveDocument?.Editor;
            ed?.WriteMessage("\nBlockListerPlugin cargado. Use el comando ShowBlockLister para mostrar la paleta.\n");
            // Aquí se podrían inicializar recursos o suscribirse a eventos globales si es necesario.
            // Por ejemplo, mostrar la paleta automáticamente al cargar:
            // UI.BlockListerPalette.Show(); 
        }

        public void Terminate()
        {
            // Código de limpieza al descargar el plugin.
            // Por ejemplo, desuscribirse de eventos globales.
            Editor? ed = Application.DocumentManager.MdiActiveDocument?.Editor;
            ed?.WriteMessage("\nBlockListerPlugin descargado.\n");
        }
    }
}