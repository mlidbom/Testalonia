using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Mouse(UiThread uiThread, MouseInput input, MouseTargetFinder targets, WindowManager windows) : IMouse
{
   public void Click(Control control, MouseButton button = MouseButton.Left, Point? at = null) => uiThread.RunUserAction(() =>
   {
      PressOn(control, button, at, MouseAction.Click);
      input.Release();
   });

   public void RightClick(Control control, Point? at = null) => Click(control, MouseButton.Right, at);

   public void DoubleClick(Control control, Point? at = null) => uiThread.RunUserAction(() =>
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

   //bug: While a button is held down, the window that it was pressed in is told that the mouse is at -1, -1 when the control is in another window. MoveTo doesn't do that. Scroll does too.
   public void RestOn(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      input.MoveTo(targets.Find(control, at, MouseAction.Point));
      const int margin = 100;
      uiThread.Pump(TimeSpan.FromMilliseconds(ToolTip.GetShowDelay(control) + margin));
   });

   public void Press(Control control, MouseButton button = MouseButton.Left, Point? at = null) => uiThread.RunUserAction(() => PressOn(control, button, at, MouseAction.Click));

   public void Release() => uiThread.RunUserAction(() =>
   {
      if(input.HeldButton is null) throw new InvalidOperationException("No button of the mouse is held down.");
      input.Release();
   });

   public void Drag(Control control, Control target) => uiThread.RunUserAction(() =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      input.MoveHalfwayTo(MouseTargetFinder.GetPosition(target, at: null));
      input.MoveTo(MouseTargetFinder.GetPosition(target, at: null)); // The application may have moved it since the drag began.
      input.Release();
   });

   public void Drag(Control control, Vector offset) => uiThread.RunUserAction(() =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      MoveBy(offset / 2);
      MoveBy(offset / 2);
      input.Release();
   });

   public void ScrollDown(Control control, int notches = 1) => Scroll(control, new Vector(0, -1), notches);

   public void ScrollUp(Control control, int notches = 1) => Scroll(control, new Vector(0, 1), notches);

   void Scroll(Control control, Vector direction, int notches) => uiThread.RunUserAction(() =>
   {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(notches);
      var target = targets.Find(control, at: null, MouseAction.Scroll);
      input.MoveTo(target);
      for(var notch = 0; notch < notches; notch++) input.Scroll(target, direction);
   });

   ///<summary>A press activates the window that it hits.</summary>
   void PressOn(Control control, MouseButton button, Point? at, MouseAction action)
   {
      if(input.HeldButton is {} held) throw new ImpossibleUserActionException($"The mouse can't press a button: the {held} button is held down already.");
      input.MoveTo(targets.Find(control, at, action));
      var target = targets.Find(control, at, action); // The application may have moved, covered or disabled it as the mouse got there.
      input.MoveTo(target);
      if(windows.Find(target.TopLevel) is {} window) windows.Activate(window);
      uiThread.Settle();
      input.Press(target.TopLevel, button);
   }
}
