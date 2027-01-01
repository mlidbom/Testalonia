using Avalonia;
using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

sealed class WindowFrame(Window window, WindowManager windows, UiThread uiThread) : IWindowFrame
{
   public void ClickCloseButton() => Use("close", managed => managed.RequestClose());

   public void ClickMinimizeButton() => Use("minimize", managed =>
   {
      if(!window.CanMinimize) throw Impossible("minimize", "the window has no minimize button, because CanMinimize is false.");
      managed.Placement.ChangeState(WindowState.Minimized);
   });

   public void ClickMaximizeButton() => Use("maximize", managed =>
   {
      if(!window.CanMaximize || !window.CanResize) throw Impossible("maximize", "the window has no maximize button, because CanMaximize or CanResize is false.");
      managed.Placement.ChangeState(window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized);
   });

   public void MoveTo(PixelPoint position) => Use("move", managed => managed.Placement.MoveTo(position));

   public void SnapToLeftHalf() => SnapTo(ScreenHalf.Left);

   public void SnapToRightHalf() => SnapTo(ScreenHalf.Right);

   public void ResizeTo(Size clientSize) => Use("resize", managed =>
   {
      if(!window.CanResize) throw Impossible("resize", "CanResize is false.");
      managed.Placement.Resize(clientSize);
   });

   void SnapTo(ScreenHalf half) => Use("snap", managed =>
   {
      if(!window.CanResize) throw Impossible("snap", "CanResize is false.");
      managed.Placement.SnapTo(half);
   });

   ///<summary>Activates the window, as Windows does when the user clicks or drags its frame, and then executes <paramref name="useFrame"/>.</summary>
   void Use(string action, Action<ManagedWindow> useFrame) => uiThread.RunUserAction(() =>
   {
      var managed = GetReachableWindow(action);
      windows.Activate(managed);
      uiThread.Settle();
      useFrame(managed);
   });

   ///<exception cref="ImpossibleUserActionException">The user cannot reach the frame.</exception>
   ManagedWindow GetReachableWindow(string action)
   {
      if(windows.Find(window) is not { IsShown: true } managed) throw Impossible(action, "the window is not shown.");
      if(!managed.IsOnScreen) throw Impossible(action, $"the window or its owner is minimized. Restore the minimized window first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.");
      if(managed.BlockingDialog is {} dialog) throw Impossible(action, $"{dialog.Describe()} is modal and blocks input to the window.");
      if(window.WindowDecorations == WindowDecorations.None) throw Impossible(action, "the window has no title bar and no borders, because WindowDecorations is None.");
      return managed;
   }

   ImpossibleUserActionException Impossible(string action, string reason) => new($"The user cannot {action} {window.Describe()}: {reason}");
}
