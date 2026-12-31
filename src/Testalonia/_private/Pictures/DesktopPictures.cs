using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Testalonia._private.Threading;

namespace Testalonia._private.Pictures;

///<summary>Takes pictures of the desktop and its windows, and saves them in the folder for them.</summary>
///<param name="painter">Draws them.</param>
///<param name="uiThread">The thread that the windows live on.</param>
///<param name="folder">Where they are saved.</param>
///<param name="isAvailable">Whether the application draws anything at all.</param>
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
      if(!isAvailable) throw new InvalidOperationException("There are no pictures, because the application draws nothing. Configure a rendering subsystem before the desktop: AppBuilder.Configure<App>().UseSkia().");
      uiThread.Settle();
      return paint();
   });

   string Save(Func<Bitmap> capture, string name) => uiThread.Run(() =>
   {
      using var picture = capture();
      return PictureFile.Save(picture, folder, name);
   });
}
