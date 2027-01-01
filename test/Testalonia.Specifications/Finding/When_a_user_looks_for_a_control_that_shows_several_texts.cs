using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_user_looks_for_a_control_that_shows_several_texts : FindingSpecification
{
   public When_a_user_looks_for_a_control_that_shows_several_texts() =>
      Show("Dictionary", () => new ListBox { Items = { CreateRow("inu", "dog"), CreateRow("neko", "cat") } });

   static ListBoxItem CreateRow(string word, string translation) => new() { Content = new StackPanel { Children = { new TextBlock { Text = word }, new TextBlock { Text = translation } } } };

   [XF] public void it_is_found_by_each_of_them() => Desktop.Find<ListBoxItem>("neko").Must().ReferenceEqual(Desktop.Find<ListBoxItem>("cat"));
   [XF] public void it_is_found_by_all_of_them() => Desktop.Find<ListBoxItem>("neko cat").Must().ReferenceEqual(Desktop.Find<ListBoxItem>("cat"));
   [XF] public void it_is_not_found_by_a_part_of_one() => GetExceptionMessage(() => Desktop.Find<ListBoxItem>("nek")).Must().Be("No ListBoxItem \"nek\" is shown. Other ListBoxItem controls shown: \"inu dog\", \"neko cat\".");
}
