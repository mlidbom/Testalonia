using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_that_two_windows_have : FindingSpecification
{
   readonly Button _first = ShowAmongOthers(() => new Button { Content = "Save" }, "First");
   readonly Button _second = ShowAmongOthers(() => new Button { Content = "Save", ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } } }, "Second", new PixelPoint(800, 0));

   [XF] public void the_exception_tells_to_look_only_in_the_right_window() =>
      GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("The Button \"Save\" is shown 2 times. Find the right one with Avalonia's own methods, such as GetVisualDescendants, or look only in the window that it's in.");

   [XF] public void it_is_found_in_the_window_that_is_told()
   {
      Desktop.Find<Button>("Save", GetWindow(_first)).Must().ReferenceEqual(_first);
      Desktop.Find<Button>("Save", GetWindow(_second)).Must().ReferenceEqual(_second);
   }

   [XF] public void it_is_found_in_a_menu_over_the_window_that_is_told()
   {
      Mouse.RightClick(_second);
      Desktop.Find<MenuItem>("Copy", GetWindow(_second));
      GetRefusal(() => Desktop.Find<MenuItem>("Copy", GetWindow(_first))).Must().Be("No MenuItem \"Copy\" is shown in the window \"First\". No other MenuItem is shown either.");
   }

   [XF] public void the_exception_tells_when_the_window_that_is_told_is_minimized()
   {
      Desktop.GetFrame(GetWindow(_first)).ClickMinimizeButton();
      GetRefusal(() => Desktop.Find<Button>("Save", GetWindow(_first))).Must().Be("Nothing can be found in the window \"First\": it isn't on the screen, because it's closed, hidden or minimized.");
   }
}
