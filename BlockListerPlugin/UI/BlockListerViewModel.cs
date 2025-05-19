using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input; // Para ICommand
using BlockListerPlugin.Core; // Para BlockInfo y BlockManager
using Autodesk.AutoCAD.ApplicationServices; // Para Application y Document
using Autodesk.AutoCAD.DatabaseServices; // Para Database
using System.Windows.Data; // Para ICollectionView, CollectionViewSource
using System.Linq; // Para LINQ

namespace BlockListerPlugin.UI
{
    public enum NumericFilterCondition
    {
        None,
        Equals,
        NotEquals,
        GreaterThan,
        LessThan,
        GreaterThanOrEquals,
        LessThanOrEquals,
        Between
    }

    public class SelectableItemViewModel<T> : INotifyPropertyChanged
    {
        private bool _isSelected;
        private T _itemValue; // Renombrado para evitar conflicto con la propiedad Item

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                    // Potentially trigger a filter refresh if this VM is part of a filter criteria
                    ParentViewModel?.RefreshFilteredView();
                }
            }
        }

        public T ItemValue => _itemValue;

        // Referencia al ViewModel padre para notificar cambios
        public BlockListerViewModel? ParentViewModel { get; set; }

        public SelectableItemViewModel(T item, BlockListerViewModel? parent = null, bool isSelected = false)
        {
            _itemValue = item;
            _isSelected = isSelected;
            ParentViewModel = parent;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


    public class BlockListerViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<BlockInfo> _blocks;
        private BlockManager _blockManager;

        public ObservableCollection<BlockInfo> Blocks { get; }

        public ICollectionView FilteredAndSortedBlocks { get; private set; }

        #region Filter Properties

        private string _nameSearchText = string.Empty;
        public string NameSearchText
        {
            get => _nameSearchText;
            set
            {
                if (_nameSearchText != value)
                {
                    _nameSearchText = value;
                    OnPropertyChanged();
                    RefreshFilteredView();
                }
            }
        }

        private ObservableCollection<SelectableItemViewModel<string>> _availableBlockNames;
        public ObservableCollection<SelectableItemViewModel<string>> AvailableBlockNames
        {
            get => _availableBlockNames;
            private set // Private setter para control interno
            {
                _availableBlockNames = value;
                OnPropertyChanged();
            }
        }


        private NumericFilterCondition _quantityFilterCondition = NumericFilterCondition.None;
        public NumericFilterCondition QuantityFilterCondition
        {
            get => _quantityFilterCondition;
            set
            {
                if (_quantityFilterCondition != value)
                {
                    _quantityFilterCondition = value;
                    OnPropertyChanged();
                    RefreshFilteredView();
                }
            }
        }

        private double? _quantityFilterValue1;
        public double? QuantityFilterValue1
        {
            get => _quantityFilterValue1;
            set
            {
                if (_quantityFilterValue1 != value)
                {
                    _quantityFilterValue1 = value;
                    OnPropertyChanged();
                    RefreshFilteredView();
                }
            }
        }

        private double? _quantityFilterValue2;
        public double? QuantityFilterValue2
        {
            get => _quantityFilterValue2;
            set
            {
                if (_quantityFilterValue2 != value)
                {
                    _quantityFilterValue2 = value;
                    OnPropertyChanged();
                    RefreshFilteredView();
                }
            }
        }

        #endregion

        #region Sort Properties

        private ListSortDirection? _nameSortDirection;
        public ListSortDirection? NameSortDirection
        {
            get => _nameSortDirection;
            set
            {
                if (_nameSortDirection != value)
                {
                    _nameSortDirection = value;
                    OnPropertyChanged();
                    ApplySort();
                }
            }
        }

        private ListSortDirection? _quantitySortDirection;
        public ListSortDirection? QuantitySortDirection
        {
            get => _quantitySortDirection;
            set
            {
                if (_quantitySortDirection != value)
                {
                    _quantitySortDirection = value;
                    OnPropertyChanged();
                    ApplySort();
                }
            }
        }

        #endregion


        public BlockListerViewModel()
        {
            _blocks = new ObservableCollection<BlockInfo>();
            Blocks = _blocks; // Exponer la colección original también si es necesario, o solo la filtrada
            _blockManager = new BlockManager();
            _availableBlockNames = new ObservableCollection<SelectableItemViewModel<string>>();

            FilteredAndSortedBlocks = CollectionViewSource.GetDefaultView(Blocks);
            FilteredAndSortedBlocks.Filter = BlockFilterPredicate;
            // La ordenación se aplicará a través de ApplySort()
        }

        public void LoadBlocks()
        {
            Blocks.Clear();
            Document? doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                UpdateAvailableBlockNames(); // Limpiar nombres disponibles si no hay documento
                RefreshFilteredView();
                return;
            }

            Database db = doc.Database;
            var blockInfos = _blockManager.GetBlockCounts(db);
            foreach (var info in blockInfos)
            {
                Blocks.Add(info);
            }
            UpdateAvailableBlockNames();
            RefreshFilteredView(); // Refrescar la vista después de cargar y actualizar nombres
        }

        private void UpdateAvailableBlockNames()
        {
            var currentSelectedNames = AvailableBlockNames
                                       .Where(s => s.IsSelected)
                                       .Select(s => s.ItemValue)
                                       .ToHashSet();

            AvailableBlockNames.Clear();
            var distinctNames = Blocks.Select(b => b.Name).Distinct().OrderBy(name => name);
            foreach (var name in distinctNames)
            {
                AvailableBlockNames.Add(new SelectableItemViewModel<string>(name, this, currentSelectedNames.Contains(name)));
            }
        }
        
        internal void RefreshFilteredView() // internal para que SelectableItemViewModel pueda llamarlo
        {
            FilteredAndSortedBlocks?.Refresh();
        }

        private bool BlockFilterPredicate(object item)
        {
            if (item is not BlockInfo blockInfo) return false;

            // Filtro por Nombre (Búsqueda de Texto)
            if (!string.IsNullOrWhiteSpace(NameSearchText) &&
                (blockInfo.Name == null || !blockInfo.Name.ToLowerInvariant().Contains(NameSearchText.ToLowerInvariant())))
            {
                return false;
            }

            // Filtro por Nombre (Selección Múltiple de la Lista)
            var selectedNames = AvailableBlockNames.Where(s => s.IsSelected).Select(s => s.ItemValue).ToList();
            if (selectedNames.Any() && (blockInfo.Name == null || !selectedNames.Contains(blockInfo.Name)))
            {
                return false;
            }
            
            // Filtro por Cantidad
            if (QuantityFilterCondition != NumericFilterCondition.None)
            {
                if (!QuantityFilterValue1.HasValue) return true; // Si no hay valor, no se aplica el filtro (o podría ser false)

                switch (QuantityFilterCondition)
                {
                    case NumericFilterCondition.Equals:
                        if (blockInfo.Count != QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.NotEquals:
                        if (blockInfo.Count == QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.GreaterThan:
                        if (blockInfo.Count <= QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.LessThan:
                        if (blockInfo.Count >= QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.GreaterThanOrEquals:
                        if (blockInfo.Count < QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.LessThanOrEquals:
                        if (blockInfo.Count > QuantityFilterValue1.Value) return false;
                        break;
                    case NumericFilterCondition.Between:
                        if (!QuantityFilterValue2.HasValue ||
                            blockInfo.Count < QuantityFilterValue1.Value ||
                            blockInfo.Count > QuantityFilterValue2.Value) return false;
                        break;
                }
            }

            return true; // Pasa todos los filtros
        }

        private void ApplySort()
        {
            if (FilteredAndSortedBlocks == null) return;

            using (FilteredAndSortedBlocks.DeferRefresh()) // Para mejor rendimiento al cambiar múltiples descripciones
            {
                FilteredAndSortedBlocks.SortDescriptions.Clear();

                if (NameSortDirection.HasValue)
                {
                    FilteredAndSortedBlocks.SortDescriptions.Add(new SortDescription(nameof(BlockInfo.Name), NameSortDirection.Value));
                }
                if (QuantitySortDirection.HasValue)
                {
                    FilteredAndSortedBlocks.SortDescriptions.Add(new SortDescription(nameof(BlockInfo.Count), QuantitySortDirection.Value));
                }
            }
            // El DeferRefresh() llama a Refresh() al salir del using si es necesario.
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}