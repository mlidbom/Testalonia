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

   public IEnumerable<ManagedWindow> ShownFromFront => _zOrder.ShownFromFront;

   public ManagedWindow? Active => _zOrder.FromFront.FirstOrDefault(it => it.IsShown && it.Window.IsActive);

   public ManagedWindow? Find(TopLevel? window) => _zOrder.FromFront.SingleOrDefault(it => it.Window == window);

   ///<summary>Activates <paramref name="window"/> and brings it to the front. Deactivates the previously active window first.</summary>
   public void Activate(ManagedWindow window)
   {
      _zOrder.RaiseWithOwners(window);
      MakeActive(window);
   }

   void MakeActive(ManagedWindow window)
   {
      if(window.Window.IsActive) return;
      foreach(var active in _zOrder.FromFront.Where(it => it.Window.IsActive).ToList()) active.Deactivate();
      window.Activate();
   }

   ///<summary>Called when the headless platform has activated the window, which it does asynchronously after the application has shown or activated the window.</summary>
   void OnPlatformActivated(ManagedWindow window)
   {
      var isTooLate = !window.IsShown || window.Window.IsActive;
      if(!isTooLate) Activate(window);
   }

   ///<summary>Requests the application to close each window. The application can cancel the closing.</summary>
   public void CloseAll()
   {
      foreach(var window in ShownFromFront.ToList())
         if(window.IsShown) window.Window.Close(); // The closing of an earlier window may have closed this one too.
   }

   ///<summary>Called when the application shows the window, for the first time or again.</summary>
   public void OnShowing(Window window)
   {
      if(Find(window) is {} known) known.IsShownAgain = true;
      else Manage(window);
   }

   public void OnClosed(Window window) => _zOrder.Remove(window);

   ///<summary>Subscribes to the events of the window instance, and not of its class, so that the handlers of the application are called first.</summary>
   void Manage(Window window)
   {
      var managed = new ManagedWindow(window, platformWindowMembers, uiThread, OnPlatformActivated);
      _zOrder.Raise(managed);
      window.Opened += (_, _) => OnShown(managed);
      window.Deactivated += (_, _) => OnDeactivated(managed);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Visual.IsVisibleProperty && !window.IsVisible) managed.Placement.OnHidden();
         if(change.Property == Window.WindowStateProperty) OnStateChanged(managed, (WindowState)change.OldValue!, (WindowState)change.NewValue!);
      };
   }

   void OnShown(ManagedWindow window)
   {
      _zOrder.Raise(window); // Also in front of the active window, if the shown window is not activated.
      if(window.Window.ShowActivated) MakeActive(window);

      if(window.IsShownAgain) window.Placement.OnShownAgain();
      else if(window.Window.WindowState is var state and not WindowState.Normal) window.Placement.OnStateChanged(WindowState.Normal, state);
   }

   void OnStateChanged(ManagedWindow window, WindowState before, WindowState after)
   {
      if(!window.IsShown) return;
      if(after != WindowState.Minimized) Activate(window);
      window.Placement.OnStateChanged(before, after);
      if(Active is { IsOnScreen: false } && after == WindowState.Minimized) ActivateNextInFront();
   }

   ///<summary>Activates another window when the active window is closed or hidden, as Windows does: the owner of a closed window, or else the next window in z-order.</summary>
   void OnDeactivated(ManagedWindow window)
   {
      if(window.IsShown) return;
      if(Find(window.Window.Owner as Window) is { IsOnScreen: true } owner) Activate(owner); // Avalonia sets Owner of a hidden window to null.
      else ActivateNextInFront();
   }

   void ActivateNextInFront()
   {
      if(ShownFromFront.FirstOrDefault(it => it.IsOnScreen) is {} next) Activate(next);
      else Active?.Deactivate();
   }
}
