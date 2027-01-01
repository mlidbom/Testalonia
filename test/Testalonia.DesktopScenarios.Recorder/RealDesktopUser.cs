using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Testalonia.DesktopScenarios.Recorder.Win32;

namespace Testalonia.DesktopScenarios.Recorder;

///<summary>Performs the user actions with the real mouse and keyboard, on the visible desktop.</summary>
sealed class RealDesktopUser : IDesktopUser
{
   static readonly TimeSpan ActionProcessingTime = TimeSpan.FromMilliseconds(250);
   static readonly TimeSpan InputInterval = TimeSpan.FromMilliseconds(30);
   static readonly TimeSpan MinimumClickInterval = TimeSpan.FromMilliseconds(600);

   ///<summary>The time of the last click, from <see cref="Stopwatch.GetTimestamp"/>.</summary>
   static long _lastClickTimestamp;

   public void ClickCloseButton(Window window) => ClickTitleBar(window, it => it.CloseButton);
   public void ClickMinimizeButton(Window window) => ClickTitleBar(window, it => it.MinimizeButton);
   public void ClickMaximizeButton(Window window) => ClickTitleBar(window, it => it.MaximizeButton);

   public void Restore(Window window)
   {
      if(window.WindowState == WindowState.Minimized) User32.Restore(GetHandle(window));
      else ClickMaximizeButton(window);
   }

   public void SnapToRightHalf(Window window)
   {
      SendInputs(Input.FromKey(VirtualKeys.Windows, KeyboardInputFlags.KeyDown), Input.FromKey(VirtualKeys.ArrowRight, KeyboardInputFlags.KeyDown));
      SendInputs(Input.FromKey(VirtualKeys.ArrowRight, KeyboardInputFlags.KeyUp), Input.FromKey(VirtualKeys.Windows, KeyboardInputFlags.KeyUp));
   }

   public void ResizeTo(Window window, Size clientSize)
   {
      const int distanceToBorder = 4; // To the middle of the border, which begins at the edge of the client area.
      var workingArea = window.Screens.Primary!.WorkingArea;
      var border = window.PointToScreen(new Point(window.ClientSize.Width, window.ClientSize.Height)) + new PixelPoint(distanceToBorder, distanceToBorder);
      var corner = new PixelPoint(Math.Min(border.X, workingArea.Right - 1), Math.Min(border.Y, workingArea.Bottom - 1)); // The borders of a maximized window are outside the screen. The user then attempts to drag the corner that is visible.
      var target = corner + PixelPoint.FromPoint(new Point(clientSize.Width - window.ClientSize.Width, clientSize.Height - window.ClientSize.Height), window.RenderScaling);
      var lowestTarget = workingArea.Bottom - 2; // At the lower edge, Windows would snap the window instead: it would move to the upper edge and become as high as the screen.
      MoveMouseTo(corner);
      SendInputs(() => User32.Send(Input.FromMouse(MouseInputFlags.LeftDown)), () => User32.SetCursorPosition(target.WithY(Math.Min(target.Y, lowestTarget))), () => User32.Send(Input.FromMouse(MouseInputFlags.LeftUp)));
      _lastClickTimestamp = Stopwatch.GetTimestamp();
      Console.WriteLine($"Resized \"{window.Title}\" at {window.Position} to {window.ClientSize}. Requested: {clientSize}. Screen: {window.Screens.Primary.Bounds}, working area: {workingArea}.");
   }

   public void SwitchTo(Window window)
   {
      if(!User32.SetForegroundWindow(GetHandle(window))) throw new InvalidOperationException($"Windows did not bring {window.Title} to the front.");
   }

   public void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      MoveMouseTo(control);
      Click(button);
   });

   public void DoubleClick(Control control)
   {
      MoveMouseTo(control);
      Click(MouseButton.Left);
      PressAndRelease(MouseButton.Left);
   }

   public void Drag(Control control, Control target)
   {
      var (start, end) = (GetCenter(control), GetCenter(target));
      MoveMouseTo(start);
      WaitUntilNextClickIsSeparate();
      SendMouseInput(MouseInputFlags.LeftDown);
      MoveMouseTo(new PixelPoint((start.X + end.X) / 2, (start.Y + end.Y) / 2));
      MoveMouseTo(end);
      SendMouseInput(MouseInputFlags.LeftUp);
      _lastClickTimestamp = Stopwatch.GetTimestamp();
   }

   public void ClickControlPosition(Control control) => Click(control);

   public void ClickAt(PixelPoint position)
   {
      MoveMouseTo(position);
      Click(MouseButton.Left);
   }

   public void AttemptImpossibleAction(Action action) => action();

   public void MoveMouseTo(Control control) => MoveMouseTo(GetCenter(control));

   public void Scroll(Control control, ScrollDirection direction, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      MoveMouseTo(control);
      User32.Send(direction switch
      {
         ScrollDirection.Up    => Input.FromMouseWheel(MouseInputFlags.Wheel, notches: 1),
         ScrollDirection.Down  => Input.FromMouseWheel(MouseInputFlags.Wheel, notches: -1),
         ScrollDirection.Right => Input.FromMouseWheel(MouseInputFlags.HorizontalWheel, notches: 1),
         ScrollDirection.Left  => Input.FromMouseWheel(MouseInputFlags.HorizontalWheel, notches: -1),
         _                     => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
      });
      Pump(InputInterval);
   });

   public void Press(PhysicalKey key)
   {
      var virtualKey = VirtualKeys.Get(key);
      SendInputs(Input.FromKey(virtualKey, KeyboardInputFlags.KeyDown), Input.FromKey(virtualKey, KeyboardInputFlags.KeyUp));
   }

   public Color GetColorAt(PixelPoint position) => User32.GetScreenColor(position);

   public void Wait() => Pump(ActionProcessingTime);

   static void Click(MouseButton button)
   {
      WaitUntilNextClickIsSeparate();
      PressAndRelease(button);
   }

   static void PressAndRelease(MouseButton button)
   {
      var (press, release) = button == MouseButton.Left ? (MouseInputFlags.LeftDown, MouseInputFlags.LeftUp) : (MouseInputFlags.RightDown, MouseInputFlags.RightUp);
      SendInputs(Input.FromMouse(press), Input.FromMouse(release));
      _lastClickTimestamp = Stopwatch.GetTimestamp();
   }

   ///<summary>Waits until the next click cannot be interpreted as the second one of a double-click.</summary>
   static void WaitUntilNextClickIsSeparate()
   {
      var elapsed = Stopwatch.GetElapsedTime(_lastClickTimestamp);
      if(elapsed < MinimumClickInterval) Pump(MinimumClickInterval - elapsed);
   }

   static PixelPoint GetCenter(Control control) => control.PointToScreen(new Rect(control.Bounds.Size).Center);

   static void MoveMouseTo(PixelPoint position)
   {
      User32.SetCursorPosition(position);
      Pump(InputInterval);
   }

   static void ClickTitleBar(Window window, Func<TitleBarInfo, Rectangle> getButton)
   {
      MoveMouseTo(getButton(User32.GetTitleBarInfo(GetHandle(window))).Center);
      Click(MouseButton.Left);
   }

   static void RunWithKeysHeldDown(KeyModifiers modifiers, Action action)
   {
      var keys = VirtualKeys.GetAll(modifiers).ToList();
      foreach(var key in keys) SendKey(key, KeyboardInputFlags.KeyDown);
      try
      {
         action();
      }
      finally
      {
         foreach(var key in Enumerable.Reverse(keys)) SendKey(key, KeyboardInputFlags.KeyUp);
      }
   }

   static void SendMouseInput(MouseInputFlags flags)
   {
      User32.Send(Input.FromMouse(flags));
      Pump(InputInterval);
   }

   static void SendKey(ushort virtualKey, KeyboardInputFlags flags)
   {
      User32.Send(Input.FromKey(virtualKey, flags));
      Pump(InputInterval);
   }

   static void SendInputs(Input first, Input second) => SendInputs(() => User32.Send(first), () => User32.Send(second));

   ///<summary>Sends each input from another thread, because Windows runs its own message loop on the UI thread while a title bar button is pressed or a border is dragged.</summary>
   static void SendInputs(params Action[] inputs)
   {
      var frame = new DispatcherFrame();
      Task.Run(() =>
      {
         foreach(var sendInput in inputs)
         {
            sendInput();
            Thread.Sleep(InputInterval);
         }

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
