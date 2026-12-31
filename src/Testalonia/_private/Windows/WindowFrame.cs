using Avalonia;
using Avalonia.Controls;
using Testalonia._private.Input;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

sealed class WindowFrame(Window window, WindowManager windows, UiThread uiThread) : IWindowFrame
{
   public void ClickCloseButton() => Do("close", managed => managed.RequestClose());

   public void ClickMinimizeButton() => Do("minimize", managed =>
   {
      if(!window.CanMinimize) throw Impossible("minimize", "it has no such button: CanMinimize is false.");
      managed.ChangeState(WindowState.Minimized);
   });

   public void ClickMaximizeButton() => Do("maximize", managed =>
   {
      if(!window.CanMaximize || !window.CanResize) throw Impossible("maximize", "it has no such button: CanMaximize or CanResize is false.");
      managed.ChangeState(window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized);
   });

   public void MoveTo(PixelPoint position) => Do("move", managed => managed.MoveTo(position));

   public void ResizeTo(Size clientSize) => Do("resize", managed =>
   {
      if(!window.CanResize) throw Impossible("resize", "CanResize is false.");
      managed.Resize(clientSize);
   });

   ///<summary>What a person does with the frame activates the window first.</summary>
   void Do(string action, Action<ManagedWindow> useFrame) => uiThread.Run(() =>
   {
      uiThread.Settle();
      if(windows.Find(window) is not { IsShown: true } managed) throw Impossible(action, "it isn't shown.");
      if(!managed.IsOnScreen) throw Impossible(action, $"it's minimized. Restore it first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.");
      if(managed.BlockingDialog is {} dialog) throw Impossible(action, $"{ControlDescription.Describe(dialog)} is open and blocks it.");
      if(window.WindowDecorations == WindowDecorations.None) throw Impossible(action, "it has no title bar and no edges: WindowDecorations is None.");
      windows.Activate(managed);
      uiThread.Settle();
      useFrame(managed);
      uiThread.Settle();
      return true;
   });

   ImpossibleUserActionException Impossible(string action, string reason) => new($"A person can't {action} {ControlDescription.Describe(window)}: {reason}");
}
