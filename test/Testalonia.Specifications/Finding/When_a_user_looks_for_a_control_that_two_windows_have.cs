using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_user_looks_for_a_control_that_two_windows_have : FindingSpecification
{
   readonly Button _first = ShowAmongOthers(() => new Button { Content = "Save" }, "First");
   readonly Button _second = ShowAmongOthers(() => new Button { Content = "Save", ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } } }, "Second", new PixelPoint(800, 0));

   [XF] public void the_exception_tells_to_look_only_in_the_right_window() =>
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("2 controls match Button \"Save\". To find one of them, specify the window that contains it, or search with the methods of Avalonia, such as GetVisualDescendants.");

   [XF] public void it_is_found_in_the_window_that_is_specified()
   {
      Desktop.Find<Button>("Save", GetWindow(_first)).Must().ReferenceEqual(_first);
      Desktop.Find<Button>("Save", GetWindow(_second)).Must().ReferenceEqual(_second);
   }

   [XF] public void it_is_found_in_a_menu_over_the_window_that_is_specified()
   {
      Mouse.RightClick(_second);
      Desktop.Find<MenuItem>("Copy", GetWindow(_second));
      GetExceptionMessage(() => Desktop.Find<MenuItem>("Copy", GetWindow(_first))).Must().Be("No MenuItem \"Copy\" is shown in the window \"First\". Other MenuItem controls shown in the window \"First\": none.");
   }

   [XF] public void the_exception_tells_when_the_window_that_is_specified_is_minimized()
   {
      Desktop.GetFrame(GetWindow(_first)).ClickMinimizeButton();
      GetExceptionMessage(() => Desktop.Find<Button>("Save", GetWindow(_first))).Must().Be("Controls cannot be found in the window \"First\": the window is not shown, or it or its owner is minimized.");
   }
}
