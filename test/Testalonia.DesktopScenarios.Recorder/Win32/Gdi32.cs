using System.ComponentModel;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

static partial class Gdi32
{
   ///<exception cref="Win32Exception">Windows rejected the call, for example because <paramref name="position"/> is outside <paramref name="deviceContext"/>.</exception>
   public static Color GetColor(nint deviceContext, PixelPoint position)
   {
      const uint invalidColor = 0xFFFFFFFF; // CLR_INVALID
      var color = GetPixel(deviceContext, position.X, position.Y); // COLORREF: 0x00BBGGRR
      if(color == invalidColor) throw new Win32Exception($"Windows did not return the color at {position}.");
      return Color.FromRgb((byte)color, (byte)(color >> 8), (byte)(color >> 16));
   }

   [LibraryImport("gdi32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint GetPixel(nint deviceContext, int x, int y);
}
