using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>A window that has been shown and isn't closed, with what Windows knows about it and Avalonia doesn't.</summary>
sealed class ManagedWindow
{
   readonly Action _raiseActivated;
   readonly Action _raiseDeactivated;
   readonly Func<WindowCloseReason, bool> _requestClose;

   public ManagedWindow(Window window, PlatformWindowMembers platformWindowMembers, UiThread uiThread, Action<ManagedWindow> onPlatformActivated)
   {
      Window = window;
      Placement = new WindowPlacement(window, platformWindowMembers, uiThread);
      var platformWindow = window.PlatformImpl!;
      _raiseActivated = platformWindowMembers.GetActivated(platformWindow)!;
      _raiseDeactivated = platformWindowMembers.GetDeactivated(platformWindow)!;
      _requestClose = platformWindowMembers.GetClosing(platformWindow);
      platformWindowMembers.SetActivated(platformWindow, () => onPlatformActivated(this));
      platformWindowMembers.SetDeactivated(platformWindow, Deactivate);
   }

   public Window Window { get; }

   public WindowPlacement Placement { get; }

   public bool IsShown => Window.IsVisible;

   ///<summary>Windows takes the windows that a minimized window owns off the screen too.</summary>
   public bool IsOnScreen => IsShown && !SelfAndOwners.Any(it => it is { IsVisible: true, WindowState: WindowState.Minimized });

   ///<summary>Whether it stays in front of the windows that aren't topmost. Windows keeps those that a topmost window owns there too.</summary>
   public bool IsTopmost => SelfAndOwners.Any(it => it.Topmost);

   ///<summary>The window, its owner, the owner of that, and so on.</summary>
   public IEnumerable<Window> SelfAndOwners
   {
      get
      {
         for(var window = Window; window is not null; window = window.Owner as Window) yield return window;
      }
   }

   ///<summary>Whether the application is showing it for the second time or later, after hiding it.</summary>
   public bool IsShownAgain { get; set; }

   ///<summary>The dialog that has to be closed before the window can be used again. The dialog's own dialog, if it has one.</summary>
   public Window? BlockingDialog
   {
      get
      {
         Window? blocking = null;
         var window = Window;
         while(window.OwnedWindows.FirstOrDefault(it => it is { IsDialog: true, IsVisible: true }) is {} dialog) blocking = window = dialog;
         return blocking;
      }
   }

   public void Activate()
   {
      if(!Window.IsActive) _raiseActivated();
   }

   public void Deactivate()
   {
      if(Window.IsActive) _raiseDeactivated();
   }

   ///<summary>Has the application close the window, which it can refuse.</summary>
   public void RequestClose() => _requestClose(WindowCloseReason.WindowClosing);
}
