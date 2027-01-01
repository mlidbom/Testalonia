using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;

namespace Testalonia.DesktopScenarios;

///<summary>A rectangle that counts how often Avalonia draws it. <see cref="Render"/> doesn't draw it, but only records what has to be drawn.</summary>
public class DrawingCounter : Control
{
   ///<summary>The color of the rectangle. A change makes a new drawing necessary.</summary>
   public Color Color
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
      }
   }

   public int DrawingCount { get; private set; }

   ///<summary>Raised on the UI thread each time Avalonia draws the rectangle.</summary>
   public event EventHandler? Drawn;

   public override void Render(DrawingContext context)
   {
      var bounds = new Rect(Bounds.Size);
      context.FillRectangle(new SolidColorBrush(Color), bounds);
#pragma warning disable CA2000 // Avalonia disposes the operation.
      context.Custom(new CountingOperation(this, bounds));
#pragma warning restore CA2000
   }

   ///<summary>Draws nothing. Avalonia executes it when it draws the rectangle.</summary>
   sealed class CountingOperation(DrawingCounter counter, Rect bounds) : ICustomDrawOperation
   {
      public Rect Bounds => bounds;

      public void Render(ImmediateDrawingContext context)
      {
         counter.DrawingCount++;
         counter.Drawn?.Invoke(counter, EventArgs.Empty);
      }

      public bool HitTest(Point p) => false;
      public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);
      public void Dispose() {}
   }
}
