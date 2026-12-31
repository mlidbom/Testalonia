using System.Runtime.InteropServices;
using Avalonia;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>RECT.</summary>
[StructLayout(LayoutKind.Sequential)]
struct Rectangle
{
   public int Left, Top, Right, Bottom;

   public readonly PixelPoint Center => new((Left + Right) / 2, (Top + Bottom) / 2);
}
