using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Testalonia._private.Popups;
using Testalonia._private.Windows;

namespace Testalonia._private.Pictures;

///<summary>Draws windows and popups together, where they are. Avalonia's headless platform draws each of them alone.</summary>
sealed class Painter(WindowManager windows, OpenPopups popups)
{
   static readonly IBrush Background = new SolidColorBrush(Color.FromRgb(0x30, 0x30, 0x30)).ToImmutable();
   static readonly IPen WindowOutline = new Pen(Brushes.DimGray).ToImmutable();

   public Bitmap PaintDesktop()
   {
      var shown = windows.ShownFromFront.Where(it => it.IsOnScreen).Reverse().ToList();
      var topLevels = shown.SelectMany(it => WithPopups(it.Window)).ToList();
      return topLevels.Count == 0 ? Paint([], new PixelRect(0, 0, 1, 1), Background) : Paint(topLevels, GetArea(topLevels), Background);
   }

   public Bitmap PaintWindow(Window window)
   {
      if(windows.Find(window) is not { IsOnScreen: true }) throw new InvalidOperationException("There is no picture of a window that isn't shown, or is minimized.");
      var topLevels = WithPopups(window).ToList();
      return topLevels.Count == 1 ? CaptureFrame(window) : Paint(topLevels, GetArea(topLevels), background: null);
   }

   IEnumerable<TopLevel> WithPopups(Window window) => popups.Over(window).Select(it => it.Root).Prepend<TopLevel>(window);

   static RenderTargetBitmap Paint(IReadOnlyList<TopLevel> topLevels, PixelRect area, IBrush? background)
   {
#pragma warning disable CA2000 // Whoever asked for the picture disposes it.
      var picture = new RenderTargetBitmap(area.Size);
#pragma warning restore CA2000
      using var drawing = picture.CreateDrawingContext();
      if(background is not null) drawing.FillRectangle(background, new Rect(area.Size.ToSize(1)));
      foreach(var topLevel in topLevels)
      {
         var bounds = GetBounds(topLevel).Translate(new PixelVector(-area.X, -area.Y)).ToRect(1);
         using var frame = CaptureFrame(topLevel);
         drawing.DrawImage(frame, bounds);
         if(background is not null && topLevel is Window) drawing.DrawRectangle(null, WindowOutline, bounds);
      }

      return picture;
   }

   static WriteableBitmap CaptureFrame(TopLevel topLevel) => topLevel.CaptureRenderedFrame() ?? throw new InvalidOperationException($"{topLevel.GetType().Name} has drawn nothing.");

   static PixelRect GetArea(IReadOnlyList<TopLevel> topLevels) => topLevels.Select(GetBounds).Aggregate((area, bounds) => area.Union(bounds));

   static PixelRect GetBounds(TopLevel topLevel) => new(topLevel.PointToScreen(default), PixelSize.FromSize(topLevel.ClientSize, topLevel.RenderScaling));
}
