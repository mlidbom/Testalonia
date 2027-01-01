using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaBX;

namespace Testalonia._private.Input;

///<summary>An ancestor cuts off a part of a control at one side, such as a list in which the control is partly or entirely scrolled out of view.</summary>
///<param name="Ancestor">The ancestor.</param>
///<param name="Direction">The <see cref="WheelDirection"/> that brings more of the control into view.</param>
sealed record Clipping(Control Ancestor, Vector Direction)
{
   public Orientation Orientation => Direction.X == 0 ? Orientation.Vertical : Orientation.Horizontal;

   ///<summary>The clippings of <paramref name="control"/>, from the innermost ancestor to the outermost.</summary>
   public static IEnumerable<Clipping> FindAll(Control control) => control.GetVisualAncestors().OfType<Control>().Where(it => it.ClipToBounds || it is TopLevel).SelectMany(it => FindAll(control, it));

   static IEnumerable<Clipping> FindAll(Control control, Control ancestor)
   {
      if(ancestor.TransformToVisual(control) is not {} transform) yield break;
      var visibleArea = ancestor.LocalBounds.TransformToAABB(transform);
      var bounds = control.LocalBounds;
      if(FindDirection(bounds.Top, bounds.Bottom, visibleArea.Top, visibleArea.Bottom, WheelDirection.Up, WheelDirection.Down) is {} vertical) yield return new Clipping(ancestor, vertical);
      if(FindDirection(bounds.Left, bounds.Right, visibleArea.Left, visibleArea.Right, WheelDirection.Left, WheelDirection.Right) is {} horizontal) yield return new Clipping(ancestor, horizontal);
   }

   ///<summary>Null when the control is entirely in the visible area, or fills it, so that scrolling cannot bring more of the control into view.</summary>
   static Vector? FindDirection(double start, double end, double visibleStart, double visibleEnd, Vector towardsStart, Vector towardsEnd)
   {
      const double tolerance = 0.5; // Layout rounding.
      var (hiddenAtStart, hiddenAtEnd) = (visibleStart - start, end - visibleEnd);
      if(hiddenAtStart > tolerance && hiddenAtEnd < -tolerance) return towardsStart;
      if(hiddenAtEnd > tolerance && hiddenAtStart < -tolerance) return towardsEnd;
      return null;
   }
}
