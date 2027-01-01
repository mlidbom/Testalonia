using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaBX.MediaBX.ImagingBX;

static class WriteableBitmapBX
{
   extension(WriteableBitmap @this)
   {
      ///<summary>Copies the bitmap. The copy has the same pixel data, which is not converted to <paramref name="alphaFormat"/>.</summary>
      public WriteableBitmap CopyWithAlphaFormat(AlphaFormat alphaFormat)
      {
         using var pixels = @this.Lock();
         return new WriteableBitmap(pixels.Format, alphaFormat, pixels.Address, pixels.Size, pixels.Dpi, pixels.RowBytes);
      }
   }
}
