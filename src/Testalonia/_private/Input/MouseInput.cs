using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.AvaloniaBX.InputBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Input;

///<summary>Tracks the position of the mouse pointer and the button that is held down, and sends mouse input to the window or popup that receives it on Windows.</summary>
sealed class MouseInput(UiThread uiThread, TopLevelStack topLevels, KeyboardInput keyboard, DoubleClickSettings doubleClickSettings)
{
   static readonly Point OutsideOfWindow = new(-1, -1);

   PixelPoint _position;

   ///<summary>The window or popup under the mouse pointer, which must be notified when the mouse pointer leaves it.</summary>
   TopLevel? _over;

   HeldMouseButton? _held;

   public MouseButton? HeldButton => _held?.Button;

   ///<summary>The frontmost window or popup at the position of the mouse pointer. Null when there is none.</summary>
   public TopLevel? FindInFront() => topLevels.FindInFront(_position);

   public void MoveTo(MouseTarget target)
   {
      if(_held is null) Move(target.TopLevel, target.Position);
      else MoveTo(target.Position);
   }

   public void MoveTo(PixelPoint position)
   {
      if(FindReceiver(position) is {} topLevel) Move(topLevel, position);
      else
      {
         Leave();
         _position = position;
      }
   }

   public void MoveHalfwayTo(PixelPoint position) => MoveTo(new PixelPoint((_position.X + position.X) / 2, (_position.Y + position.Y) / 2));

   public void MoveBy(Vector offset) => MoveTo(_position + PixelPoint.FromPoint(new Point(offset.X, offset.Y), (_held?.PressedIn ?? _over)?.RenderScaling ?? 1));

   ///<summary>Presses <paramref name="button"/> in <paramref name="topLevel"/> at the position of the mouse pointer, and holds it down.</summary>
   public void Press(TopLevel topLevel, MouseButton button, bool isSecondOfDoubleClick = false)
   {
      var heldBefore = HeldInputs;
      _held = new HeldMouseButton(button, topLevel);
      doubleClickSettings.RunPress(isSecondOfDoubleClick, () => topLevel.MouseDown(topLevel.PointToClient(_position), button, heldBefore));
      uiThread.Settle();
   }

   public void Release()
   {
      var button = _held!.Button;
      var topLevel = FindReceiver(_position);
      _held = null;
      topLevel?.MouseUp(topLevel.PointToClient(_position), button, HeldInputs);
      uiThread.Settle();
   }

   ///<summary>Turns the mouse wheel by one notch.</summary>
   public void Scroll(MouseTarget target, Vector direction)
   {
      target.TopLevel.MouseWheel(target.Point, direction, HeldInputs);
      uiThread.Settle();
   }

   ///<summary>Clears the held button and the window or popup under the mouse pointer, without sending mouse input.</summary>
   public void Reset() => (_over, _held) = (null, null);

   RawInputModifiers HeldInputs => keyboard.HeldModifiers | (_held?.Button.ToRawInputModifiers() ?? RawInputModifiers.None);

   ///<summary>Finds the window or popup that receives mouse input at <paramref name="position"/>: the one in which the held button was pressed, if it is still shown, or else the frontmost one at <paramref name="position"/>.</summary>
   TopLevel? FindReceiver(PixelPoint position) => _held is { PressedIn: { IsVisible: true } pressedIn } ? pressedIn : topLevels.FindInFront(position);

   void Move(TopLevel topLevel, PixelPoint position)
   {
      if(_over != topLevel) Leave();
      (_over, _position) = (topLevel, position);
      topLevel.MouseMove(topLevel.PointToClient(position), HeldInputs);
      uiThread.Settle();
   }

   void Leave()
   {
      if(_over is { IsVisible: true } left) left.MouseMove(OutsideOfWindow, HeldInputs);
      _over = null;
   }

   ///<param name="Button">The button that is held down.</param>
   ///<param name="PressedIn">The window or popup that captures the mouse: it receives all mouse input until the button is released, regardless of the position of the mouse pointer.</param>
   sealed record HeldMouseButton(MouseButton Button, TopLevel PressedIn);
}
