using System.Windows.Media;

namespace BlockListerPlugin.Core
{
    public class BlockInfo
    {
        public string? Name { get; set; } // Permitir nulo temporalmente, se ajustará según la lógica
        public int Count { get; set; }
        public ImageSource? IconImageSource { get; set; }
    }
}