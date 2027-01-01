using Avalonia;
using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>Implements the behavior of Windows when the application's windows are shown, activated, minimized, hidden and closed: determines the active window and the z-order.</summary>
///<remarks>The behavior of Windows is recorded in the folder <c>RecordedOnWindows</c> of the csproj <c>Testalonia.DesktopScenarios</c>.</remarks>
sealed class WindowManager(PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   readonly WindowZOrder _zOrder = new();

   public IEnumerable<ManagedWindow> ShownWindowsFrontToBack => _zOrder.ShownWindowsFrontToBack;

   public ManagedWindow? ActiveWindow => _zOrder.WindowsFrontToBack.FirstOrDefault(it => it.IsShown && it.Window.IsActive);

   public ManagedWindow? Find(TopLevel? window) => _zOrder.WindowsFrontToBack.SingleOrDefault(it => it.Window == window);

   ///<summary>Activates <paramref name="window"/> and brings it to the front. Deactivates the previously active window first.</summary>
   public void Activate(ManagedWindow window)
   {
      _zOrder.RaiseWithOwners(window);
      MakeActive(window);
   }

   void MakeActive(ManagedWindow window)
   {
      if(window.Window.IsActive) return;
      foreach(var activeWindow in _zOrder.WindowsFrontToBack.Where(it => it.Window.IsActive).ToList()) activeWindow.Deactivate();
      window.Activate();
   }

   ///<summary>Called when the headless platform has activated the window, which it does asynchronously after the application has shown or activated the window.</summary>
   void OnPlatformActivated(ManagedWindow window)
   {
      var isObsolete = !window.IsShown || window.Window.IsActive;
      if(!isObsolete) Activate(window);
   }

   ///<summary>Requests the application to close each window. The application can cancel the closing.</summary>
   public void CloseAll()
   {
      foreach(var window in ShownWindowsFrontToBack.ToList())
         if(window.IsShown) window.Window.Close(); // The closing of an earlier window may have closed this one too.
   }

   ///<summary>Called when the application shows the window, for the first time or again.</summary>
   public void OnShowing(Window window)
   {
      if(Find(window) is {} managedWindow) managedWindow.IsShownAgain = true;
      else Manage(window);
   }

   public void OnClosed(Window window) => _zOrder.Remove(window);

   ///<summary>Subscribes to the events of the window instance, and not of its class, so that the handlers of the application are called first.</summary>
   void Manage(Window window)
   {
      var managedWindow = new ManagedWindow(window, platformWindowMembers, uiThread, OnPlatformActivated);
      _zOrder.Raise(managedWindow);
      window.Opened += (_, _) => OnShown(managedWindow);
      window.Deactivated += (_, _) => OnDeactivated(managedWindow);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Visual.IsVisibleProperty && !window.IsVisible) managedWindow.Placement.OnHidden();
         if(change.Property == Window.WindowStateProperty) OnStateChanged(managedWindow, (WindowState)change.OldValue!, (WindowState)change.NewValue!);
      };
   }

   void OnShown(ManagedWindow window)
   {
      _zOrder.Raise(window); // Also in front of the active window, if the shown window is not activated.
      if(window.Window.ShowActivated) MakeActive(window);

      if(window.IsShownAgain) window.Placement.OnShownAgain();
      else if(window.Window.WindowState is var state and not WindowState.Normal) window.Placement.OnStateChanged(WindowState.Normal, state);
   }

   void OnStateChanged(ManagedWindow window, WindowState oldState, WindowState newState)
   {
      if(!window.IsShown) return;
      if(newState != WindowState.Minimized) Activate(window);
      window.Placement.OnStateChanged(oldState, newState);
      if(ActiveWindow is { IsOnScreen: false } && newState == WindowState.Minimized) ActivateNextWindow();
   }

   ///<summary>Activates another window when the active window is closed or hidden, as Windows does: the owner of a closed window, or else the next window in z-order.</summary>
   void OnDeactivated(ManagedWindow window)
   {
      if(window.IsShown) return;
      if(Find(window.Window.Owner as Window) is { IsOnScreen: true } owner) Activate(owner); // Avalonia sets Owner of a hidden window to null.
      else ActivateNextWindow();
   }

   void ActivateNextWindow()
   {
      if(ShownWindowsFrontToBack.FirstOrDefault(it => it.IsOnScreen) is {} nextWindow) Activate(nextWindow);
      else ActiveWindow?.Deactivate();
   }
}
