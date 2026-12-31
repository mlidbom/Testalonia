using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>Does with the application's windows what Windows does as they are shown, activated, minimized, hidden and closed: decides which one is active, and which is in front.</summary>
///<remarks>What Windows does is recorded in the folder <c>RecordedOnWindows</c> of the csproj <c>Testalonia.DesktopScenarios</c>.</remarks>
sealed class WindowManager(PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   readonly WindowZOrder _zOrder = new();

   public IEnumerable<ManagedWindow> ShownFromFront => _zOrder.ShownFromFront;

   public ManagedWindow? Active => _zOrder.FromFront.FirstOrDefault(it => it.IsShown && it.Window.IsActive);

   public ManagedWindow? Find(TopLevel? window) => _zOrder.FromFront.SingleOrDefault(it => it.Window == window);

   ///<summary>Activates <paramref name="window"/> and brings it to the front. The one that was active is deactivated first.</summary>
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

   ///<summary>Called when the headless platform has activated the window, some time after the application asked for it or showed the window.</summary>
   void OnPlatformActivated(ManagedWindow window)
   {
      var isTooLate = !window.IsShown || window.Window.IsActive;
      if(!isTooLate) Activate(window);
   }

   ///<summary>Has the application close each window, which it can refuse.</summary>
   public void CloseAll()
   {
      foreach(var window in ShownFromFront.ToList())
         if(window.IsShown) window.Window.Close(); // One that was closed before it may have closed it.
   }

   ///<summary>Called as the window begins to show, for the first time or again.</summary>
   public void OnShowing(Window window)
   {
      if(Find(window) is {} known) known.IsShownAgain = true;
      else Manage(window);
   }

   public void OnClosed(Window window) => _zOrder.Remove(window);

   ///<summary>Listens to the events of the window itself, and not of its class, so that the application's handlers get them first.</summary>
   void Manage(Window window)
   {
      var managed = new ManagedWindow(window, platformWindowMembers, uiThread, OnPlatformActivated);
      _zOrder.Raise(managed);
      window.Opened += (_, _) => OnShown(managed);
      window.Deactivated += (_, _) => OnDeactivated(managed);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Window.WindowStateProperty) OnStateChanged(managed, (WindowState)change.OldValue!, (WindowState)change.NewValue!);
      };
   }

   void OnShown(ManagedWindow window)
   {
      _zOrder.Raise(window); // Also in front of the active window, when it isn't activated itself.
      if(window.Window.ShowActivated) MakeActive(window);

      var state = window.Window.WindowState;
      if(state == WindowState.Normal) return;
      if(window.IsShownAgain) window.Placement.ChangeState(WindowState.Normal); // Windows shows a hidden window in its normal state, whatever state it was hidden in.
      else window.Placement.OnStateChanged(WindowState.Normal, state);
   }

   void OnStateChanged(ManagedWindow window, WindowState before, WindowState after)
   {
      if(!window.IsShown) return;
      if(after != WindowState.Minimized) Activate(window);
      window.Placement.OnStateChanged(before, after);
      if(Active is { IsOnScreen: false } && after == WindowState.Minimized) ActivateNextInFront();
   }

   ///<summary>What Windows does when the active window closes or hides: the owner of a window that closes becomes active, and otherwise the next window in front.</summary>
   void OnDeactivated(ManagedWindow window)
   {
      if(window.IsShown) return;
      if(Find(window.Window.Owner as Window) is { IsOnScreen: true } owner) Activate(owner); // Avalonia takes the owner from a window that it hides.
      else ActivateNextInFront();
   }

   void ActivateNextInFront()
   {
      if(ShownFromFront.FirstOrDefault(it => it.IsOnScreen) is {} next) Activate(next);
      else Active?.Deactivate();
   }
}
