using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;

public static class BitmapBX
{
   extension(Bitmap @this)
   {
      public Color GetColorAt(int x, int y) => @this.ReadPixels(it => it.GetColorAt(x, y));

      ///<summary>The positions of the pixels that have another color in <paramref name="other"/>, a bitmap of the same size.</summary>
      public IReadOnlyList<PixelPoint> GetPixelsThatDifferFrom(Bitmap other) => @this.ReadPixels(pixels => other.ReadPixels<IReadOnlyList<PixelPoint>>(otherPixels =>
      [
         ..from y in Enumerable.Range(0, pixels.Size.Height)
           from x in Enumerable.Range(0, pixels.Size.Width)
           where pixels.GetColorAt(x, y) != otherPixels.GetColorAt(x, y)
           select new PixelPoint(x, y)
      ]));

      TResult ReadPixels<TResult>(Func<ILockedFramebuffer, TResult> read)
      {
         using var copy = new WriteableBitmap(@this.PixelSize, @this.Dpi, PixelFormat.Bgra8888, AlphaFormat.Unpremul);
         using var pixels = copy.Lock();
         @this.CopyPixels(pixels);
         return read(pixels);
      }
   }

   extension(ILockedFramebuffer @this)
   {
      unsafe Color GetColorAt(int x, int y) => Color.FromUInt32(*(uint*)(@this.Address + y * @this.RowBytes + x * sizeof(uint)));
   }
}
