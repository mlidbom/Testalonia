using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios with clicks while keys such as Ctrl are held down.</summary>
static class HeldKeyScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Clicking with Ctrl and Shift held down", context =>
      {
         var button = new Button { Content = "In A" };
         RecordInput(context, context.ShowWindow(button));
         context.RunStep("The user clicks the button with Ctrl held down", () => context.User.Click(button, modifiers: KeyModifiers.Control));
         context.RunStep("The user clicks the button with Ctrl and Shift held down", () => context.User.Click(button, modifiers: KeyModifiers.Control | KeyModifiers.Shift));
      }),
      new("Clicking a button in another window with Ctrl held down", context =>
      {
         var button = new Button { Content = "In A" };
         RecordInput(context, context.ShowWindow(button));
         var otherWindow = context.CreateWindow("Other");
         RecordInput(context, otherWindow);
         otherWindow.Position = otherWindow.Position.WithY(400);
         otherWindow.Show();
         context.User.Wait();
         context.RunStep("The user clicks the button in A with Ctrl held down", () => context.User.Click(button, modifiers: KeyModifiers.Control));
      }),
      new("Selecting in a list with Ctrl and Shift held down", context =>
      {
         var list = new ListBox { SelectionMode = SelectionMode.Multiple, ItemsSource = new[] { "One", "Two", "Three", "Four" }, Width = 150 };
         context.ShowWindow(list);
         context.RunStep("The user clicks One", () => ClickItem(0));
         RecordSelection();
         context.RunStep("The user clicks Three with Ctrl held down", () => ClickItem(2, KeyModifiers.Control));
         RecordSelection();
         context.RunStep("The user clicks Four with Shift held down", () => ClickItem(3, KeyModifiers.Shift));
         RecordSelection();
         context.RunStep("The user clicks Two", () => ClickItem(1));
         RecordSelection();

         void ClickItem(int index, KeyModifiers modifiers = KeyModifiers.None) => context.User.Click(list.ContainerFromIndex(index)!, modifiers: modifiers);
         void RecordSelection() => context.Record($"selected: {string.Join(", ", list.Selection.SelectedItems.OfType<string>())}");
      })
   ];

   ///<summary>Records the key and mouse button events that <paramref name="window"/> receives, with their modifiers.</summary>
   static void RecordInput(ScenarioContext context, Window window)
   {
      window.AddHandler(InputElement.KeyDownEvent, (_, key) => context.Record($"{window.Title} received KeyDown {key.Key}, with {key.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.KeyUpEvent, (_, key) => context.Record($"{window.Title} received KeyUp {key.Key}, with {key.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerPressedEvent, (_, pressed) => context.Record($"{window.Title} received {pressed.Properties.PointerUpdateKind}, with {pressed.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerReleasedEvent, (_, released) => context.Record($"{window.Title} received {released.Properties.PointerUpdateKind}, with {released.KeyModifiers}"), RoutingStrategies.Tunnel);
   }
}
