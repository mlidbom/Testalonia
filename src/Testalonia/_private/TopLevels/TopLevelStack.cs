using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.Popups;
using Testalonia._private.Windows;

namespace Testalonia._private.TopLevels;

///<summary>The windows and popups that are on the screen, in the order in which they cover each other.</summary>
sealed class TopLevelStack(WindowManager windows, OpenPopups popups)
{
   public IEnumerable<TopLevel> FromBack => windows.ShownFromFront.Where(it => it.IsOnScreen).Reverse().SelectMany(it => GetWithPopups(it.Window));

   ///<summary>The window or popup that the mouse is over at <paramref name="position"/>. Null when nothing is there.</summary>
   public TopLevel? FindInFront(PixelPoint position) => FromBack.LastOrDefault(it => TakesMouse(it) && it.ScreenBounds.Contains(position));

   ///<summary><paramref name="window"/>, and then the popups over it, from the one that was opened first.</summary>
   public IEnumerable<TopLevel> GetWithPopups(Window window) => popups.GetOver(window).Select(it => it.Root).Prepend<TopLevel>(window);

   static bool TakesMouse(TopLevel topLevel) => topLevel is not PopupRoot { Parent: Popup { IsHitTestVisible: false } } && topLevel.IsHitTestVisible;
}
