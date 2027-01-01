using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Mouse(UiThread uiThread, MouseInput input, KeyboardInput keyboard, MouseTargetFinder targets, WindowManager windows) : IMouse
{
   readonly ControlScroller _controlScroller = new(input, targets);

   public void Click(Control control, MouseButton button = MouseButton.Left, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () => input.Click(PreparePress(control, position, MouseAction.Click), button));

   public void RightClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => Click(control, MouseButton.Right, position, modifiers);

   public void DoubleClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      input.Click(PreparePress(control, position, MouseAction.DoubleClick), MouseButton.Left);
      if(input.FindTopLevelUnderPointer() is {} topLevel) input.Click(topLevel, MouseButton.Left, isSecondOfDoubleClick: true); // Null when the first click closed the window.
   });

   public void MoveTo(Control control, Point? position = null) => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) input.MoveTo(targets.Find(control, position, MouseAction.Move));
      else input.MoveTo(targets.GetDragPosition(control, position));
   });

   public void MoveBy(Vector offset) => uiThread.RunUserAction(() => input.MoveBy(offset));

   public void Hover(Control control, Point? position = null) => uiThread.RunUserAction(() =>
   {
      input.MoveTo(targets.Find(control, position, MouseAction.Move));
      const int margin = 100;
      uiThread.Pump(TimeSpan.FromMilliseconds(ToolTip.GetShowDelay(control) + margin));
   });

   public void HoldDown(Control control, MouseButton button = MouseButton.Left, Point? position = null) => uiThread.RunUserAction(() => input.Press(PreparePress(control, position, MouseAction.Click), button));

   public void Release() => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) throw new InvalidOperationException("No mouse button is held down.");
      input.Release();
   });

   public void Drag(Control control, Control target, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () => input.Drag(PreparePress(control, position: null, MouseAction.Drag), move: () =>
   {
      input.MoveHalfwayTo(targets.GetDragPosition(target, position: null));
      input.MoveTo(targets.GetDragPosition(target, position: null)); // The application may have moved the target since the drag began.
   }));

   public void Drag(Control control, Vector offset, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () => input.Drag(PreparePress(control, position: null, MouseAction.Drag), move: () =>
   {
      MoveBy(offset / 2);
      MoveBy(offset / 2);
   }));

   public void ScrollDown(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, WheelDirection.Down, notches, modifiers);

   public void ScrollUp(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, WheelDirection.Up, notches, modifiers);

   public void ScrollLeft(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, WheelDirection.Left, notches, modifiers);

   public void ScrollRight(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, WheelDirection.Right, notches, modifiers);

   public void ScrollIntoView(Control control) => uiThread.RunUserAction(() => _controlScroller.ScrollIntoView(control));

   void Scroll(Control control, Vector direction, int notches, KeyModifiers modifiers) => RunWithKeysHeldDown(modifiers, () =>
   {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(notches);
      var target = targets.Find(control, position: null, MouseAction.Scroll);
      input.MoveTo(target);
      for(var notch = 0; notch < notches; notch++) input.Scroll(target, direction);
   });

   void RunWithKeysHeldDown(KeyModifiers modifiers, Action action) => uiThread.RunUserAction(() => keyboard.RunWithKeysHeldDown(modifiers, action));

   ///<summary>Moves the mouse pointer to <paramref name="control"/> and activates its window, as Windows does before the window receives the press. Returns the window or popup that receives the press.</summary>
   ///<exception cref="ImpossibleUserActionException">The button cannot be pressed on the control.</exception>
   TopLevel PreparePress(Control control, Point? position, MouseAction action)
   {
      if(input.HeldButton is {} heldButton) throw new ImpossibleUserActionException($"A mouse button cannot be pressed: the {heldButton} button is already held down.");
      input.MoveTo(targets.Find(control, position, action));
      var target = targets.Find(control, position, action); // The application may have moved, covered or disabled the control in response to the mouse move.
      input.MoveTo(target);
      if(windows.Find(target.TopLevel) is {} window) windows.Activate(window);
      uiThread.RunUntilIdle();
      return target.TopLevel;
   }
}
