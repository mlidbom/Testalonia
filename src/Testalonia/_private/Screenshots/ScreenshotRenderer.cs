using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.AvaloniaBX.MediaBX.ImagingBX;
using Testalonia._private.Rendering;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;
using Testalonia._private.Windows;

namespace Testalonia._private.Screenshots;

///<summary>Renders windows and popups into one screenshot, at their positions on the screen. Avalonia's headless platform renders each of them separately.</summary>
sealed class ScreenshotRenderer(WindowManager windows, TopLevelStack topLevels, UiThread uiThread, WindowRendering rendering)
{
   static readonly IBrush Background = new SolidColorBrush(Color.FromRgb(0x30, 0x30, 0x30)).ToImmutable();
   static readonly IPen WindowOutline = new Pen(Brushes.DimGray).ToImmutable();

   public Bitmap RenderDesktop()
   {
      var shownTopLevels = topLevels.TopLevelsBackToFront.ToList();
      DrawEntirely(shownTopLevels);
      var area = shownTopLevels.Count == 0 ? new PixelRect(0, 0, 1, 1) : GetArea(shownTopLevels);
      return Render(area, context =>
      {
         context.FillRectangle(Background, new Rect(area.Size.ToSize(1)));
         foreach(var topLevel in shownTopLevels)
         {
            Draw(topLevel, context, area);
            if(topLevel is Window) context.DrawRectangle(null, WindowOutline, GetBounds(topLevel, area));
         }
      });
   }

   public Bitmap RenderWindow(Window window)
   {
      if(windows.Find(window) is not { IsOnScreen: true }) throw new InvalidOperationException("The screenshot cannot be captured: the window is not shown, or it or its owner is minimized.");
      var shownTopLevels = topLevels.GetWindowAndPopups(window).ToList();
      DrawEntirely(shownTopLevels);
      if(shownTopLevels.Count == 1) return CopyFrame(window);
      var area = GetArea(shownTopLevels);
      return Render(area, context => shownTopLevels.ForEach(it => Draw(it, context, area)));
   }

   ///<summary>
   /// Draws <paramref name="shownTopLevels"/> entirely, in a single frame that contains all changes of the application until then.<br/>
   /// Otherwise, Avalonia draws only the part that has changed since the previous frame. An antialiased edge that crosses the border of that part then gets slightly different colors, and two screenshots of the same state can differ.
   ///</summary>
   void DrawEntirely(List<TopLevel> shownTopLevels)
   {
      shownTopLevels.ForEach(it => it.RequestFullRedraw());
      uiThread.RunUntilIdle(); // Avalonia's compositor receives the request and the changes, but draws nothing yet.
      rendering.RunResumed(() => AvaloniaHeadlessPlatform.ForceRenderTimerTick());
   }

   static RenderTargetBitmap Render(PixelRect area, Action<DrawingContext> draw)
   {
#pragma warning disable CA2000 // The caller disposes the screenshot.
      var screenshot = new RenderTargetBitmap(area.Size);
#pragma warning restore CA2000
      using var context = screenshot.CreateDrawingContext();
      draw(context);
      return screenshot;
   }

   static void Draw(TopLevel topLevel, DrawingContext context, PixelRect area)
   {
      using var frame = CopyFrame(topLevel);
      context.DrawImage(frame, GetBounds(topLevel, area));
   }

   ///<summary>
   /// Copies the last frame of <paramref name="topLevel"/> with its transparent pixels.<br/>
   /// Avalonia's headless platform renders them, but returns a bitmap with <see cref="AlphaFormat.Opaque"/>. Drawn into a screenshot, its transparent pixels would replace what is behind them.
   ///</summary>
   static WriteableBitmap CopyFrame(TopLevel topLevel)
   {
      using var opaqueFrame = topLevel.GetLastRenderedFrame() ?? throw new InvalidOperationException($"The screenshot cannot be captured: {topLevel.GetType().Name} has not rendered a frame.");
      return opaqueFrame.CopyWithAlphaFormat(AlphaFormat.Premul);
   }

   static PixelRect GetArea(IEnumerable<TopLevel> shownTopLevels) => shownTopLevels.Select(it => it.ScreenBounds).Aggregate((area, bounds) => area.Union(bounds));

   ///<summary>The bounds of <paramref name="topLevel"/> in a screenshot of <paramref name="area"/>.</summary>
   static Rect GetBounds(TopLevel topLevel, PixelRect area) => topLevel.ScreenBounds.Translate(new PixelVector(-area.X, -area.Y)).ToRect(1);
}
