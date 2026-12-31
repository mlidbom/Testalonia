using Avalonia;

namespace Testalonia;

///<summary>The title bar and the edges of a window, which Windows draws.</summary>
///<remarks>A member throws an <see cref="ImpossibleUserActionException"/> when a person couldn't do that: because the window isn't shown, is minimized or has no such button, or because a dialog blocks it.</remarks>
public interface IWindowFrame
{
   ///<summary>Clicks the button that closes the window. The application can refuse to close it.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click it.</exception>
   void ClickCloseButton();

   ///<summary>Clicks the button that minimizes the window.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click it.</exception>
   void ClickMinimizeButton();

   ///<summary>Clicks the button that maximizes the window, and that restores a maximized one.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click it.</exception>
   void ClickMaximizeButton();

   ///<summary>Drags the window by its title bar, until its upper left corner is at <paramref name="position"/> on the screen.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't drag it.</exception>
   void MoveTo(PixelPoint position);

   ///<summary>Snaps the window to the left half of the screen, as with Win+Left.</summary>
   ///<remarks>Its state stays normal. Windows remembers where it was before, and shows it there again after the application has hidden it.</remarks>
   ///<exception cref="ImpossibleUserActionException">A person couldn't snap it.</exception>
   void SnapToLeftHalf();

   ///<summary>Snaps the window to the right half of the screen, as with Win+Right.</summary>
   ///<remarks>Its state stays normal. Windows remembers where it was before, and shows it there again after the application has hidden it.</remarks>
   ///<exception cref="ImpossibleUserActionException">A person couldn't snap it.</exception>
   void SnapToRightHalf();

   ///<summary>Drags the edges of the window until the area inside them has the size <paramref name="clientSize"/>, or the closest size that the window allows.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't drag them.</exception>
   void ResizeTo(Size clientSize);
}
