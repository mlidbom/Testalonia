using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Testalonia.DesktopScenarios.AvaloniaBX.ControlsBX;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios in which menus, drop-down lists and tooltips open and close.</summary>
static class PopupScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Choosing from a menu with the keyboard", context =>
      {
         var window = new ContextMenuWindow(context);
         window.Button.Focus();
         context.RunStep("The user right-clicks the button", window.OpenMenu);
         window.RecordMenu();
         context.RunStep("The user presses Down", () => context.User.Press(PhysicalKey.ArrowDown));
         window.RecordMenu();
         context.RunStep("The user presses Enter", () => context.User.Press(PhysicalKey.Enter));
         window.RecordMenu();
      }),
      new("Choosing from a menu with the mouse", context =>
      {
         var window = new ContextMenuWindow(context);
         window.OpenMenu();
         context.User.Wait();
         context.RunStep("The user clicks the second item", () => context.User.Click(window.SecondItem));
         window.RecordMenu();
      }),
      new("Closing a menu with Escape", context =>
      {
         var window = new ContextMenuWindow(context);
         window.Button.Focus();
         window.OpenMenu();
         context.User.Wait();
         context.RunStep("The user presses Escape", () => context.User.Press(PhysicalKey.Escape));
         window.RecordMenu();
      }),
      new("Clicking beside a menu", context =>
      {
         var window = new ContextMenuWindow(context);
         window.OpenMenu();
         context.User.Wait();
         context.RunStep("The user clicks another button of the window", () => context.User.ClickControlPosition(window.OtherButton));
         window.RecordMenu();
      }),
      new("Switching windows while a menu is open", context =>
      {
         var otherWindow = context.ShowWindows("Other")[0];
         var window = new ContextMenuWindow(context);
         window.OpenMenu();
         context.User.Wait();
         context.RunStep("The user switches to Other", () => context.User.SwitchTo(otherWindow));
         window.RecordMenu();
      }),
      new("Clicking a button in another window while a menu is open", context =>
      {
         var button = new Button { Content = "In Other" };
         button.Click += (_, _) => context.Record("The button in Other was clicked");
         var otherWindow = context.CreateWindow("Other", button);
         otherWindow.Position = new PixelPoint(100, 350);
         otherWindow.Show();
         context.User.Wait();
         var window = new ContextMenuWindow(context);
         window.OpenMenu();
         context.User.Wait();
         context.RunStep("The user clicks the button in Other", () => context.User.Click(button));
         window.RecordMenu();
      }),
      new("Opening a window while a menu is open", context =>
      {
         var window = new ContextMenuWindow(context);
         window.OpenMenu();
         context.User.Wait();
         var otherWindow = context.CreateWindow("Other");
         context.RunStep("Other is shown", otherWindow.Show);
         window.RecordMenu();
      }),
      new("Choosing from a combo box", context =>
      {
         var comboBox = new ComboBox { ItemsSource = new[] { "One", "Two", "Three" }, Width = 150 };
         var window = context.ShowWindow(comboBox);
         context.RunStep("The user clicks the combo box", () => context.User.Click(comboBox));
         context.Record(Describe());
         context.RunStep("The user clicks its second item", () => context.User.Click(comboBox.ContainerFromIndex(1)!));
         context.Record(Describe());

         string Describe() => $"the list is {(comboBox.IsDropDownOpen ? "open" : "closed")}, {comboBox.SelectedItem ?? "nothing"} is selected, focused: {window.DescribeFocus()}";
      }),
      new("Typing in a box with suggestions", context =>
      {
         var box = new AutoCompleteBox { ItemsSource = new[] { "apple", "apricot", "banana" }, MinimumPrefixLength = 1, Width = 150 };
         var window = context.ShowWindow(box);
         context.RunStep("The user clicks the box", () => context.User.Click(box));
         context.RunStep("The user types a", () => context.User.Press(PhysicalKey.A));
         context.Record(Describe());
         context.RunStep("The user presses Down", () => context.User.Press(PhysicalKey.ArrowDown));
         context.RunStep("The user presses Enter", () => context.User.Press(PhysicalKey.Enter));
         context.Record(Describe());

         string Describe() => $"the list is {(box.IsDropDownOpen ? "open" : "closed")}, the text is '{box.Text}', focused: {window.DescribeFocus()}";
      }),
      new("Hovering over a button with a tooltip", context =>
      {
         var button = new Button { Content = "With a tooltip" };
         ToolTip.SetTip(button, "The tooltip");
         ToolTip.SetShowDelay(button, 50);
         context.ShowWindow(button);
         context.RunStep("The mouse hovers over the button", () =>
         {
            context.User.MoveMouseTo(button);
            context.User.Wait();
         });
         context.Record($"the tooltip is {(ToolTip.GetIsOpen(button) ? "open" : "closed")}");
         context.RunStep("The user clicks the button", () => context.User.Click(button));
         context.Record($"the tooltip is {(ToolTip.GetIsOpen(button) ? "open" : "closed")}");
      })
   ];
}
