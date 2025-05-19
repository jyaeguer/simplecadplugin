using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input; // Para ICommand
using BlockListerPlugin.Core; // Para BlockInfo y BlockManager
using Autodesk.AutoCAD.ApplicationServices; // Para Application y Document
using Autodesk.AutoCAD.DatabaseServices; // Para Database

namespace BlockListerPlugin.UI
{
    public class BlockListerViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<BlockInfo> _blocks;
        private BlockManager _blockManager;

        public ObservableCollection<BlockInfo> Blocks
        {
            get { return _blocks; }
            set
            {
                _blocks = value;
                OnPropertyChanged();
            }
        }

        // Opcional: Comando para refrescar
        // public ICommand RefreshCommand { get; private set; }

        public BlockListerViewModel()
        {
            _blocks = new ObservableCollection<BlockInfo>();
            _blockManager = new BlockManager();
            // RefreshCommand = new RelayCommand(LoadBlocks); // Ejemplo si se usa RelayCommand
            // LoadBlocks(); // Carga inicial - Se llamará desde la paleta cuando sea visible
        }

        public void LoadBlocks()
        {
            // Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage($"\n[VIEWMODEL_DEBUG] LoadBlocks CALLED (Thread: {System.Threading.Thread.CurrentThread.ManagedThreadId})");
            Blocks.Clear();
            Document? doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            Database db = doc.Database;
            var blockInfos = _blockManager.GetBlockCounts(db);
            foreach (var info in blockInfos)
            {
                Blocks.Add(info);
            }
        }

        // TODO: Implementar LoadBlocksAsync si se requiere carga asíncrona,
        // lo cual es bueno para UI responsiva, pero requiere manejo de hilos con Dispatcher.
        // public async Task LoadBlocksAsync() { ... }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Clase auxiliar RelayCommand (ejemplo simple, podría estar en otro archivo)
        // public class RelayCommand : ICommand
        // {
        //     private Action _execute;
        //     private Func<bool>? _canExecute;
        //     public event EventHandler? CanExecuteChanged;
        //     public RelayCommand(Action execute, Func<bool>? canExecute = null)
        //     {
        //         _execute = execute;
        //         _canExecute = canExecute;
        //     }
        //     public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();
        //     public void Execute(object? parameter) => _execute();
        //     public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        // }
    }
}