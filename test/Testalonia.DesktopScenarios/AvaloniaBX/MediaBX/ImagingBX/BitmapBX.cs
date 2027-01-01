using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;

public static class BitmapBX
{
   extension(Bitmap @this)
   {
      public unsafe Color GetColorAt(int x, int y)
      {
         using var copy = new WriteableBitmap(@this.PixelSize, @this.Dpi, PixelFormat.Bgra8888, AlphaFormat.Unpremul);
         using var pixels = copy.Lock();
         @this.CopyPixels(pixels);
         return Color.FromUInt32(*(uint*)(pixels.Address + y * pixels.RowBytes + x * sizeof(uint)));
      }
   }
}
