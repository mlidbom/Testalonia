using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>Does with the application's windows what Windows does: orders them from the back to the front, has one of them active, and gives minimized and maximized ones their place.</summary>
///<remarks>What Windows does is recorded in the folder <c>RecordedOnWindows</c> of the csproj <c>Testalonia.DesktopScenarios</c>.</remarks>
sealed class WindowManager(PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   ///<summary>From the one at the back to the one in front.</summary>
   readonly List<ManagedWindow> _windows = [];

   public IEnumerable<ManagedWindow> ShownFromFront => _windows.Where(it => it.IsShown).Reverse().OrderByDescending(it => it.Window.Topmost);

   public ManagedWindow? Active => _windows.LastOrDefault(it => it.IsShown && it.Window.IsActive);

   public ManagedWindow? Find(TopLevel? window) => _windows.SingleOrDefault(it => it.Window == window);

   ///<summary>Called as the window begins to show, for the first time or again.</summary>
   public void OnShowing(Window window)
   {
      if(Find(window) is {} known)
      {
         known.IsShownAgain = true;
         return;
      }

      var managed = new ManagedWindow(window, platformWindowMembers, uiThread, Activate);
      _windows.Add(managed);

      // Events of the window itself, and not of its class, so that the application's handlers get them first.
      window.Opened += (_, _) => OnShown(managed);
      window.Deactivated += (_, _) => OnDeactivated(managed);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Window.WindowStateProperty) OnStateChanged(managed, (WindowState)change.OldValue!, (WindowState)change.NewValue!);
      };
   }

   public void OnClosed(Window window) => _windows.RemoveAll(it => it.Window == window);

   void OnShown(ManagedWindow window)
   {
      if(window.Window.ShowActivated) Activate(window);
      else MoveBehindActive(window);

      var state = window.Window.WindowState;
      if(state == WindowState.Normal) return;
      if(window.IsShownAgain) window.ChangeState(WindowState.Normal); // Windows shows a hidden window in its normal state, whatever state it was hidden in.
      else window.OnStateChanged(WindowState.Normal, state);
   }

   void OnStateChanged(ManagedWindow window, WindowState before, WindowState after)
   {
      if(!window.IsShown) return;
      if(after != WindowState.Minimized) Activate(window);
      window.OnStateChanged(before, after);
      if(Active is { IsOnScreen: false } && after == WindowState.Minimized) ActivateNextInFront();
   }

   ///<summary>Activates <paramref name="window"/> and brings it to the front. The one that was active is deactivated first.</summary>
   public void Activate(ManagedWindow window)
   {
      if(!window.IsShown) return; // The application closed or hid it before the platform got to activate it.
      BringToFront(window);
      if(window.Window.IsActive) return;
      foreach(var active in _windows.Where(it => it.Window.IsActive).ToList()) active.Deactivate();
      window.Activate();
   }

   ///<summary>The windows that it owns come along, because an owned window is always in front of its owner. Its own owner stays where it is.</summary>
   void BringToFront(ManagedWindow window)
   {
      _windows.Remove(window);
      _windows.Add(window);
      foreach(var owned in _windows.Where(it => it.Window.Owner == window.Window).ToList()) BringToFront(owned);
   }

   void MoveBehindActive(ManagedWindow window)
   {
      if(Active is not {} active) return;
      _windows.Remove(window);
      _windows.Insert(_windows.IndexOf(active), window);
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
