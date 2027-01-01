using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.Popups;
using Testalonia._private.Windows;

namespace Testalonia._private.TopLevels;

///<summary>The windows and popups that are on the screen, in z-order.</summary>
sealed class TopLevelStack(WindowManager windows, OpenPopups popups)
{
   public IEnumerable<TopLevel> TopLevelsBackToFront => windows.ShownWindowsFrontToBack.Where(it => it.IsOnScreen).Reverse().SelectMany(it => GetWindowAndPopups(it.Window));

   ///<summary>The frontmost window or popup that receives mouse input at <paramref name="position"/>. Null when there is none.</summary>
   public TopLevel? HitTest(PixelPoint position) => TopLevelsBackToFront.LastOrDefault(it => CanReceiveMouseInput(it) && it.ScreenBounds.Contains(position));

   ///<summary><paramref name="window"/>, followed by the popups that are open over it, in the order in which they were opened.</summary>
   public IEnumerable<TopLevel> GetWindowAndPopups(Window window) => popups.GetPopups(window).Select(it => it.Root).Prepend<TopLevel>(window);

   static bool CanReceiveMouseInput(TopLevel topLevel) => topLevel is not PopupRoot { Parent: Popup { IsHitTestVisible: false } } && topLevel.IsHitTestVisible;
}
