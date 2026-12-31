using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Testalonia.DesktopScenarios;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications;

///<summary>Plays the part of the person in a <see cref="DesktopScenario"/> with the mouse and the keyboard of an <see cref="IDesktop"/>.</summary>
sealed class PersonAtDesktop(IDesktop desktop) : IPerson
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

   public void SwitchTo(Window window) => desktop.SwitchTo(window);
   public void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None) => desktop.Mouse.Click(control, button, modifiers: modifiers);

   public void ClickWhereItIs(Control control)
   {
      var window = TopLevel.GetTopLevel(control)!;
      desktop.Mouse.Click(window, at: control.TranslatePoint(new Rect(control.Bounds.Size).Center, window));
   }

   public void ClickAt(PixelPoint position)
   {
      var inFront = desktop.TopLevels.First(it => new PixelRect(it.PointToScreen(default), PixelSize.FromSize(it.ClientSize, it.RenderScaling)).Contains(position));
      desktop.Mouse.Click(inFront, at: inFront.PointToClient(position));
   }

   public void TryTo(Action action) => Invoking(action).Must().Throw<ImpossibleUserActionException>();

   public void MoveMouseTo(Control control) => desktop.Mouse.RestOn(control);
   public void Press(PhysicalKey key) => desktop.Keyboard.Press(key);

   public void Wait()
   {
      var settled = 0;
      desktop.WaitUntil(() => ++settled > 2, "the application had time to react");
   }
}
