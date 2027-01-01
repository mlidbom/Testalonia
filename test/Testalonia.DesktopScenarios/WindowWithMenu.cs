using Avalonia.Controls;
using Avalonia.Input;
using Testalonia.DesktopScenarios.AvaloniaBX.ControlsBX;

namespace Testalonia.DesktopScenarios;

///<summary>A window with a button that has a context menu, and another button below it. Records which menu items are chosen, and clicks on the other button.</summary>
sealed class WindowWithMenu
{
   readonly ScenarioStage _stage;
   readonly MenuFlyout _menu = new();
   readonly Window _window;

   public WindowWithMenu(ScenarioStage stage)
   {
      _stage = stage;
      _menu.Items.Add(CreateItem("One"));
      _menu.Items.Add(CreateItem("Two"));
      _menu.Closed += (_, _) => stage.Record("the menu closed");
      Button = new Button { Content = "With a menu", ContextFlyout = _menu };
      OtherButton = new Button { Content = "Another" };
      OtherButton.Click += (_, _) => stage.Record("Another was clicked");
      _window = stage.ShowWindowWith(Button, OtherButton);
   }

   public Button Button { get; }

   public Button OtherButton { get; }

   public MenuItem SecondItem => (MenuItem)_menu.Items[1]!;

   public void OpenMenu() => _stage.Person.Click(Button, MouseButton.Right);

   ///<summary>Records whether the menu is open, the focused control, and the selected menu item.</summary>
   public void RecordMenu() =>
      _stage.Record($"the menu is {(_menu.IsOpen ? "open" : "closed")}, focused: {_window.DescribeFocus()}, selected: {_menu.Items.OfType<MenuItem>().SingleOrDefault(it => it.IsSelected)?.Header ?? "nothing"}");

   MenuItem CreateItem(string text)
   {
      var item = new MenuItem { Header = text };
      item.Click += (_, _) => _stage.Record($"{text} was chosen");
      return item;
   }
}
