using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.TopLevels;
using Testalonia._private.Windows;

namespace Testalonia._private.Pictures;

///<summary>Renders windows and popups into one picture, at their positions on the screen. Avalonia's headless platform renders each of them separately.</summary>
sealed class Painter(WindowManager windows, TopLevelStack topLevels)
{
   static readonly IBrush Background = new SolidColorBrush(Color.FromRgb(0x30, 0x30, 0x30)).ToImmutable();
   static readonly IPen WindowOutline = new Pen(Brushes.DimGray).ToImmutable();

   public Bitmap PaintDesktop()
   {
      var shown = topLevels.FromBack.ToList();
      var area = shown.Count == 0 ? new PixelRect(0, 0, 1, 1) : GetArea(shown);
      return Paint(area, drawing =>
      {
         drawing.FillRectangle(Background, new Rect(area.Size.ToSize(1)));
         foreach(var topLevel in shown)
         {
            Draw(topLevel, drawing, area);
            if(topLevel is Window) drawing.DrawRectangle(null, WindowOutline, GetBounds(topLevel, area));
         }
      });
   }

   public Bitmap PaintWindow(Window window)
   {
      if(windows.Find(window) is not { IsOnScreen: true }) throw new InvalidOperationException("The picture cannot be captured: the window is not shown, or it or its owner is minimized.");
      var shown = topLevels.GetWithPopups(window).ToList();
      if(shown.Count == 1) return CaptureFrame(window);
      var area = GetArea(shown);
      return Paint(area, drawing => shown.ForEach(it => Draw(it, drawing, area)));
   }

   static RenderTargetBitmap Paint(PixelRect area, Action<DrawingContext> draw)
   {
#pragma warning disable CA2000 // The caller disposes the picture.
      var picture = new RenderTargetBitmap(area.Size);
#pragma warning restore CA2000
      using var drawing = picture.CreateDrawingContext();
      draw(drawing);
      return picture;
   }

   static void Draw(TopLevel topLevel, DrawingContext drawing, PixelRect area)
   {
      using var frame = CaptureFrame(topLevel);
      drawing.DrawImage(frame, GetBounds(topLevel, area));
   }

   static WriteableBitmap CaptureFrame(TopLevel topLevel) => topLevel.CaptureRenderedFrame() ?? throw new InvalidOperationException($"The picture cannot be captured: {topLevel.GetType().Name} has not rendered a frame.");

   static PixelRect GetArea(IEnumerable<TopLevel> shown) => shown.Select(it => it.ScreenBounds).Aggregate((area, bounds) => area.Union(bounds));

   ///<summary>The bounds of <paramref name="topLevel"/> in a picture of <paramref name="area"/>.</summary>
   static Rect GetBounds(TopLevel topLevel, PixelRect area) => topLevel.ScreenBounds.Translate(new PixelVector(-area.X, -area.Y)).ToRect(1);
}
