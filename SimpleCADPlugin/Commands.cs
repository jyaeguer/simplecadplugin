using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using System.Windows.Forms.Integration;
using System.Windows.Forms;
using SimpleCADPlugin.UI;
using System;
using System.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using System.Runtime.Versioning;

namespace SimpleCADPlugin
{
    public class Commands
    {
        private static PaletteSet? _paletteSet;

        [CommandMethod("ShowSimpleCAD")]
        [SupportedOSPlatform("windows")]
        public void ShowSimpleCAD()
        {
            if (_paletteSet == null)
            {
                using (Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager.MdiActiveDocument.LockDocument())
                {
                    var chatView = new SimpleCADView();
                    chatView.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    chatView.Arrange(new Rect(new Point(0, 0), chatView.DesiredSize));
                    chatView.UpdateLayout();

                    var host = new ElementHost { Child = chatView, Dock = DockStyle.Fill };
                    _paletteSet = new PaletteSet("SimpleCAD - AI Assistant")
                    {
                        DockEnabled = (DockSides.Left | DockSides.Right),
                        Style = PaletteSetStyles.ShowPropertiesMenu | PaletteSetStyles.ShowAutoHideButton | PaletteSetStyles.ShowCloseButton,
                        MinimumSize = new System.Drawing.Size(350, 500),
                        Size = new System.Drawing.Size(450, 700)
                    };
                    _paletteSet.Add("Chat", host);
                    _paletteSet.Dock = DockSides.Right;
                    
                    if (!_paletteSet.Visible)
                    {
                        _paletteSet.Visible = true;
                    }
                }
            }
            else
            {
                _paletteSet.Visible = true;
            }
        }
    }
}