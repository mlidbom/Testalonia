using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Testalonia;

///<summary>
/// The mouse of an <see cref="IDesktop"/>. It does what a real one does: a click activates the window that it hits, and hits what is in front.<br/>
/// Two clicks are never a double-click, however soon one follows the other: only <see cref="DoubleClick"/> is.
///</summary>
///<remarks>
/// <b>Where it points:</b> <c>at</c> is a point in the control, from its upper left corner. Without it, the mouse points at the middle of the part of the control that can be seen.<br/>
/// <b>Which keys are held down:</b> those for <c>modifiers</c>, such as <see cref="KeyModifiers.Control"/>. They are pressed before, and released afterwards, also when the member throws an exception.<br/>
/// For several actions in a row, <see cref="IKeyboard.HoldDown"/> holds a key down until <see cref="IKeyboard.Release"/>.<br/>
/// <b>What it refuses:</b> a member that takes a control throws an <see cref="ImpossibleUserActionException"/> when a person couldn't do that to the control, because it's disabled, hidden, covered,<br/>
/// scrolled out of sight, or in a window that a dialog blocks. The message tells which.
///</remarks>
public interface IMouse
{
   ///<summary>Presses <paramref name="button"/> on <paramref name="control"/>, and releases it.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click the control.</exception>
   void Click(Control control, MouseButton button = MouseButton.Left, Point? at = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Clicks two times with the left button, fast enough for a double-click.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click the control.</exception>
   void DoubleClick(Control control, Point? at = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Clicks with the right button.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't click the control.</exception>
   void RightClick(Control control, Point? at = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Moves the mouse to <paramref name="control"/>, which may be disabled. While a button is held down, it can be moved to anything, also to a point outside of the control.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't point at the control.</exception>
   void MoveTo(Control control, Point? at = null);

   ///<summary>Moves the mouse from where it is.</summary>
   void MoveBy(Vector offset);

   ///<summary>Moves the mouse to <paramref name="control"/>, and leaves it there for long enough to open the tooltip.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't point at the control.</exception>
   void RestOn(Control control, Point? at = null);

   ///<summary>Presses the button on <paramref name="control"/>, and holds it down until <see cref="Release"/>.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't press the button there.</exception>
   void HoldDown(Control control, MouseButton button = MouseButton.Left, Point? at = null);

   ///<summary>Releases the button that is held down, where the mouse is.</summary>
   ///<exception cref="InvalidOperationException">No button is held down.</exception>
   void Release();

   ///<summary>Drags from <paramref name="control"/> to <paramref name="target"/> with the left button.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't press the button there.</exception>
   void Drag(Control control, Control target, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Drags <paramref name="control"/> by <paramref name="offset"/> with the left button.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't press the button there.</exception>
   void Drag(Control control, Vector offset, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Turns the wheel over <paramref name="control"/> so that the content moves up, and what is below comes into sight.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't point at the control.</exception>
   void ScrollDown(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Turns the wheel over <paramref name="control"/> so that the content moves down, and what is above comes into sight.</summary>
   ///<exception cref="ImpossibleUserActionException">A person couldn't point at the control.</exception>
   void ScrollUp(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);
}
