using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Testalonia._private.Threading;

namespace Testalonia._private.Pictures;

///<summary>Captures pictures of the desktop and its windows, and saves them.</summary>
///<param name="painter">Renders the pictures.</param>
///<param name="uiThread">The UI thread of the application.</param>
///<param name="folder">The folder in which pictures are saved.</param>
///<param name="isAvailable">Whether the application has a rendering subsystem, which pictures require.</param>
sealed class DesktopPictures(Painter painter, UiThread uiThread, string folder, bool isAvailable)
{
   public bool IsAvailable => isAvailable;

   public Bitmap Capture() => Capture(painter.PaintDesktop);

   public Bitmap Capture(Window window) => Capture(() => painter.PaintWindow(window));

   ///<returns>The full path of the file.</returns>
   public string Save(string name) => Save(Capture, name);

   ///<returns>The full path of the file.</returns>
   public string Save(Window window, string name) => Save(() => Capture(window), name);

   Bitmap Capture(Func<Bitmap> paint) => uiThread.Run(() =>
   {
      if(!isAvailable) throw new InvalidOperationException("Pictures cannot be captured: the application is configured without a rendering subsystem. Configure one, such as Skia, before the desktop: AppBuilder.Configure<App>().UseSkia().");
      uiThread.Settle();
      return paint();
   });

   string Save(Func<Bitmap> capture, string name) => uiThread.Run(() =>
   {
      using var picture = capture();
      return PictureFile.Save(picture, folder, name);
   });
}
