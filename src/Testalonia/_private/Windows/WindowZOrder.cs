using Avalonia.Controls;

namespace Testalonia._private.Windows;

///<summary>The windows that have been shown and aren't closed, in the order in which they cover each other.</summary>
sealed class WindowZOrder
{
   readonly List<ManagedWindow> _fromBack = [];

   public IEnumerable<ManagedWindow> FromFront => Enumerable.Reverse(_fromBack);

   ///<summary>Those that are shown. One that is topmost, or that a topmost one owns, is in front of all others.</summary>
   public IEnumerable<ManagedWindow> ShownFromFront => FromFront.Where(it => it.IsShown).OrderByDescending(it => it.IsTopmost);

   public void Remove(Window window) => _fromBack.RemoveAll(it => it.Window == window);

   ///<summary>As Windows does with a window that is shown: only the windows that it owns come along, because an owned window is always in front of its owner.</summary>
   public void Raise(ManagedWindow window)
   {
      _fromBack.Remove(window);
      _fromBack.Add(window);
      foreach(var owned in _fromBack.Where(it => it.Window.Owner == window.Window).ToList()) Raise(owned);
   }

   ///<summary>As Windows does with a window that becomes the active one: its owners come along too.</summary>
   public void RaiseWithOwners(ManagedWindow window)
   {
      foreach(var it in window.SelfAndOwners.Reverse().Select(it => _fromBack.SingleOrDefault(managed => managed.Window == it)).OfType<ManagedWindow>()) Raise(it);
   }
}
