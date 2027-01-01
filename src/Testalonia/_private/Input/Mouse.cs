using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Mouse(UiThread uiThread, MouseInput input, KeyboardInput keyboard, MouseTargetFinder targets, WindowManager windows) : IMouse
{
   public void Click(Control control, MouseButton button = MouseButton.Left, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      //bug: When a pointer handler of the application throws an exception in PressOn, the button is never released, and each later press throws an ImpossibleUserActionException. DoubleClick and both Drag methods have the same problem, and Keyboard.PressAndRelease has it with the key.
      PressOn(control, button, position, MouseAction.Click);
      input.Release();
   });

   public void RightClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => Click(control, MouseButton.Right, position, modifiers);

   public void DoubleClick(Control control, Point? position = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, position, MouseAction.DoubleClick);
      input.Release();
      if(input.FindTopLevelUnderPointer() is not {} topLevel) return; // The first click closed the window.
      input.Press(topLevel, MouseButton.Left, isSecondOfDoubleClick: true);
      input.Release();
   });

   public void MoveTo(Control control, Point? position = null) => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) input.MoveTo(targets.Find(control, position, MouseAction.Move));
      else input.MoveTo(MouseTargetFinder.GetPosition(control, position));
   });

   public void MoveBy(Vector offset) => uiThread.RunUserAction(() => input.MoveBy(offset));

   public void Hover(Control control, Point? position = null) => uiThread.RunUserAction(() =>
   {
      input.MoveTo(targets.Find(control, position, MouseAction.Move));
      const int margin = 100;
      uiThread.Pump(TimeSpan.FromMilliseconds(ToolTip.GetShowDelay(control) + margin));
   });

   public void HoldDown(Control control, MouseButton button = MouseButton.Left, Point? position = null) => uiThread.RunUserAction(() => PressOn(control, button, position, MouseAction.Click));

   public void Release() => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) throw new InvalidOperationException("No mouse button is held down.");
      input.Release();
   });

   public void Drag(Control control, Control target, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, position: null, MouseAction.Drag);
      input.MoveHalfwayTo(MouseTargetFinder.GetPosition(target, position: null));
      input.MoveTo(MouseTargetFinder.GetPosition(target, position: null)); // The application may have moved the target since the drag began.
      input.Release();
   });

   public void Drag(Control control, Vector offset, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, position: null, MouseAction.Drag);
      MoveBy(offset / 2);
      MoveBy(offset / 2);
      input.Release();
   });

   public void ScrollDown(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(0, -1), notches, modifiers);

   public void ScrollUp(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(0, 1), notches, modifiers);

   public void ScrollLeft(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(1, 0), notches, modifiers);

   public void ScrollRight(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(-1, 0), notches, modifiers);

   void Scroll(Control control, Vector direction, int notches, KeyModifiers modifiers) => RunWithKeysHeldDown(modifiers, () =>
   {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(notches);
      var target = targets.Find(control, position: null, MouseAction.Scroll);
      input.MoveTo(target);
      for(var notch = 0; notch < notches; notch++) input.Scroll(target, direction);
   });

   void RunWithKeysHeldDown(KeyModifiers modifiers, Action action) => uiThread.RunUserAction(() => keyboard.RunWithKeysHeldDown(modifiers, action));

   ///<summary>Presses the button after it has activated the window that contains <paramref name="control"/>, as Windows does.</summary>
   void PressOn(Control control, MouseButton button, Point? position, MouseAction action)
   {
      if(input.HeldButton is {} heldButton) throw new ImpossibleUserActionException($"A mouse button cannot be pressed: the {heldButton} button is already held down.");
      input.MoveTo(targets.Find(control, position, action));
      var target = targets.Find(control, position, action); // The application may have moved, covered or disabled the control in response to the mouse move.
      input.MoveTo(target);
      if(windows.Find(target.TopLevel) is {} window) windows.Activate(window);
      uiThread.RunUntilIdle();
      input.Press(target.TopLevel, button);
   }
}
