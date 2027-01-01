using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>A white rectangle with rounded corners on a black background. Avalonia can be made to redraw one of the corners, which doesn't change what is visible.</summary>
public class RoundedRectangle : Panel
{
   ///<summary>Covers a part of the upper left corner.</summary>
   readonly Border _invisibleSquare = new() { Background = Brushes.Transparent, Width = 50, Height = 50, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };

   public RoundedRectangle()
   {
      Background = Brushes.Black;
      Children.Add(new Border { Background = Brushes.White, CornerRadius = new(40), Margin = new(20) });
      Children.Add(_invisibleSquare);
   }

   ///<summary>Makes Avalonia redraw a part of the upper left corner with the next frame.</summary>
   public void RequestRedrawOfCorner() => _invisibleSquare.InvalidateVisual();
}
