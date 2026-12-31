using Avalonia.Automation;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_that_shows_only_an_icon : FindingSpecification
{
   [XF] public void it_is_found_by_its_tooltip()
   {
      var save = ShowAmongOthers(() => new Button { Content = CreateIcon(), [ToolTip.TipProperty] = "Save" });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_by_a_text_in_its_tooltip()
   {
      var save = ShowAmongOthers(() => new Button { Content = CreateIcon(), [ToolTip.TipProperty] = new TextBlock { Text = "Save" } });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_by_its_name_for_screen_readers()
   {
      var save = ShowAmongOthers(() => new Button { Content = CreateIcon(), [AutomationProperties.NameProperty] = "Save" });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_by_its_tooltip_when_the_icon_is_a_character()
   {
      var close = ShowAmongOthers(() => new Button { Content = "×", [ToolTip.TipProperty] = "Close" });
      Desktop.Find<Button>("Close").Must().ReferenceEqual(close);
      Desktop.Find<Button>("×").Must().ReferenceEqual(close);
   }
}
