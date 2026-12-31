using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Testalonia.DesktopScenarios;

///<summary>What happens as a person clicks while keys such as Ctrl are held down.</summary>
static class HeldKeyScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Clicking with Ctrl and Shift held down", stage =>
      {
         var button = new Button { Content = "In A" };
         RecordInput(stage, stage.ShowWindowWith(button));
         stage.Do("The person clicks the button with Ctrl held down", () => stage.Person.Click(button, modifiers: KeyModifiers.Control));
         stage.Do("The person clicks the button with Ctrl and Shift held down", () => stage.Person.Click(button, modifiers: KeyModifiers.Control | KeyModifiers.Shift));
      }),
      new("Clicking a button in another window with Ctrl held down", stage =>
      {
         var button = new Button { Content = "In A" };
         RecordInput(stage, stage.ShowWindowWith(button));
         var other = stage.CreateWindow("Other");
         RecordInput(stage, other);
         other.Position = other.Position.WithY(400);
         other.Show();
         stage.Person.Wait();
         stage.Do("The person clicks the button in A with Ctrl held down", () => stage.Person.Click(button, modifiers: KeyModifiers.Control));
      }),
      new("Selecting in a list with Ctrl and Shift held down", stage =>
      {
         var list = new ListBox { SelectionMode = SelectionMode.Multiple, ItemsSource = new[] { "One", "Two", "Three", "Four" }, Width = 150 };
         stage.ShowWindowWith(list);
         stage.Do("The person clicks One", () => ClickItem(0));
         RecordSelection();
         stage.Do("The person clicks Three with Ctrl held down", () => ClickItem(2, KeyModifiers.Control));
         RecordSelection();
         stage.Do("The person clicks Four with Shift held down", () => ClickItem(3, KeyModifiers.Shift));
         RecordSelection();
         stage.Do("The person clicks Two", () => ClickItem(1));
         RecordSelection();

         void ClickItem(int index, KeyModifiers modifiers = KeyModifiers.None) => stage.Person.Click(list.ContainerFromIndex(index)!, modifiers: modifiers);
         void RecordSelection() => stage.Record($"selected: {string.Join(", ", list.Selection.SelectedItems.OfType<string>())}");
      })
   ];

   ///<summary>Records which keys and buttons <paramref name="window"/> is told of, and which keys are held down then.</summary>
   static void RecordInput(ScenarioStage stage, Window window)
   {
      window.AddHandler(InputElement.KeyDownEvent, (_, key) => stage.Record($"{window.Title} is told that {key.Key} is pressed, with {key.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.KeyUpEvent, (_, key) => stage.Record($"{window.Title} is told that {key.Key} is released, with {key.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerPressedEvent, (_, pressed) => stage.Record($"{window.Title} is told of {pressed.Properties.PointerUpdateKind}, with {pressed.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerReleasedEvent, (_, released) => stage.Record($"{window.Title} is told of {released.Properties.PointerUpdateKind}, with {released.KeyModifiers}"), RoutingStrategies.Tunnel);
   }
}
