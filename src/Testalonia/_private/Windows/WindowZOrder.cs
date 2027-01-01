using Avalonia.Controls;

namespace Testalonia._private.Windows;

///<summary>The windows that have been shown and are not closed, in z-order.</summary>
sealed class WindowZOrder
{
   readonly List<ManagedWindow> _fromBack = [];

   public IEnumerable<ManagedWindow> FromFront => Enumerable.Reverse(_fromBack);

   ///<summary>The windows that are shown. A topmost window, and a window that a topmost window owns, is in front of all others.</summary>
   public IEnumerable<ManagedWindow> ShownFromFront => FromFront.Where(it => it.IsShown).OrderByDescending(it => it.IsTopmost);

   public void Remove(Window window) => _fromBack.RemoveAll(it => it.Window == window);

   ///<summary>Brings <paramref name="window"/> to the front together with the windows that it owns, as Windows does when a window is shown. An owned window is always in front of its owner.</summary>
   public void Raise(ManagedWindow window)
   {
      _fromBack.Remove(window);
      _fromBack.Add(window);
      foreach(var owned in _fromBack.Where(it => it.Window.Owner == window.Window).ToList()) Raise(owned);
   }

   ///<summary>Brings <paramref name="window"/> to the front together with its owners, as Windows does when a window is activated.</summary>
   public void RaiseWithOwners(ManagedWindow window)
   {
      foreach(var it in window.SelfAndOwners.Reverse().Select(it => _fromBack.SingleOrDefault(managed => managed.Window == it)).OfType<ManagedWindow>()) Raise(it);
   }
}
