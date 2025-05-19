using Autodesk.AutoCAD.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using System.Windows.Controls;
using System.Windows.Threading; // Para DispatcherTimer
using System; // Para EventArgs

namespace BlockListerPlugin.UI
{
    public class BlockListerPalette
    {
        private static PaletteSet? _paletteSet;
        private static BlockListerView? _blockListerViewInstance; // Para acceder al ViewModel
        private static Document? _currentDocumentForEvents;
        private static bool _isLoading = false;
        private static DispatcherTimer? _debounceTimer;
        private const int DebounceTimeMilliseconds = 500; // Medio segundo

        // Constructor privado
        private BlockListerPalette()
        {
            // ¡¡¡IMPORTANTE: REEMPLAZA ESTE GUID POR UNO REAL Y ÚNICO!!!
            // Ejemplo: new System.Guid("A1B2C3D4-E5F6-7890-1234-567890ABCDEF")
            _paletteSet = new PaletteSet("Lista de Bloques del Dibujo", new System.Guid("12345678-1234-1234-1234-1234567890ab")); // Reemplaza este GUID
            _paletteSet.MinimumSize = new System.Drawing.Size(300, 400);
            _paletteSet.StateChanged += PaletteSet_StateChanged; // Descomentado

            _blockListerViewInstance = new BlockListerView();
            _paletteSet.AddVisual("Bloques", _blockListerViewInstance);
        }

        
        private static void PaletteSet_StateChanged(object? sender, PaletteSetStateEventArgs e)
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] PaletteSet_StateChanged ENTRY - NewState: {e.NewState} (Value: {(int)e.NewState})");
            int newStateValue = (int)e.NewState; // Usar el valor entero para la comparación

            if (newStateValue == 0) // Corresponde a PaletteSetState.Visible o PaletteSetState.Show
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] StateChanged IS Visible/Show (Value: {newStateValue}). Subscribing and Refreshing.");
                SubscribeToDocumentEvents();
                RefreshBlockList();
            }
            else if (newStateValue == 1 || newStateValue == 2) // Corresponde a PaletteSetState.Hidden or PaletteSetState.Closed
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] StateChanged IS Hidden/Closed (Value: {newStateValue}). Unsubscribing.");
                UnsubscribeFromDocumentEvents();
            }
            else
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] StateChanged to UNHANDLED state: {e.NewState} (Value: {newStateValue})");
            }
        }

        public static void Show()
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] Show() called.");
            bool justCreated = false;
            if (_paletteSet == null)
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] Show() - _paletteSet is null, creating new instance.");
                new BlockListerPalette(); // Esto suscribe a StateChanged
                justCreated = true;
            }

            if (_paletteSet != null)
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] Show() - _paletteSet instance exists. Current Visible state: {_paletteSet.Visible}, justCreated: {justCreated}");
                
                if (!_paletteSet.Visible)
                {
                    // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] Show() - Palette not visible, setting Visible = true.");
                    _paletteSet.Visible = true; // Esto debería disparar StateChanged
                }
                
                // Si se acaba de crear y StateChanged no se disparó o no lo hizo a tiempo para la primera carga
                // (lo sabremos si RefreshBlockList no se llamó desde StateChanged),
                // esta llamada explícita es un fallback para asegurar la carga inicial.
                // Esto podría causar una doble carga si StateChanged SÍ funciona inmediatamente.
                // La meta es asegurar AL MENOS UNA carga.
                if (justCreated) // Restaurado para asegurar la carga inicial
                {
                     // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] Show() - justCreated is true. Explicitly calling Subscribe and Refresh for initial load assurance.");
                     SubscribeToDocumentEvents();
                     RefreshBlockList();
                }

                if (_paletteSet.Dock == DockSides.None)
                {
                     _paletteSet.Dock = DockSides.Right;
                }
            }
        }

        private static void SubscribeToDocumentEvents()
        {
            UnsubscribeFromDocumentEvents(); 

            _currentDocumentForEvents = Application.DocumentManager.MdiActiveDocument;
            if (_currentDocumentForEvents != null && !_currentDocumentForEvents.IsDisposed)
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nSubscribiendo a eventos de DB para: {_currentDocumentForEvents.Name}");
                _currentDocumentForEvents.Database.ObjectAppended += OnDatabaseObjectChanged;
                _currentDocumentForEvents.Database.ObjectErased += OnDatabaseObjectErased;
                _currentDocumentForEvents.Database.ObjectModified += OnDatabaseObjectChanged;
            }
            else
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nNo se pudo subscribir a eventos de DB: _currentDocumentForEvents es null o Disposed.");
            }
            Application.DocumentManager.DocumentActivated += OnDocumentActivated;
        }

        private static void UnsubscribeFromDocumentEvents()
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nIntentando desuscribir eventos de DB para: {_currentDocumentForEvents?.Name ?? "null"}");
            if (_currentDocumentForEvents != null && !_currentDocumentForEvents.IsDisposed)
            {
                try
                {
                    _currentDocumentForEvents.Database.ObjectAppended -= OnDatabaseObjectChanged;
                    _currentDocumentForEvents.Database.ObjectErased -= OnDatabaseObjectErased;
                    _currentDocumentForEvents.Database.ObjectModified -= OnDatabaseObjectChanged;
                    // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nEventos de DB desuscritos para: {_currentDocumentForEvents.Name}");
                }
                catch (System.Exception /*ex*/) // ex no se usa, advertencia CS0168
                {
                    // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nError al desuscribir eventos de DB: {ex.Message}");
                }
            }
            _currentDocumentForEvents = null;
            Application.DocumentManager.DocumentActivated -= OnDocumentActivated;
        }

        private static void InitializeDebounceTimer()
        {
            if (_debounceTimer == null)
            {
                _debounceTimer = new DispatcherTimer();
                _debounceTimer.Interval = TimeSpan.FromMilliseconds(DebounceTimeMilliseconds);
                _debounceTimer.Tick += DebounceTimer_Tick;
            }
        }

        private static void DebounceTimer_Tick(object? sender, EventArgs e)
        {
            _debounceTimer?.Stop();
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] DebounceTimer_Tick - Calling RefreshBlockList.");
            RefreshBlockList();
        }

        private static void RequestRefreshWithDebounce()
        {
            InitializeDebounceTimer();
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] RequestRefreshWithDebounce - Restarting debounce timer.");
            _debounceTimer?.Stop();
            _debounceTimer?.Start();
        }

        private static void OnDocumentActivated(object? sender, DocumentCollectionEventArgs e)
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nOnDocumentActivated: {e.Document?.Name}");
            SubscribeToDocumentEvents(); // Esto es importante para cambiar de documento
            RequestRefreshWithDebounce(); // Usar debounce para el refresh
        }

        private static void OnDatabaseObjectChanged(object? sender, ObjectEventArgs e)
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nOnDatabaseObjectChanged: {e.DBObject?.GetType().Name}");
            RequestRefreshWithDebounce();
        }

        private static void OnDatabaseObjectErased(object? sender, ObjectErasedEventArgs e)
        {
            // Application.DocumentManager.MdiActiveDocument?.Editor?.WriteMessage($"\nOnDatabaseObjectErased: {e.DBObject?.GetType().Name}, Erased: {e.Erased}");
            RequestRefreshWithDebounce();
        }
        
        private static void RefreshBlockList()
        {
            if (_isLoading)
            {
                // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] RefreshBlockList SKIPPED (already loading) (Thread: {System.Threading.Thread.CurrentThread.ManagedThreadId})");
                return;
            }
            _isLoading = true;
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] RefreshBlockList CALLED (Thread: {System.Threading.Thread.CurrentThread.ManagedThreadId})");
            
            if (_blockListerViewInstance?.DataContext is BlockListerViewModel viewModel)
            {
                _blockListerViewInstance.Dispatcher.Invoke(() =>
                {
                    viewModel.LoadBlocks();
                });
            }
            _isLoading = false;
            // Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[PALETTE_DEBUG] RefreshBlockList COMPLETED, _isLoading set to false (Thread: {System.Threading.Thread.CurrentThread.ManagedThreadId})");
        }
    } 
}