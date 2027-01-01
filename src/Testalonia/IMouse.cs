using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Testalonia;

///<summary>
/// The mouse of an <see cref="IDesktop"/>. A button press activates the window under the mouse pointer, and is received by the frontmost control at that position.<br/>
/// Two calls of <see cref="Click"/> never produce a double-click, regardless of the time between them. Only <see cref="DoubleClick"/> does.
///</summary>
///<remarks>
/// <b>Target position:</b> <c>position</c> is relative to the upper left corner of the control. When it is null, the target position is the center of the part of the control that is visible and on the screen.<br/>
/// <b>Modifier keys:</b> the keys for <c>modifiers</c>, such as <see cref="KeyModifiers.Control"/>, are held down during the call. They are released also when the call throws an exception.<br/>
/// To hold a key down during several calls, use <see cref="IKeyboard.HoldDown"/> and <see cref="IKeyboard.Release"/>.<br/>
/// <b>Mouse button:</b> a click or a drag releases the button also when the call throws an exception. Only <see cref="HoldDown"/> leaves it held down, until <see cref="Release"/> is called.<br/>
/// <b>Impossible actions:</b> a member that has a control as parameter throws an <see cref="ImpossibleUserActionException"/> when the action is not possible, because the control is disabled, hidden,<br/>
/// covered, scrolled out of view or outside the screen, because a modal dialog blocks input to its window, or because a mouse button is already held down. The message states the reason.<br/>
/// <b>Edge of the screen:</b> the mouse pointer stops there, also while a button is held down. <see cref="DesktopOptions.ScreenSize"/> specifies the size of the screen.
///</remarks>
public interface IMouse
{
   ///<summary>Clicks <paramref name="control"/> with <paramref name="button"/>.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be clicked.</exception>
   void Click(Control control, MouseButton button = MouseButton.Left, Point? position = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Double-clicks <paramref name="control"/> with the left button.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be clicked.</exception>
   void DoubleClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Clicks <paramref name="control"/> with the right button.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be clicked.</exception>
   void RightClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Moves the mouse pointer to <paramref name="control"/>, which can be disabled.</summary>
   ///<remarks>
   /// While a button is held down, the mouse pointer can be moved to any position on the screen, such as a covered control or a position outside the control. It stops at the edge of the screen.<br/>
   /// When <paramref name="position"/> is null, the target position is then the center of the control, including parts that are not visible.
   ///</remarks>
   ///<exception cref="ImpossibleUserActionException">The mouse pointer cannot reach the control.</exception>
   void MoveTo(Control control, Point? position = null);

   ///<summary>Moves the mouse pointer by <paramref name="offset"/> from its current position. It stops at the edge of the screen.</summary>
   void MoveBy(Vector offset);

   ///<summary>Moves the mouse pointer to <paramref name="control"/>, and waits until the show delay of the control's <see cref="ToolTip"/> has elapsed, so that a tooltip opens.</summary>
   ///<exception cref="ImpossibleUserActionException">The mouse pointer cannot reach the control.</exception>
   void Hover(Control control, Point? position = null);

   ///<summary>Presses <paramref name="button"/> on <paramref name="control"/> and holds it down until <see cref="Release"/> is called.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be clicked.</exception>
   void HoldDown(Control control, MouseButton button = MouseButton.Left, Point? position = null);

   ///<summary>Releases the button that is held down, at the current position of the mouse pointer.</summary>
   ///<exception cref="InvalidOperationException">No button is held down.</exception>
   void Release();

   ///<summary>Drags from <paramref name="control"/> to the center of <paramref name="target"/> with the left button. The drag ends at the edge of the screen when that center is outside it.</summary>
   ///<exception cref="ImpossibleUserActionException"><paramref name="control"/> cannot be dragged, or <paramref name="target"/> is not in a window or popup that is shown, or is entirely outside the screen.</exception>
   void Drag(Control control, Control target, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Drags <paramref name="control"/> by <paramref name="offset"/> with the left button. The drag ends at the edge of the screen when it would go beyond it.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be dragged.</exception>
   void Drag(Control control, Vector offset, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Turns the mouse wheel by <paramref name="notches"/> over <paramref name="control"/>, in the direction that scrolls down: content below the visible part comes into view.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be scrolled.</exception>
   ///<exception cref="ArgumentOutOfRangeException"><paramref name="notches"/> is less than 1.</exception>
   void ScrollDown(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Turns the mouse wheel by <paramref name="notches"/> over <paramref name="control"/>, in the direction that scrolls up: content above the visible part comes into view.</summary>
   ///<exception cref="ImpossibleUserActionException">The control cannot be scrolled.</exception>
   ///<exception cref="ArgumentOutOfRangeException"><paramref name="notches"/> is less than 1.</exception>
   void ScrollUp(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Tilts the mouse wheel to the left by <paramref name="notches"/> over <paramref name="control"/>: content to the left of the visible part comes into view.</summary>
   ///<inheritdoc cref="ScrollRight" path="/remarks|/exception"/>
   void ScrollLeft(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Tilts the mouse wheel to the right by <paramref name="notches"/> over <paramref name="control"/>: content to the right of the visible part comes into view.</summary>
   ///<remarks>
   /// A horizontal movement on a touchpad has the same effect. With a mouse wheel that cannot be tilted, a user scrolls horizontally by holding Shift down:<br/>
   /// <c>ScrollDown(control, modifiers: KeyModifiers.Shift)</c>. The application then receives a vertical <see cref="PointerWheelEventArgs.Delta"/> with the modifier Shift.
   ///</remarks>
   ///<exception cref="ImpossibleUserActionException">The control cannot be scrolled.</exception>
   ///<exception cref="ArgumentOutOfRangeException"><paramref name="notches"/> is less than 1.</exception>
   void ScrollRight(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>
   /// Turns the mouse wheel until <paramref name="control"/> is entirely visible, one notch at a time. Does nothing when it already is.<br/>
   /// <c>desktop.Mouse.ScrollIntoView(saveButton); desktop.Mouse.Click(saveButton);</c>
   ///</summary>
   ///<remarks>
   /// The mouse wheel is turned, or tilted, over the control that scrolls <paramref name="control"/>, such as a list or a page. When that control is out of view too, it is brought into view first.<br/>
   /// <b>The control can remain partly hidden</b> when it is larger than the visible area, or when one notch scrolls too far. A click is then possible in its visible part.<br/>
   /// <b>A row of a virtualizing list</b> that is not near the visible area has no control yet. Scroll the list with <see cref="ScrollDown"/> until it exists.
   ///</remarks>
   ///<param name="control">The control, which can be disabled.</param>
   ///<exception cref="ImpossibleUserActionException">
   /// No part of the control can be brought into view with the mouse wheel. The message states the reason, for example that nothing scrolls the control, that it is hidden,<br/>
   /// or that another window covers the control that scrolls it.
   ///</exception>
   void ScrollIntoView(Control control);
}
