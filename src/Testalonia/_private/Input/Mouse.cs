using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Mouse(UiThread uiThread, MouseTargetFinder targets, TopLevelStack topLevels, WindowManager windows, Keyboard keyboard, DoubleClickSettings doubleClickSettings) : IMouse
{
   static readonly Point OutsideOfWindow = new(-1, -1);

   PixelPoint _position;

   ///<summary>What the mouse was last moved over, and has to be told when the mouse leaves it.</summary>
   TopLevel? _over;

   MouseButton? _heldButton;

   ///<summary>What gets all that the mouse does until the button is released, wherever the mouse is.</summary>
   TopLevel? _pressedIn;

   RawInputModifiers HeldInputs => keyboard.HeldModifiers | _heldButton switch
   {
      MouseButton.Left     => RawInputModifiers.LeftMouseButton,
      MouseButton.Right    => RawInputModifiers.RightMouseButton,
      MouseButton.Middle   => RawInputModifiers.MiddleMouseButton,
      MouseButton.XButton1 => RawInputModifiers.XButton1MouseButton,
      MouseButton.XButton2 => RawInputModifiers.XButton2MouseButton,
      _                    => RawInputModifiers.None
   };

   public void Click(Control control, MouseButton button = MouseButton.Left, Point? at = null) => uiThread.RunUserAction(() =>
   {
      PressOn(control, button, at, MouseAction.Click);
      ReleaseHeldButton();
   });

   public void RightClick(Control control, Point? at = null) => Click(control, MouseButton.Right, at);

   public void DoubleClick(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      PressOn(control, MouseButton.Left, at, MouseAction.DoubleClick);
      ReleaseHeldButton();
      if(topLevels.FindInFront(_position) is not {} inFront) return; // The first click closed the window.
      PressHere(inFront, MouseButton.Left, isSecondOfDoubleClick: true);
      ReleaseHeldButton();
   });

   public void MoveTo(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      if(_heldButton is null) MoveOver(targets.Find(control, at, MouseAction.Point));
      else MoveTo(MouseTargetFinder.GetPosition(control, at));
   });

   public void MoveBy(Vector offset) => uiThread.RunUserAction(() => MoveTo(_position + PixelPoint.FromPoint(new Point(offset.X, offset.Y), (_pressedIn ?? _over)?.RenderScaling ?? 1)));

   public void RestOn(Control control, Point? at = null) => uiThread.RunUserAction(() =>
   {
      MoveOver(targets.Find(control, at, MouseAction.Point));
      const int margin = 100;
      uiThread.Pump(TimeSpan.FromMilliseconds(ToolTip.GetShowDelay(control) + margin));
   });

   public void Press(Control control, MouseButton button = MouseButton.Left, Point? at = null) => uiThread.RunUserAction(() => PressOn(control, button, at, MouseAction.Click));

   public void Release() => uiThread.RunUserAction(() =>
   {
      if(_heldButton is null) throw new InvalidOperationException("No button of the mouse is held down.");
      ReleaseHeldButton();
   });

   public void Drag(Control control, Control target) => uiThread.RunUserAction(() =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      var start = _position;
      var end = MouseTargetFinder.GetPosition(target, at: null);
      MoveTo(new PixelPoint((start.X + end.X) / 2, (start.Y + end.Y) / 2));
      MoveTo(MouseTargetFinder.GetPosition(target, at: null)); // The application may have moved it since the drag began.
      ReleaseHeldButton();
   });

   public void Drag(Control control, Vector offset) => uiThread.RunUserAction(() =>
   {
      PressOn(control, MouseButton.Left, at: null, MouseAction.Drag);
      MoveBy(offset / 2);
      MoveBy(offset / 2);
      ReleaseHeldButton();
   });

   public void ScrollDown(Control control, int notches = 1) => Scroll(control, new Vector(0, -1), notches);

   public void ScrollUp(Control control, int notches = 1) => Scroll(control, new Vector(0, 1), notches);

   ///<summary>Forgets what is held down, for the next specification.</summary>
   public void Reset() => (_over, _heldButton, _pressedIn) = (null, null, null);

   void Scroll(Control control, Vector direction, int notches) => uiThread.RunUserAction(() =>
   {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(notches);
      var target = targets.Find(control, at: null, MouseAction.Scroll);
      MoveOver(target);
      for(var notch = 0; notch < notches; notch++)
      {
         target.TopLevel.MouseWheel(target.Point, direction, HeldInputs);
         uiThread.Settle();
      }
   });

   void PressOn(Control control, MouseButton button, Point? at, MouseAction action)
   {
      if(_heldButton is not null) throw new ImpossibleUserActionException($"The mouse can't press a button: the {_heldButton} button is held down already.");
      MoveOver(targets.Find(control, at, action));
      var target = targets.Find(control, at, action); // The application may have moved, covered or disabled it as the mouse got there.
      MoveOver(target);
      if(windows.Find(target.TopLevel) is {} window) windows.Activate(window);
      uiThread.Settle();
      PressHere(target.TopLevel, button, isSecondOfDoubleClick: false);
   }

   void PressHere(TopLevel topLevel, MouseButton button, bool isSecondOfDoubleClick)
   {
      var held = HeldInputs;
      (_heldButton, _pressedIn) = (button, topLevel);
      doubleClickSettings.RunPress(isSecondOfDoubleClick, () => topLevel.MouseDown(topLevel.PointToClient(_position), button, held));
      uiThread.Settle();
   }

   ///<summary>What the button was pressed in gets the release too. If the press closed it, what is in front there gets it.</summary>
   void ReleaseHeldButton()
   {
      var (button, pressedIn) = (_heldButton!.Value, _pressedIn!);
      (_heldButton, _pressedIn) = (null, null);
      var topLevel = pressedIn.IsVisible ? pressedIn : topLevels.FindInFront(_position);
      topLevel?.MouseUp(topLevel.PointToClient(_position), button, HeldInputs);
      uiThread.Settle();
   }

   void MoveOver(MouseTarget target)
   {
      Move(target.TopLevel, target.TopLevel.PointToScreen(target.Point));
   }

   void MoveTo(PixelPoint position)
   {
      if((_pressedIn is { IsVisible: true } pressedIn ? pressedIn : topLevels.FindInFront(position)) is {} topLevel) Move(topLevel, position);
      else
      {
         LeaveWindow();
         _position = position;
      }
   }

   void Move(TopLevel topLevel, PixelPoint position)
   {
      if(_over != topLevel) LeaveWindow();
      (_over, _position) = (topLevel, position);
      topLevel.MouseMove(topLevel.PointToClient(position), HeldInputs);
      uiThread.Settle();
   }

   void LeaveWindow()
   {
      if(_over is { IsVisible: true } left) left.MouseMove(OutsideOfWindow, HeldInputs);
      _over = null;
   }
}
