using Avalonia.Automation;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_user_looks_for_a_text_box_that_has_been_typed_in : FindingSpecification
{
   readonly TextBox _name;

   public When_a_user_looks_for_a_text_box_that_has_been_typed_in()
   {
      _name = ShowAmongOthers(() => new TextBox { [AutomationProperties.NameProperty] = "Name" });
      Mouse.Click(_name);
      Keyboard.Type("Anna");
   }

   [XF] public void it_is_found_by_its_name_for_screen_readers_whatever_is_typed_in_it() => Desktop.Find<TextBox>("Name").Must().ReferenceEqual(_name);
   [XF] public void it_is_not_found_by_what_is_typed_in_it() => GetExceptionMessage(() => Desktop.Find<TextBox>("Anna")).Must().Be("No TextBox \"Anna\" is shown. Other TextBox controls shown: \"Name\".");
}
