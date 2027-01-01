using System.Runtime.InteropServices;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>TITLEBARINFOEX: the bounds of the title bar of a window and of its buttons on the screen.</summary>
[StructLayout(LayoutKind.Sequential)]
unsafe struct TitleBarInfo
{
   public int Size;
   public Rectangle Bounds;
   public fixed uint States[6];
   public Rectangle TitleBar, Reserved, MinimizeButton, MaximizeButton, HelpButton, CloseButton;
}
