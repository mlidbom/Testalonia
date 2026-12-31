using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia.DesktopScenarios.AvaloniaBX.ControlsBX;

namespace Testalonia.DesktopScenarios;

///<summary>What happens as menus, lists and tooltips open over windows, and close.</summary>
public static class PopupScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Choosing from a menu with the keyboard", stage =>
      {
         var window = new WindowWithMenu(stage);
         window.Button.Focus();
         stage.Do("The person right-clicks the button", window.OpenMenu);
         window.RecordMenu();
         stage.Do("The person presses Down", () => stage.Person.Press(PhysicalKey.ArrowDown));
         window.RecordMenu();
         stage.Do("The person presses Enter", () => stage.Person.Press(PhysicalKey.Enter));
         window.RecordMenu();
      }),
      new("Choosing from a menu with the mouse", stage =>
      {
         var window = new WindowWithMenu(stage);
         window.OpenMenu();
         stage.Person.Wait();
         stage.Do("The person clicks the second item", () => stage.Person.Click(window.SecondItem));
         window.RecordMenu();
      }),
      new("Closing a menu with Escape", stage =>
      {
         var window = new WindowWithMenu(stage);
         window.Button.Focus();
         window.OpenMenu();
         stage.Person.Wait();
         stage.Do("The person presses Escape", () => stage.Person.Press(PhysicalKey.Escape));
         window.RecordMenu();
      }),
      new("Clicking beside a menu", stage =>
      {
         var window = new WindowWithMenu(stage);
         window.OpenMenu();
         stage.Person.Wait();
         stage.Do("The person clicks another button of the window", () => stage.Person.ClickWhereItIs(window.OtherButton));
         window.RecordMenu();
      }),
      new("Switching windows while a menu is open", stage =>
      {
         var other = stage.Show("Other")[0];
         var window = new WindowWithMenu(stage);
         window.OpenMenu();
         stage.Person.Wait();
         stage.Do("The person switches to Other", () => stage.Person.SwitchTo(other));
         window.RecordMenu();
      }),
      new("Clicking a button in another window while a menu is open", stage =>
      {
         var button = new Button { Content = "In Other" };
         button.Click += (_, _) => stage.Record("The button in Other was clicked");
         var other = stage.CreateWindow("Other", button);
         other.Position = new PixelPoint(100, 350);
         other.Show();
         stage.Person.Wait();
         var window = new WindowWithMenu(stage);
         window.OpenMenu();
         stage.Person.Wait();
         stage.Do("The person clicks the button in Other", () => stage.Person.Click(button));
         window.RecordMenu();
      }),
      new("Opening a window while a menu is open", stage =>
      {
         var window = new WindowWithMenu(stage);
         window.OpenMenu();
         stage.Person.Wait();
         var other = stage.CreateWindow("Other");
         stage.Do("Other is shown", other.Show);
         window.RecordMenu();
      }),
      new("Choosing from a combo box", stage =>
      {
         var comboBox = new ComboBox { ItemsSource = new[] { "One", "Two", "Three" }, Width = 150 };
         var window = stage.ShowWindowWith(comboBox);
         stage.Do("The person clicks the combo box", () => stage.Person.Click(comboBox));
         stage.Record(Describe());
         stage.Do("The person clicks its second item", () => stage.Person.Click(comboBox.ContainerFromIndex(1)!));
         stage.Record(Describe());

         string Describe() => $"the list is {(comboBox.IsDropDownOpen ? "open" : "closed")}, {comboBox.SelectedItem ?? "nothing"} is selected, focused: {window.DescribeFocus()}";
      }),
      new("Typing in a box with suggestions", stage =>
      {
         var box = new AutoCompleteBox { ItemsSource = new[] { "apple", "apricot", "banana" }, MinimumPrefixLength = 1, Width = 150 };
         var window = stage.ShowWindowWith(box);
         stage.Do("The person clicks the box", () => stage.Person.Click(box));
         stage.Do("The person types a", () => stage.Person.Press(PhysicalKey.A));
         stage.Record(Describe());
         stage.Do("The person presses Down", () => stage.Person.Press(PhysicalKey.ArrowDown));
         stage.Do("The person presses Enter", () => stage.Person.Press(PhysicalKey.Enter));
         stage.Record(Describe());

         string Describe() => $"the list is {(box.IsDropDownOpen ? "open" : "closed")}, the text is '{box.Text}', focused: {window.DescribeFocus()}";
      }),
      new("Resting the mouse on a button with a tooltip", stage =>
      {
         var button = new Button { Content = "With a tooltip" };
         ToolTip.SetTip(button, "The tooltip");
         ToolTip.SetShowDelay(button, 50);
         stage.ShowWindowWith(button);
         stage.Do("The mouse rests on the button", () =>
         {
            stage.Person.MoveMouseTo(button);
            stage.Person.Wait();
         });
         stage.Record($"the tooltip is {(ToolTip.GetIsOpen(button) ? "open" : "closed")}");
         stage.Do("The person clicks the button", () => stage.Person.Click(button));
         stage.Record($"the tooltip is {(ToolTip.GetIsOpen(button) ? "open" : "closed")}");
      })
   ];
}
