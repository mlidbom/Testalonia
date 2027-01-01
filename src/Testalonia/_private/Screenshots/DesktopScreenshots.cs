using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Testalonia._private.Rendering;
using Testalonia._private.Threading;

namespace Testalonia._private.Screenshots;

///<summary>Captures screenshots of the desktop and its windows, and saves them.</summary>
///<param name="renderer">Renders the screenshots.</param>
///<param name="uiThread">The UI thread of the application.</param>
///<param name="rendering">Resumed while a screenshot is captured.</param>
///<param name="animations">The animations that skip to their end before a screenshot. Null when a screenshot shows them as they are.</param>
///<param name="folder">The folder in which screenshots are saved.</param>
///<param name="isAvailable">Whether the application has a rendering subsystem, which screenshots require.</param>
sealed class DesktopScreenshots(ScreenshotRenderer renderer, UiThread uiThread, WindowRendering rendering, RunningAnimations? animations, string folder, bool isAvailable)
{
   public bool IsAvailable => isAvailable;

   public Bitmap Capture() => Capture(renderer.RenderDesktop);

   public Bitmap Capture(Window window) => Capture(() => renderer.RenderWindow(window));

   ///<returns>The full path of the file.</returns>
   public string Save(string name) => Save(Capture, name);

   ///<returns>The full path of the file.</returns>
   public string Save(Window window, string name) => Save(() => Capture(window), name);

   ///<summary>Saves a screenshot of the desktop as it is, without skipping the running animations.</summary>
   ///<returns>The full path of the file.</returns>
   public string SaveWithRunningAnimations(string name) => Save(() => Capture(renderer.RenderDesktop, skipAnimations: false), name);

   Bitmap Capture(Func<Bitmap> render, bool skipAnimations = true) => uiThread.Run(() =>
   {
      if(!isAvailable) throw new InvalidOperationException("Screenshots cannot be captured: the application is configured without a rendering subsystem. Configure one, such as Skia, before the desktop: AppBuilder.Configure<App>().UseSkia().");
      uiThread.RunUntilIdle();
      if(skipAnimations) animations?.SkipToEnd();
      return rendering.RunResumed(render);
   });

   string Save(Func<Bitmap> capture, string name) => uiThread.Run(() =>
   {
      using var screenshot = capture();
      return ScreenshotFile.Save(screenshot, folder, name);
   });
}
