using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_user_looks_for_a_control_that_is_not_shown : FindingSpecification
{
   [XF] public void the_exception_lists_the_others_of_its_kind()
   {
      ShowAmongOthers(() => new Button());
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. Other Button controls shown: \"Save as\", \"Cancel\", 1 without text.");
   }

   [XF] public void the_exception_tells_when_there_is_no_other_of_its_kind()
   {
      Show("The document");
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. Other Button controls shown: none.");
   }

   [XF] public void it_is_not_found_when_it_is_hidden()
   {
      ShowAmongOthers(() => new Border { IsVisible = false, Child = new Button { Content = "Save" } });
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. Other Button controls shown: \"Save as\", \"Cancel\".");
   }

   [XF] public void it_is_not_found_in_a_minimized_window()
   {
      Desktop.GetFrame(GetWindow(ShowAmongOthers(() => new Button { Content = "Save" }))).ClickMinimizeButton();
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. Other Button controls shown: none.");
   }

   [XF] public void only_the_first_fifty_others_are_listed()
   {
      Show("Many", () => new ItemsControl { ItemsSource = Enumerable.Range(1, 60).Select(it => new Button { Content = $"{it}" }).ToList() });
      GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().EndWith("\"49\", \"50\", 10 more.");
   }
}
