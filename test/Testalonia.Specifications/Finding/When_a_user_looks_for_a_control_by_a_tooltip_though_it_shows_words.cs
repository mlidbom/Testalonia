using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_user_looks_for_a_control_by_a_tooltip_though_it_shows_words : FindingSpecification
{
   public When_a_user_looks_for_a_control_by_a_tooltip_though_it_shows_words() => ShowAmongOthers(() => new Button { Content = "Save all", [ToolTip.TipProperty] = "Save" });

   [XF] public void it_is_not_found() => GetExceptionMessage(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. Other Button controls shown: \"Save as\", \"Save all\", \"Cancel\".");
}
