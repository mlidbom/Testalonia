using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.AvaloniaBX.InputBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Input;

///<summary>Where the mouse is on the screen, and which button is held down. Sends what the mouse does to the window or popup that gets it on Windows.</summary>
sealed class MouseInput(UiThread uiThread, TopLevelStack topLevels, KeyboardInput keyboard, DoubleClickSettings doubleClickSettings)
{
   static readonly Point OutsideOfWindow = new(-1, -1);

   PixelPoint _position;

   ///<summary>What the mouse was last moved over, and has to be told when the mouse leaves it.</summary>
   TopLevel? _over;

   HeldMouseButton? _held;

   ///<summary>Null when none is held down.</summary>
   public MouseButton? HeldButton => _held?.Button;

   ///<summary>The window or popup that the mouse is over. Null when nothing is there.</summary>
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

   ///<summary>Presses <paramref name="button"/> in <paramref name="topLevel"/>, where the mouse is, and holds it down.</summary>
   public void Press(TopLevel topLevel, MouseButton button, bool isSecondOfDoubleClick = false)
   {
      var heldBefore = HeldInputs;
      _held = new HeldMouseButton(button, topLevel);
      doubleClickSettings.RunPress(isSecondOfDoubleClick, () => topLevel.MouseDown(topLevel.PointToClient(_position), button, heldBefore));
      uiThread.Settle();
   }

   ///<summary>Releases the button that is held down.</summary>
   public void Release()
   {
      var button = _held!.Button;
      var topLevel = FindReceiver(_position);
      _held = null;
      topLevel?.MouseUp(topLevel.PointToClient(_position), button, HeldInputs);
      uiThread.Settle();
   }

   ///<summary>Turns the wheel by one notch.</summary>
   public void Scroll(MouseTarget target, Vector direction)
   {
      target.TopLevel.MouseWheel(target.Point, direction, HeldInputs);
      uiThread.Settle();
   }

   ///<summary>Forgets what is held down, for the next specification.</summary>
   public void Reset() => (_over, _held) = (null, null);

   RawInputModifiers HeldInputs => keyboard.HeldModifiers | (_held?.Button.ToRawInputModifiers() ?? RawInputModifiers.None);

   ///<summary>Finds what gets what the mouse does at <paramref name="position"/>: what the button that is held down was pressed in, unless the press closed that, or else what is in front there.</summary>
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
   ///<param name="PressedIn">What gets all that the mouse does until the button is released, wherever the mouse is.</param>
   sealed record HeldMouseButton(MouseButton Button, TopLevel PressedIn);
}
