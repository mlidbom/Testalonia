using Avalonia;
using Avalonia.Controls;

namespace Testalonia._private.Input;

///<summary>A position that the mouse pointer can reach.</summary>
///<param name="TopLevel">The window or popup.</param>
///<param name="Point">The position in <paramref name="TopLevel"/>.</param>
sealed record MouseTarget(TopLevel TopLevel, Point Point)
{
   ///<summary>The position on the screen.</summary>
   public PixelPoint Position => TopLevel.PointToScreen(Point);
}
