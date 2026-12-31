using Avalonia.Controls;

namespace Testalonia._private.Windows;

///<summary>The windows that have been shown and aren't closed, in the order in which they cover each other.</summary>
sealed class WindowZOrder
{
   readonly List<ManagedWindow> _fromBack = [];

   public IEnumerable<ManagedWindow> FromFront => Enumerable.Reverse(_fromBack);

   ///<summary>Those that are shown. One that is topmost, or that a topmost one owns, is in front of all others.</summary>
   public IEnumerable<ManagedWindow> ShownFromFront => FromFront.Where(it => it.IsShown).OrderByDescending(it => it.IsTopmost);

   public void AddInFront(ManagedWindow window) => _fromBack.Add(window);

   public void Remove(Window window) => _fromBack.RemoveAll(it => it.Window == window);

   ///<summary>The windows that it owns come along, because an owned window is always in front of its owner. Its own owner stays where it is.</summary>
   public void BringToFront(ManagedWindow window)
   {
      _fromBack.Remove(window);
      _fromBack.Add(window);
      foreach(var owned in _fromBack.Where(it => it.Window.Owner == window.Window).ToList()) BringToFront(owned);
   }

   ///<summary>In front of its owner, but behind all that are in front of that already.</summary>
   public void MoveInFrontOf(ManagedWindow window, ManagedWindow owner)
   {
      _fromBack.Remove(window);
      _fromBack.Insert(_fromBack.IndexOf(owner) + 1, window);
   }

   public void MoveBehind(ManagedWindow window, ManagedWindow other)
   {
      _fromBack.Remove(window);
      _fromBack.Insert(_fromBack.IndexOf(other), window);
   }
}
