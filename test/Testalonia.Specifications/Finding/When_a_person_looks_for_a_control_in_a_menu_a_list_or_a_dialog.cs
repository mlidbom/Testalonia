using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_in_a_menu_a_list_or_a_dialog : FindingSpecification
{
   [XF] public void it_is_found_in_an_open_menu()
   {
      var copy = Read(() => new MenuItem { Header = "_Copy", InputGesture = new KeyGesture(Key.C, KeyModifiers.Control) });
      Mouse.RightClick(ShowAmongOthers(() => new Button { Content = "Save", ContextFlyout = new MenuFlyout { Items = { copy } } }));
      Desktop.Find<MenuItem>("Copy").Must().ReferenceEqual(copy);
   }

   [XF] public void it_is_found_in_an_open_list()
   {
      var comboBox = ShowAmongOthers(() => new ComboBox { Items = { "One", "Two" } });
      Mouse.Click(comboBox);
      Mouse.Click(Desktop.Find<ComboBoxItem>("Two"));
      Read(() => comboBox.SelectedItem).Must().Be("Two");
   }

   [XF] public void it_is_found_in_a_dialog()
   {
      var owner = Show("The document");
      var yes = Read(() => new Button { Content = "Yes" });
      Desktop.Run(() => { _ = new Window { Title = "Discard changes?", Content = yes }.ShowDialog(owner); });
      Desktop.Find<Button>("Yes").Must().ReferenceEqual(yes);
   }
}
