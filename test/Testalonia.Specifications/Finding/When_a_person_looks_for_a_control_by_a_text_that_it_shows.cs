using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_by_a_text_that_it_shows : FindingSpecification
{
   [XF] public void it_is_found()
   {
      var save = ShowAmongOthers(() => new Button { Content = "Save" });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_by_the_text_without_the_underscore_of_its_access_key()
   {
      var save = ShowAmongOthers(() => new Button { Content = "_Save" });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_when_the_text_is_beside_an_icon_in_it()
   {
      var save = ShowAmongOthers(() => new Button { Content = new StackPanel { Children = { CreateIcon(), new TextBlock { Text = "Save" } } } });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_when_the_text_has_several_formats()
   {
      var text = ShowAmongOthers(() => new TextBlock { Inlines = [new Run("Saved "), new Bold { Inlines = { new Run("now") } }] });
      Desktop.Find<TextBlock>("Saved now").Must().ReferenceEqual(text);
   }

   [XF] public void it_is_found_when_its_type_is_derived_from_the_wanted_one()
   {
      var bold = ShowAmongOthers(() => new ToggleButton { Content = "Bold" });
      Desktop.Find<Button>("Bold").Must().ReferenceEqual(bold);
   }

   [XF] public void it_is_found_when_it_is_disabled()
   {
      var save = ShowAmongOthers(() => new Button { Content = "Save", IsEnabled = false });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
   }

   [XF] public void it_is_found_when_it_is_scrolled_out_of_sight()
   {
      Button? save = null;
      Show("Long", () => new ScrollViewer { Content = save = new Button { Content = "Save", Margin = new Thickness(0, 2000, 0, 0) } });
      Desktop.Find<Button>("Save").Must().ReferenceEqual(save!);
   }

   [XF] public void it_is_found_in_what_the_specification_has_just_changed()
   {
      var window = Show("The document");
      Desktop.Run(() => window.Content = new Button { Content = "Save" });
      Desktop.Find<Button>("Save");
   }

   [XF] public void a_window_is_found_by_its_title()
   {
      var window = Show("The document");
      Desktop.Find<Window>("The document").Must().ReferenceEqual(window);
   }
}
