using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Testalonia.DesktopScenarios.Recorder.Win32;

namespace Testalonia.DesktopScenarios.Recorder;

///<summary>A person who uses the real mouse and keyboard, on the desktop that is shown.</summary>
sealed class RealPerson : IPerson
{
   static readonly TimeSpan HardlyNoticeable = TimeSpan.FromMilliseconds(250);
   static readonly TimeSpan BetweenPressAndRelease = TimeSpan.FromMilliseconds(30);
   static readonly TimeSpan LongerThanDoubleClick = TimeSpan.FromMilliseconds(600);

   ///<summary>From <see cref="Stopwatch.GetTimestamp"/>.</summary>
   static long _lastClick;

   public void ClickCloseButton(Window window) => ClickTitleBar(window, it => it.CloseButton);
   public void ClickMinimizeButton(Window window) => ClickTitleBar(window, it => it.MinimizeButton);
   public void ClickMaximizeButton(Window window) => ClickTitleBar(window, it => it.MaximizeButton);

   public void Restore(Window window)
   {
      if(window.WindowState == WindowState.Minimized) User32.Restore(GetHandle(window));
      else ClickMaximizeButton(window);
   }

   ///<summary>The window has to be the active one.</summary>
   public void SnapToRightHalf(Window window)
   {
      const ushort windowsKey = 0x5B, right = 0x27;
      SendBoth(Input.FromKey(windowsKey, KeyboardInputFlags.KeyDown), Input.FromKey(right, KeyboardInputFlags.KeyDown));
      SendBoth(Input.FromKey(right, KeyboardInputFlags.KeyUp), Input.FromKey(windowsKey, KeyboardInputFlags.KeyUp));
   }

   public void SwitchTo(Window window)
   {
      if(!User32.SetForegroundWindow(GetHandle(window))) throw new InvalidOperationException($"Windows refused to bring {window.Title} to the front.");
   }

   public void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None)
   {
      var keys = GetVirtualKeys(modifiers).ToList();
      foreach(var key in keys) SendKey(key, KeyboardInputFlags.KeyDown);
      MoveMouseTo(control);
      Click(button);
      foreach(var key in Enumerable.Reverse(keys)) SendKey(key, KeyboardInputFlags.KeyUp);
   }

   public void ClickWhereItIs(Control control) => Click(control);

   public void ClickAt(PixelPoint position)
   {
      MoveMouseTo(position);
      Click(MouseButton.Left);
   }

   public void TryTo(Action action) => action();

   public void MoveMouseTo(Control control) => MoveMouseTo(control.PointToScreen(new Rect(control.Bounds.Size).Center));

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
      SendBoth(Input.FromKey(virtualKey, KeyboardInputFlags.KeyDown), Input.FromKey(virtualKey, KeyboardInputFlags.KeyUp));
   }

   public void Wait() => Pump(HardlyNoticeable);

   static void Click(MouseButton button)
   {
      var sinceLastClick = Stopwatch.GetElapsedTime(_lastClick);
      if(sinceLastClick < LongerThanDoubleClick) Pump(LongerThanDoubleClick - sinceLastClick); // Otherwise, Windows can take two clicks for a double-click.
      var (press, release) = button == MouseButton.Left ? (MouseInputFlags.LeftDown, MouseInputFlags.LeftUp) : (MouseInputFlags.RightDown, MouseInputFlags.RightUp);
      SendBoth(Input.FromMouse(press), Input.FromMouse(release));
      _lastClick = Stopwatch.GetTimestamp();
   }

   static void MoveMouseTo(PixelPoint position)
   {
      User32.SetCursorPosition(position);
      Pump(BetweenPressAndRelease);
   }

   static void ClickTitleBar(Window window, Func<TitleBarInfo, Rectangle> getButton)
   {
      MoveMouseTo(getButton(User32.GetTitleBarInfo(GetHandle(window))).Center);
      Click(MouseButton.Left);
   }

   static IEnumerable<ushort> GetVirtualKeys(KeyModifiers modifiers)
   {
      const ushort shift = 0x10, control = 0x11;
      if(modifiers.HasFlag(KeyModifiers.Control)) yield return control;
      if(modifiers.HasFlag(KeyModifiers.Shift)) yield return shift;
   }

   static void SendKey(ushort virtualKey, KeyboardInputFlags flags)
   {
      User32.Send(Input.FromKey(virtualKey, flags));
      Pump(BetweenPressAndRelease);
   }

   ///<summary>From another thread, because Windows runs a loop of its own on the UI thread from when a button of a title bar is pressed until it's released.</summary>
   static void SendBoth(Input press, Input release)
   {
      var frame = new DispatcherFrame();
      Task.Run(() =>
      {
         User32.Send(press);
         Thread.Sleep(BetweenPressAndRelease);
         User32.Send(release);
         Thread.Sleep(BetweenPressAndRelease);
         frame.Continue = false;
      });
      Dispatcher.UIThread.PushFrame(frame);
   }

   static void Pump(TimeSpan time)
   {
      var frame = new DispatcherFrame();
      DispatcherTimer.RunOnce(() => frame.Continue = false, time);
      Dispatcher.UIThread.PushFrame(frame);
   }

   static nint GetHandle(TopLevel topLevel) => topLevel.TryGetPlatformHandle()!.Handle;
}
