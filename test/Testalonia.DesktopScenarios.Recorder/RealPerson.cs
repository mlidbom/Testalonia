using System.ComponentModel;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace Testalonia.DesktopScenarios.Recorder;

///<summary>A person who uses the real mouse and keyboard, on the desktop that is shown.</summary>
sealed unsafe partial class RealPerson : IPerson
{
   static readonly TimeSpan HardlyNoticeable = TimeSpan.FromMilliseconds(250);
   static readonly TimeSpan BetweenPressAndRelease = TimeSpan.FromMilliseconds(30);

   public void ClickCloseButton(Window window) => ClickTitleBar(window, TitleBar.CloseButton);
   public void ClickMinimizeButton(Window window) => ClickTitleBar(window, TitleBar.MinimizeButton);
   public void ClickMaximizeButton(Window window) => ClickTitleBar(window, TitleBar.MaximizeButton);

   public void Restore(Window window)
   {
      const nint restore = 0xF120;
      if(window.WindowState == WindowState.Minimized) PostMessage(HandleOf(window), 0x0112, restore, 0); // What the taskbar does.
      else ClickTitleBar(window, TitleBar.MaximizeButton);
   }

   public void SwitchTo(Window window)
   {
      if(!SetForegroundWindow(HandleOf(window))) throw new InvalidOperationException($"Windows refused to bring {window.Title} to the front.");
   }

   public void Click(Control control, MouseButton button = MouseButton.Left)
   {
      MoveMouseTo(control);
      Click(button);
   }

   public void ClickWhereItIs(Control control) => Click(control);

   public void TryTo(Action action) => action();

   public void MoveMouseTo(Control control)
   {
      var center = control.PointToScreen(new Rect(control.Bounds.Size).Center);
      MoveMouseTo(center.X, center.Y);
   }

   public void Press(PhysicalKey key)
   {
      ushort virtualKey = key switch
      {
         PhysicalKey.ArrowDown => 0x28,
         PhysicalKey.Enter     => 0x0D,
         PhysicalKey.Escape    => 0x1B,
         PhysicalKey.A         => 0x41,
         _                     => throw new ArgumentOutOfRangeException(nameof(key), key, "No scenario has needed it until now.")
      };
      const uint release = 2;
      SendBoth(new Input { Type = 1, Data = new InputData { Keyboard = new KeyboardInput { VirtualKey = virtualKey } } },
               new Input { Type = 1, Data = new InputData { Keyboard = new KeyboardInput { VirtualKey = virtualKey, Flags = release } } });
   }

   public void Wait() => Pump(HardlyNoticeable);

   static void Click(MouseButton button)
   {
      var (press, release) = button == MouseButton.Left ? (0x0002u, 0x0004u) : (0x0008u, 0x0010u);
      SendBoth(new Input { Data = new InputData { Mouse = new MouseInput { Flags = press } } }, new Input { Data = new InputData { Mouse = new MouseInput { Flags = release } } });
   }

   static void MoveMouseTo(int x, int y)
   {
      if(!SetCursorPos(x, y)) throw new Win32Exception();
      Pump(BetweenPressAndRelease);
   }

   static void ClickTitleBar(Window window, Func<TitleBar, Rectangle> button)
   {
      const uint getTitleBar = 0x033F;
      var titleBar = new TitleBar { Size = sizeof(TitleBar) };
      SendMessage(HandleOf(window), getTitleBar, 0, (nint)(&titleBar));
      var bounds = button(titleBar);
      MoveMouseTo((bounds.Left + bounds.Right) / 2, (bounds.Top + bounds.Bottom) / 2);
      Click(MouseButton.Left);
   }

   ///<summary>From another thread, because Windows runs a loop of its own on the UI thread from when a button of a title bar is pressed until it's released.</summary>
   static void SendBoth(Input press, Input release)
   {
      var frame = new DispatcherFrame();
      Task.Run(() =>
      {
         Send(press);
         Thread.Sleep(BetweenPressAndRelease);
         Send(release);
         Thread.Sleep(BetweenPressAndRelease);
         frame.Continue = false;
      });
      Dispatcher.UIThread.PushFrame(frame);
   }

   static void Send(Input input)
   {
      if(SendInput(1, &input, sizeof(Input)) != 1) throw new Win32Exception();
   }

   static void Pump(TimeSpan time)
   {
      var frame = new DispatcherFrame();
      DispatcherTimer.RunOnce(() => frame.Continue = false, time);
      Dispatcher.UIThread.PushFrame(frame);
   }

   static nint HandleOf(TopLevel topLevel) => topLevel.TryGetPlatformHandle()!.Handle;

   [StructLayout(LayoutKind.Sequential)]
   struct Rectangle
   {
      public int Left, Top, Right, Bottom;
   }

   ///<summary>TITLEBARINFOEX.</summary>
   [StructLayout(LayoutKind.Sequential)]
   struct TitleBar
   {
      public int Size;
      public Rectangle Bounds;
      public fixed uint States[6];
      public Rectangle Itself, Reserved, Minimize, Maximize, Help, Close;

      public static Rectangle CloseButton(TitleBar it) => it.Close;
      public static Rectangle MinimizeButton(TitleBar it) => it.Minimize;
      public static Rectangle MaximizeButton(TitleBar it) => it.Maximize;
   }

   [StructLayout(LayoutKind.Sequential)]
   struct Input
   {
      public uint Type;
      public InputData Data;
   }

   [StructLayout(LayoutKind.Explicit)]
   struct InputData
   {
      [FieldOffset(0)] public MouseInput Mouse;
      [FieldOffset(0)] public KeyboardInput Keyboard;
   }

   [StructLayout(LayoutKind.Sequential)]
   struct MouseInput
   {
      public int X, Y;
      public uint Data, Flags, Time;
      public nint ExtraInformation;
   }

   [StructLayout(LayoutKind.Sequential)]
   struct KeyboardInput
   {
      public ushort VirtualKey, ScanCode;
      public uint Flags, Time;
      public nint ExtraInformation;
   }

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint SendInput(uint count, Input* inputs, int size);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetCursorPos(int x, int y);

   [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);

   [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool PostMessage(nint window, uint message, nint wParam, nint lParam);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetForegroundWindow(nint window);
}
