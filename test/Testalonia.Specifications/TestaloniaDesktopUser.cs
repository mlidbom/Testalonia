using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications;

///<summary>Performs the user actions of a <see cref="DesktopScenario"/> on an <see cref="IDesktop"/>.</summary>
sealed class TestaloniaDesktopUser(IDesktop desktop) : IDesktopUser
{
   public void ClickCloseButton(Window window) => desktop.GetFrame(window).ClickCloseButton();
   public void ClickMinimizeButton(Window window) => desktop.GetFrame(window).ClickMinimizeButton();
   public void ClickMaximizeButton(Window window) => desktop.GetFrame(window).ClickMaximizeButton();

   public void Restore(Window window)
   {
      if(window.WindowState == WindowState.Minimized) desktop.SwitchTo(window);
      else desktop.GetFrame(window).ClickMaximizeButton();
   }

   public void SnapToRightHalf(Window window) => desktop.GetFrame(window).SnapToRightHalf();

   public void ResizeTo(Window window, Size clientSize) => desktop.GetFrame(window).ResizeTo(clientSize);

   public void SwitchTo(Window window) => desktop.SwitchTo(window);
   public void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None) => desktop.Mouse.Click(control, button, modifiers: modifiers);

   public void DoubleClick(Control control) => desktop.Mouse.DoubleClick(control);
   public void Drag(Control control, Control target) => desktop.Mouse.Drag(control, target);

   public void ClickControlPosition(Control control)
   {
      var window = TopLevel.GetTopLevel(control)!;
      desktop.Mouse.Click(window, position: control.TranslatePoint(new Rect(control.Bounds.Size).Center, window));
   }

   public void ClickAt(PixelPoint position)
   {
      var topLevel = desktop.TopLevels.First(it => GetScreenBounds(it).Contains(position));
      desktop.Mouse.Click(topLevel, position: topLevel.PointToClient(position));
   }

   public void AttemptImpossibleAction(Action action) => Invoking(action).Must().Throw<ImpossibleUserActionException>();

   public void MoveMouseTo(Control control) => desktop.Mouse.Hover(control);

   public void Scroll(Control control, ScrollDirection direction, KeyModifiers modifiers = KeyModifiers.None)
   {
      switch(direction)
      {
         case ScrollDirection.Up:    desktop.Mouse.ScrollUp(control, modifiers: modifiers); break;
         case ScrollDirection.Down:  desktop.Mouse.ScrollDown(control, modifiers: modifiers); break;
         case ScrollDirection.Left:  desktop.Mouse.ScrollLeft(control, modifiers: modifiers); break;
         case ScrollDirection.Right: desktop.Mouse.ScrollRight(control, modifiers: modifiers); break;
         default:                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
      }
   }

   public void Press(PhysicalKey key) => desktop.Keyboard.Press(key);

   public Color GetColorAt(PixelPoint position)
   {
      using var screenshot = desktop.CaptureScreenshot();
      var screenshotArea = desktop.TopLevels.Select(GetScreenBounds).Aggregate((area, bounds) => area.Union(bounds));
      return screenshot.GetColorAt(position.X - screenshotArea.X, position.Y - screenshotArea.Y);
   }

   public void Wait()
   {
      var checkCount = 0;
      desktop.WaitUntil(() => ++checkCount > 2, "the application had time to react");
   }

   static PixelRect GetScreenBounds(TopLevel topLevel) => new(topLevel.PointToScreen(default), PixelSize.FromSize(topLevel.ClientSize, topLevel.RenderScaling));
}
