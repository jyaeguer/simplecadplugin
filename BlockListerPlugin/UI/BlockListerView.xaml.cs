using System.Windows.Controls;

namespace BlockListerPlugin.UI
{
    /// <summary>
    /// Lógica de interacción para BlockListerView.xaml
    /// </summary>
    public partial class BlockListerView : UserControl
    {
        public BlockListerView()
        {
            InitializeComponent();
            this.DataContext = new BlockListerViewModel();
            // La carga inicial ya se hace en el constructor del ViewModel,
            // pero si se quisiera llamar explícitamente o una versión async:
            // ((BlockListerViewModel)this.DataContext).LoadBlocks();
        }
    }
}