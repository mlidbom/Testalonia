using System.ComponentModel;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>The functions of Windows that the recorder uses. A window is specified by its handle.</summary>
static unsafe partial class User32
{
   ///<exception cref="Win32Exception">Windows rejected the call.</exception>
   public static void SetCursorPosition(PixelPoint position)
   {
      if(!SetCursorPos(position.X, position.Y)) throw new Win32Exception();
   }

   ///<exception cref="Win32Exception">Windows rejected the call.</exception>
   public static void Send(Input input)
   {
      if(SendInput(1, &input, sizeof(Input)) != 1) throw new Win32Exception();
   }

   public static TitleBarInfo GetTitleBarInfo(nint window)
   {
      const uint getTitleBarInfoEx = 0x033F; // WM_GETTITLEBARINFOEX
      var titleBar = new TitleBarInfo { Size = sizeof(TitleBarInfo) };
      SendMessage(window, getTitleBarInfoEx, 0, (nint)(&titleBar));
      return titleBar;
   }

   ///<summary>Restores a minimized window, as a click on its taskbar button does.</summary>
   public static void Restore(nint window)
   {
      const uint systemCommand = 0x0112; // WM_SYSCOMMAND
      const nint restore = 0xF120;       // SC_RESTORE
      PostMessage(window, systemCommand, restore, 0);
   }

   ///<summary>Returns the color that the screen displays at <paramref name="position"/>.</summary>
   ///<exception cref="Win32Exception">Windows rejected a call.</exception>
   public static Color GetScreenColor(PixelPoint position)
   {
      var screen = GetDC(0);
      if(screen == 0) throw new Win32Exception("Windows did not return the device context of the screen.");
      try
      {
         return Gdi32.GetColor(screen, position);
      }
      finally
      {
         _ = ReleaseDC(0, screen);
      }
   }

   ///<returns>Whether Windows brought the window to the front.</returns>
   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   public static partial bool SetForegroundWindow(nint window);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint SendInput(uint count, Input* inputs, int size);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetCursorPos(int x, int y);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint GetDC(nint window);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial int ReleaseDC(nint window, nint deviceContext);

   [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);

   [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}
