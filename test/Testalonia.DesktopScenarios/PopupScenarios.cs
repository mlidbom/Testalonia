using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace Testalonia.DesktopScenarios;

///<summary>What happens as menus, lists and tooltips open over windows, and close.</summary>
public static class PopupScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Choosing from a menu with the keyboard", stage =>
      {
         var (window, button, menu) = ShowWindowWithMenu(stage);
         button.Focus();
         stage.Do("The person right-clicks the button", () => stage.Person.Click(button, MouseButton.Right));
         stage.Record(DescribeMenu(window, menu));
         stage.Do("The person presses Down", () => stage.Person.Press(PhysicalKey.ArrowDown));
         stage.Record(DescribeMenu(window, menu));
         stage.Do("The person presses Enter", () => stage.Person.Press(PhysicalKey.Enter));
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Choosing from a menu with the mouse", stage =>
      {
         var (window, button, menu) = ShowWindowWithMenu(stage);
         stage.Person.Click(button, MouseButton.Right);
         stage.Person.Wait();
         stage.Do("The person clicks the second item", () => stage.Person.Click((MenuItem)menu.Items[1]!));
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Closing a menu with Escape", stage =>
      {
         var (window, button, menu) = ShowWindowWithMenu(stage);
         button.Focus();
         stage.Person.Click(button, MouseButton.Right);
         stage.Person.Wait();
         stage.Do("The person presses Escape", () => stage.Person.Press(PhysicalKey.Escape));
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Clicking beside a menu", stage =>
      {
         var (window, button, menu) = ShowWindowWithMenu(stage);
         stage.Person.Click(button, MouseButton.Right);
         stage.Person.Wait();
         stage.Do("The person clicks another button of the window", () => stage.Person.ClickWhereItIs(((Panel)window.Content!).Children[1]));
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Switching windows while a menu is open", stage =>
      {
         var other = stage.Show("Other")[0];
         var (window, button, menu) = ShowWindowWithMenu(stage);
         stage.Person.Click(button, MouseButton.Right);
         stage.Person.Wait();
         stage.Do("The person switches to Other", () => stage.Person.SwitchTo(other));
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Opening a window while a menu is open", stage =>
      {
         var (window, button, menu) = ShowWindowWithMenu(stage);
         stage.Person.Click(button, MouseButton.Right);
         stage.Person.Wait();
         var other = stage.CreateWindow("Other");
         stage.Do("Other is shown", other.Show);
         stage.Record(DescribeMenu(window, menu));
      }),
      new("Choosing from a combo box", stage =>
      {
         var comboBox = new ComboBox { ItemsSource = new[] { "One", "Two", "Three" }, Width = 150 };
         var window = ShowWindow(stage, comboBox);
         stage.Do("The person clicks the combo box", () => stage.Person.Click(comboBox));
         stage.Record(Describe());
         stage.Do("The person clicks its second item", () => stage.Person.Click(comboBox.ContainerFromIndex(1)!));
         stage.Record(Describe());

         string Describe() => $"the list is {(comboBox.IsDropDownOpen ? "open" : "closed")}, {comboBox.SelectedItem ?? "nothing"} is selected, focused: {DescribeFocus(window)}";
      }),
      new("Typing in a box with suggestions", stage =>
      {
         var box = new AutoCompleteBox { ItemsSource = new[] { "apple", "apricot", "banana" }, MinimumPrefixLength = 1, Width = 150 };
         var window = ShowWindow(stage, box);
         stage.Do("The person clicks the box", () => stage.Person.Click(box));
         stage.Do("The person types a", () => stage.Person.Press(PhysicalKey.A));
         stage.Record(Describe());
         stage.Do("The person presses Down", () => stage.Person.Press(PhysicalKey.ArrowDown));
         stage.Do("The person presses Enter", () => stage.Person.Press(PhysicalKey.Enter));
         stage.Record(Describe());

         string Describe() => $"the list is {(box.IsDropDownOpen ? "open" : "closed")}, the text is '{box.Text}', focused: {DescribeFocus(window)}";
      }),
      new("Resting the mouse on a button with a tooltip", stage =>
      {
         var button = new Button { Content = "With a tooltip" };
         ToolTip.SetTip(button, "The tooltip");
         ToolTip.SetShowDelay(button, 50);
         ShowWindow(stage, button);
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

   static Window ShowWindow(ScenarioStage stage, params Control[] controls)
   {
      var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = 100, Margin = new Thickness(10) };
      panel.Children.AddRange(controls);
      var window = stage.CreateWindow("A", panel);
      window.Show();
      stage.Person.Wait();
      return window;
   }

   static (Window Window, Button Button, MenuFlyout Menu) ShowWindowWithMenu(ScenarioStage stage)
   {
      var menu = new MenuFlyout();
      foreach(var text in new[] { "One", "Two" })
      {
         var item = new MenuItem { Header = text };
         item.Click += (_, _) => stage.Record($"{text} was chosen");
         menu.Items.Add(item);
      }

      menu.Closed += (_, _) => stage.Record("the menu closed");
      var button = new Button { Content = "With a menu", ContextFlyout = menu };
      var otherButton = new Button { Content = "Another" };
      otherButton.Click += (_, _) => stage.Record("Another was clicked");
      return (ShowWindow(stage, button, otherButton), button, menu);
   }

   static string DescribeMenu(Window window, MenuFlyout menu) => $"the menu is {(menu.IsOpen ? "open" : "closed")}, focused: {DescribeFocus(window)}, selected: {menu.Items.OfType<MenuItem>().SingleOrDefault(it => it.IsSelected)?.Header ?? "nothing"}";

   static string DescribeFocus(Window window) => window.FocusManager.GetFocusedElement()?.GetType().Name ?? "nothing";
}
