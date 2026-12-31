using System.Runtime.InteropServices;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>TITLEBARINFOEX: where the title bar of a window and its buttons are on the screen.</summary>
[StructLayout(LayoutKind.Sequential)]
unsafe struct TitleBarInfo
{
   public int Size;
   public Rectangle Bounds;
   public fixed uint States[6];
   public Rectangle Itself, Reserved, MinimizeButton, MaximizeButton, HelpButton, CloseButton;
}
