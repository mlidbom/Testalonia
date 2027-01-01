using Avalonia.Controls;

namespace Testalonia._private.Windows;

///<summary>The windows that have been shown and are not closed, in z-order.</summary>
sealed class WindowZOrder
{
   readonly List<ManagedWindow> _windowsBackToFront = [];

   public IEnumerable<ManagedWindow> WindowsFrontToBack => Enumerable.Reverse(_windowsBackToFront);

   ///<summary>The windows that are shown. A topmost window, and a window that a topmost window owns, is in front of all others.</summary>
   public IEnumerable<ManagedWindow> ShownWindowsFrontToBack => WindowsFrontToBack.Where(it => it.IsShown).OrderByDescending(it => it.IsTopmost);

   public void Remove(Window window) => _windowsBackToFront.RemoveAll(it => it.Window == window);

   ///<summary>Brings <paramref name="window"/> to the front together with the windows that it owns, as Windows does when a window is shown. An owned window is always in front of its owner.</summary>
   public void Raise(ManagedWindow window)
   {
      _windowsBackToFront.Remove(window);
      _windowsBackToFront.Add(window);
      foreach(var ownedWindow in _windowsBackToFront.Where(it => it.Window.Owner == window.Window).ToList()) Raise(ownedWindow);
   }

   ///<summary>Brings <paramref name="window"/> to the front together with its owners, as Windows does when a window is activated.</summary>
   public void RaiseWithOwners(ManagedWindow window)
   {
      foreach(var it in window.SelfAndOwners.Reverse().Select(it => _windowsBackToFront.SingleOrDefault(managedWindow => managedWindow.Window == it)).OfType<ManagedWindow>()) Raise(it);
   }
}
