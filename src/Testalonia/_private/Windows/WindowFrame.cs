using Avalonia;
using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

sealed class WindowFrame(Window window, WindowManager windows, UiThread uiThread) : IWindowFrame
{
   public void ClickCloseButton() => PerformAction("close", managedWindow => managedWindow.RequestClose());

   public void ClickMinimizeButton() => PerformAction("minimize", managedWindow =>
   {
      if(!window.CanMinimize) throw CreateImpossibleUserActionException("minimize", "the window has no minimize button, because CanMinimize is false.");
      managedWindow.Placement.ChangeState(WindowState.Minimized);
   });

   public void ClickMaximizeButton() => PerformAction("maximize", managedWindow =>
   {
      if(!window.CanMaximize || !window.CanResize) throw CreateImpossibleUserActionException("maximize", "the window has no maximize button, because CanMaximize or CanResize is false.");
      managedWindow.Placement.ChangeState(window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized);
   });

   public void MoveTo(PixelPoint position) => PerformAction("move", managedWindow => managedWindow.Placement.MoveTo(position));

   public void SnapToLeftHalf() => SnapTo(ScreenHalf.Left);

   public void SnapToRightHalf() => SnapTo(ScreenHalf.Right);

   public void ResizeTo(Size clientSize) => PerformAction("resize", managedWindow =>
   {
      if(!window.CanResize) throw CreateImpossibleUserActionException("resize", "CanResize is false.");
      if(window.WindowState == WindowState.Maximized) throw CreateImpossibleUserActionException("resize", $"the window is maximized, so its borders are outside the screen. Restore the window first, with {nameof(IWindowFrame)}.{nameof(ClickMaximizeButton)}.");
      if(window.WindowState == WindowState.FullScreen) throw CreateImpossibleUserActionException("resize", "the window is full screen, and has no borders.");
      managedWindow.Placement.DragLowerRightCornerTo(clientSize);
   });

   void SnapTo(ScreenHalf half) => PerformAction("snap", managedWindow =>
   {
      if(!window.CanResize) throw CreateImpossibleUserActionException("snap", "CanResize is false.");
      managedWindow.Placement.SnapTo(half);
   });

   ///<summary>Activates the window, as Windows does when the user clicks or drags its frame, and then executes <paramref name="action"/>.</summary>
   void PerformAction(string verb, Action<ManagedWindow> action) => uiThread.RunUserAction(() =>
   {
      var managedWindow = GetReachableWindow(verb);
      windows.Activate(managedWindow);
      uiThread.RunUntilIdle();
      action(managedWindow);
   });

   ///<exception cref="ImpossibleUserActionException">The user cannot reach the frame.</exception>
   ManagedWindow GetReachableWindow(string verb)
   {
      if(windows.Find(window) is not { IsShown: true } managedWindow) throw CreateImpossibleUserActionException(verb, "the window is not shown.");
      if(!managedWindow.IsOnScreen) throw CreateImpossibleUserActionException(verb, $"the window or its owner is minimized. Restore the minimized window first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.");
      if(managedWindow.BlockingDialog is {} dialog) throw CreateImpossibleUserActionException(verb, $"{dialog.Describe()} is modal and blocks input to the window.");
      if(window.WindowDecorations == WindowDecorations.None) throw CreateImpossibleUserActionException(verb, "the window has no title bar and no borders, because WindowDecorations is None.");
      return managedWindow;
   }

   ImpossibleUserActionException CreateImpossibleUserActionException(string verb, string reason) => new($"The user cannot {verb} {window.Describe()}: {reason}");
}
