using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Mouse(UiThread uiThread, MouseInput input, KeyboardInput keyboard, MouseTargetFinder targets, WindowManager windows) : IMouse
{
   public void Click(Control control, MouseButton button = MouseButton.Left, Point? at = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, button, at, MouseAction.Click);
      input.Release();
   });

   public void RightClick(Control control, Point? at = null, KeyModifiers modifiers = KeyModifiers.None) => Click(control, MouseButton.Right, at, modifiers);

   public void DoubleClick(Control control, Point? at = null, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, at, MouseAction.DoubleClick);
      input.Release();
      if(input.FindInFront() is not {} inFront) return; // The first click closed the window.
      input.Press(inFront, MouseButton.Left, isSecondOfDoubleClick: true);
      input.Release();
   });

   public void MoveTo(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) input.MoveTo(targets.Find(control, at, MouseAction.Point));
      else input.MoveTo(MouseTargetFinder.GetPosition(control, at));
   });

   public void MoveBy(Vector offset) => uiThread.RunUserAction(() => input.MoveBy(offset));

   public void RestOn(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      input.MoveTo(targets.Find(control, at, MouseAction.Point));
      const int margin = 100;
      uiThread.Pump(TimeSpan.FromMilliseconds(ToolTip.GetShowDelay(control) + margin));
   });

   public void HoldDown(Control control, MouseButton button = MouseButton.Left, Point? at = null) => uiThread.RunUserAction(() => PressOn(control, button, at, MouseAction.Click));

   public void Release() => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) throw new InvalidOperationException("No mouse button is held down.");
      input.Release();
   });

   public void Drag(Control control, Control target, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      input.MoveHalfwayTo(MouseTargetFinder.GetPosition(target, at: null));
      input.MoveTo(MouseTargetFinder.GetPosition(target, at: null)); // The application may have moved the target since the drag began.
      input.Release();
   });

   public void Drag(Control control, Vector offset, KeyModifiers modifiers = KeyModifiers.None) => RunWithKeysHeldDown(modifiers, () =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      MoveBy(offset / 2);
      MoveBy(offset / 2);
      input.Release();
   });

   public void ScrollDown(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(0, -1), notches, modifiers);

   public void ScrollUp(Control control, int notches = 1, KeyModifiers modifiers = KeyModifiers.None) => Scroll(control, new Vector(0, 1), notches, modifiers);

   void Scroll(Control control, Vector direction, int notches, KeyModifiers modifiers) => RunWithKeysHeldDown(modifiers, () =>
   {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(notches);
      var target = targets.Find(control, at: null, MouseAction.Scroll);
      input.MoveTo(target);
      for(var notch = 0; notch < notches; notch++) input.Scroll(target, direction);
   });

   void RunWithKeysHeldDown(KeyModifiers modifiers, Action action) => uiThread.RunUserAction(() => keyboard.RunWithKeysHeldDown(modifiers, action));

   ///<summary>Presses the button after it has activated the window that contains <paramref name="control"/>, as Windows does.</summary>
   void PressOn(Control control, MouseButton button, Point? at, MouseAction action)
   {
      if(input.HeldButton is {} held) throw new ImpossibleUserActionException($"A mouse button cannot be pressed: the {held} button is already held down.");
      input.MoveTo(targets.Find(control, at, action));
      var target = targets.Find(control, at, action); // The application may have moved, covered or disabled the control in response to the mouse move.
      input.MoveTo(target);
      if(windows.Find(target.TopLevel) is {} window) windows.Activate(window);
      uiThread.Settle();
      input.Press(target.TopLevel, button);
   }
}
