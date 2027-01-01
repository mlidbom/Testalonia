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
sealed class MouseInput(UiThread uiThread, DesktopScreen screen, TopLevelStack topLevels, KeyboardInput keyboard, DoubleClickSettings doubleClickSettings)
{
   static readonly Point PositionOutsideWindow = new(-1, -1);

   PixelPoint _position;

   ///<summary>The window or popup under the mouse pointer, which must be notified when the mouse pointer leaves it. Null when there is none, or when it has closed.</summary>
   TopLevel? _pointerOverTopLevel;

   HeldMouseButton? _heldMouseButton;

   public MouseButton? HeldButton => _heldMouseButton?.Button;

   ///<summary>The frontmost window or popup at the position of the mouse pointer. Null when there is none.</summary>
   public TopLevel? FindTopLevelUnderPointer() => topLevels.HitTest(_position);

   public void MoveTo(MouseTarget target)
   {
      if(_heldMouseButton is null) Move(target.TopLevel, target.Position);
      else MoveTo(target.Position);
   }

   ///<summary>Moves the mouse pointer to <paramref name="requestedPosition"/>, or to the edge of the screen if that position is outside it.</summary>
   public void MoveTo(PixelPoint requestedPosition)
   {
      var position = screen.StopAtEdge(requestedPosition);
      if(FindReceiver(position) is {} topLevel) Move(topLevel, position);
      else
      {
         Leave();
         _position = position;
      }
   }

   public void MoveHalfwayTo(PixelPoint position) => MoveTo(new PixelPoint((_position.X + position.X) / 2, (_position.Y + position.Y) / 2));

   public void MoveBy(Vector offset) => MoveTo(_position + PixelPoint.FromPoint(new Point(offset.X, offset.Y), RenderScaling));

   ///<summary>Presses <paramref name="button"/> in <paramref name="topLevel"/> at the position of the mouse pointer, and holds it down.</summary>
   public void Press(TopLevel topLevel, MouseButton button, bool isSecondOfDoubleClick = false)
   {
      var previousModifiers = HeldInputModifiers;
      ClearWhenClosed(topLevel);
      _heldMouseButton = new HeldMouseButton(button, topLevel);
      doubleClickSettings.RunPress(isSecondOfDoubleClick, () => topLevel.MouseDown(topLevel.PointToClient(_position), button, previousModifiers));
      uiThread.RunUntilIdle();
   }

   ///<summary>Presses and releases <paramref name="button"/> in <paramref name="topLevel"/> at the position of the mouse pointer.</summary>
   public void Click(TopLevel topLevel, MouseButton button, bool isSecondOfDoubleClick = false) => GuaranteedRelease.Run(press: () => Press(topLevel, button, isSecondOfDoubleClick), ReleaseIfHeldDown);

   ///<summary>Executes <paramref name="move"/>, which moves the mouse pointer, while the left button is held down. The press is in <paramref name="topLevel"/> at the position of the mouse pointer.</summary>
   public void Drag(TopLevel topLevel, Action move) => GuaranteedRelease.Run(press: () =>
   {
      Press(topLevel, MouseButton.Left);
      move();
   }, ReleaseIfHeldDown);

   ///<summary>A handler of the application can have released the button already, for example by closing all windows of the desktop.</summary>
   void ReleaseIfHeldDown()
   {
      if(_heldMouseButton is not null) Release();
   }

   public void Release()
   {
      var button = _heldMouseButton!.Button;
      var topLevel = FindReceiver(_position);
      _heldMouseButton = null;
      topLevel?.MouseUp(topLevel.PointToClient(_position), button, HeldInputModifiers);
      uiThread.RunUntilIdle();
   }

   ///<summary>Turns or tilts the mouse wheel by one notch.</summary>
   public void Scroll(MouseTarget target, Vector direction)
   {
      target.TopLevel.MouseWheel(target.Point, direction, HeldInputModifiers);
      uiThread.RunUntilIdle();
   }

   ///<summary>Clears the held button and the window or popup under the mouse pointer, without sending mouse input.</summary>
   public void Reset() => (_pointerOverTopLevel, _heldMouseButton) = (null, null);

   RawInputModifiers HeldInputModifiers => keyboard.HeldModifiers | (_heldMouseButton?.Button.ToRawInputModifiers() ?? RawInputModifiers.None);

   ///<summary>The render scaling of the window or popup that captures the mouse while a button is held down, or else of the one under the mouse pointer. 1 when there is none, or when it has closed.</summary>
   double RenderScaling => (_heldMouseButton is null ? _pointerOverTopLevel : _heldMouseButton.CapturingTopLevel)?.RenderScaling ?? 1;

   ///<summary>Finds the window or popup that receives mouse input at <paramref name="position"/>: the one in which the held button was pressed, if it is still shown, or else the frontmost one at <paramref name="position"/>.</summary>
   TopLevel? FindReceiver(PixelPoint position) => _heldMouseButton is { CapturingTopLevel: { IsVisible: true } capturingTopLevel } ? capturingTopLevel : topLevels.HitTest(position);

   void Move(TopLevel topLevel, PixelPoint position)
   {
      if(_pointerOverTopLevel != topLevel) Leave();
      ClearWhenClosed(topLevel);
      (_pointerOverTopLevel, _position) = (topLevel, position);
      topLevel.MouseMove(topLevel.PointToClient(position), HeldInputModifiers);
      uiThread.RunUntilIdle();
   }

   void Leave()
   {
      if(_pointerOverTopLevel is { IsVisible: true } topLevel) topLevel.MouseMove(PositionOutsideWindow, HeldInputModifiers);
      _pointerOverTopLevel = null;
   }

   ///<summary>Clears the references to <paramref name="topLevel"/> when it closes. Otherwise, it would stay in memory until the next mouse input.</summary>
   void ClearWhenClosed(TopLevel topLevel)
   {
      topLevel.Closed -= OnClosed; // Prevents a second subscription.
      topLevel.Closed += OnClosed;
   }

   void OnClosed(object? topLevel, EventArgs closed)
   {
      if(_pointerOverTopLevel == topLevel) _pointerOverTopLevel = null;
      if(_heldMouseButton is {} heldButton && heldButton.CapturingTopLevel == topLevel) _heldMouseButton = heldButton with { CapturingTopLevel = null };
   }

   ///<param name="Button">The button that is held down.</param>
   ///<param name="CapturingTopLevel">The window or popup that captures the mouse: it receives all mouse input until the button is released, regardless of the position of the mouse pointer. Null after it has closed.</param>
   sealed record HeldMouseButton(MouseButton Button, TopLevel? CapturingTopLevel);
}
