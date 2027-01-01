using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>A window that has been shown and is not closed, with the state that Windows maintains for it and Avalonia does not.</summary>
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

   ///<summary>Whether the window is on the screen. While a window is minimized, the windows that it owns are not on the screen either.</summary>
   public bool IsOnScreen => IsShown && !SelfAndOwners.Any(it => it is { IsVisible: true, WindowState: WindowState.Minimized });

   ///<summary>Whether the window stays in front of all windows that are not topmost. A window that a topmost window owns does so too.</summary>
   public bool IsTopmost => SelfAndOwners.Any(it => it.Topmost);

   ///<summary>The window, followed by its owner, the owner of its owner, and so on.</summary>
   public IEnumerable<Window> SelfAndOwners
   {
      get
      {
         for(var window = Window; window is not null; window = window.Owner as Window) yield return window;
      }
   }

   ///<summary>Whether the application has hidden the window and shown it again.</summary>
   public bool IsShownAgain { get; set; }

   ///<summary>The modal dialog that blocks input to the window. When that dialog is blocked by a dialog of its own, the innermost one. Null when there is none.</summary>
   public Window? BlockingDialog
   {
      get
      {
         Window? blockingDialog = null;
         var window = Window;
         while(window.OwnedWindows.FirstOrDefault(it => it is { IsDialog: true, IsVisible: true }) is {} dialog) blockingDialog = window = dialog;
         return blockingDialog;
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

   ///<summary>Requests the application to close the window. The application can cancel the closing.</summary>
   public void RequestClose() => _requestClose(WindowCloseReason.WindowClosing);
}
