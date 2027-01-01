using Avalonia;
using Avalonia.Controls;

namespace Testalonia;

///<summary>The frame of a window: the title bar and the borders, which Windows draws.</summary>
///<remarks>
/// Each member activates the window before it performs its action.<br/>
/// Each member throws an <see cref="ImpossibleUserActionException"/> when the action is not possible, because:<br/>
/// - the window is not shown<br/>
/// - the window or its owner is minimized<br/>
/// - a modal dialog blocks input to the window<br/>
/// - <see cref="Window.WindowDecorations"/> is <see cref="WindowDecorations.None"/><br/>
/// - the window does not allow the action, as documented for the member
///</remarks>
public interface IWindowFrame
{
   ///<summary>Clicks the close button. The application can cancel the closing.</summary>
   ///<exception cref="ImpossibleUserActionException">The button cannot be clicked.</exception>
   void ClickCloseButton();

   ///<summary>Clicks the minimize button.</summary>
   ///<exception cref="ImpossibleUserActionException">The button cannot be clicked, for example because <see cref="Window.CanMinimize"/> is false.</exception>
   void ClickMinimizeButton();

   ///<summary>Clicks the maximize button, which maximizes the window, or restores it if it is maximized.</summary>
   ///<exception cref="ImpossibleUserActionException">The button cannot be clicked, for example because <see cref="Window.CanMaximize"/> or <see cref="Window.CanResize"/> is false.</exception>
   void ClickMaximizeButton();

   ///<summary>Drags the window by its title bar until its upper left corner is at <paramref name="position"/> on the screen.</summary>
   ///<exception cref="ImpossibleUserActionException">The window cannot be dragged.</exception>
   void MoveTo(PixelPoint position);

   ///<summary>Snaps the window to the left half of the screen, as Win+Left does.</summary>
   ///<remarks>
   /// <see cref="Window.WindowState"/> of a snapped window is <see cref="WindowState.Normal"/>.<br/>
   /// The window returns to the position and size that it had before it was snapped when it is maximized and then restored, or hidden and then shown again.
   ///</remarks>
   ///<exception cref="ImpossibleUserActionException">The window cannot be snapped, for example because <see cref="Window.CanResize"/> is false.</exception>
   void SnapToLeftHalf();

   ///<summary>Snaps the window to the right half of the screen, as Win+Right does.</summary>
   ///<remarks>
   /// <see cref="Window.WindowState"/> of a snapped window is <see cref="WindowState.Normal"/>.<br/>
   /// The window returns to the position and size that it had before it was snapped when it is maximized and then restored, or hidden and then shown again.
   ///</remarks>
   ///<exception cref="ImpossibleUserActionException">The window cannot be snapped, for example because <see cref="Window.CanResize"/> is false.</exception>
   void SnapToRightHalf();

   ///<summary>Drags the lower right corner of the window until its client area has the size <paramref name="clientSize"/>, or the nearest size that the window and the screen allow.</summary>
   ///<remarks>
   /// The corner stops at the edge of the screen, and the upper left corner does not move. The maximum size therefore depends on the position of the window:<br/>
   /// move the window up or to the left first, with <see cref="MoveTo"/>, or specify a larger screen with <see cref="DesktopOptions.ScreenSize"/>.<br/>
   /// The title bar and the borders need room too. At the position 0, 0, the maximum client area is 8 pixels less wide and 31 pixels less high than the screen.<br/>
   /// A window that is partly above the screen is also moved down to the upper edge of the screen, as on Windows.
   ///</remarks>
   ///<exception cref="ImpossibleUserActionException">The window cannot be resized, for example because <see cref="Window.CanResize"/> is false, or because the window is maximized or full screen.</exception>
   void ResizeTo(Size clientSize);
}
