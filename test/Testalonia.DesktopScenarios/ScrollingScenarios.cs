using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios in which the user scrolls with the mouse wheel.</summary>
static class ScrollingScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Scrolling with the mouse wheel", context =>
      {
         var viewer = CreateScrollViewer();
         RecordScrolling(context, context.ShowWindow(viewer), viewer);
         context.RunStep("The user scrolls down", () => context.User.Scroll(viewer, ScrollDirection.Down));
         context.RunStep("The user scrolls up", () => context.User.Scroll(viewer, ScrollDirection.Up));
         context.RunStep("The user scrolls to the right", () => context.User.Scroll(viewer, ScrollDirection.Right));
         context.RunStep("The user scrolls to the left", () => context.User.Scroll(viewer, ScrollDirection.Left));
         context.RunStep("The user scrolls down with Shift held down", () => context.User.Scroll(viewer, ScrollDirection.Down, KeyModifiers.Shift));
         context.RunStep("The user scrolls up with Shift held down", () => context.User.Scroll(viewer, ScrollDirection.Up, KeyModifiers.Shift));
      }),
      new("Scrolling in a window that isn't active", context =>
      {
         var viewer = CreateScrollViewer();
         RecordScrolling(context, context.ShowWindow(viewer), viewer);
         var otherWindow = context.CreateWindow("Other");
         otherWindow.Position = otherWindow.Position.WithY(400);
         otherWindow.Show();
         context.User.Wait();
         context.RunStep("The user scrolls down in A", () => context.User.Scroll(viewer, ScrollDirection.Down));
         context.RunStep("The user scrolls to the right in A", () => context.User.Scroll(viewer, ScrollDirection.Right));
      })
   ];

   static ScrollViewer CreateScrollViewer() => new() { Width = 200, Height = 100, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, Content = new Border { Width = 2000, Height = 1000 } };

   ///<summary>Records the mouse wheel events that <paramref name="window"/> receives, and the resulting offset of <paramref name="viewer"/>.</summary>
   static void RecordScrolling(ScenarioContext context, Window window, ScrollViewer viewer)
   {
      window.AddHandler(InputElement.PointerWheelChangedEvent, (_, wheel) => context.Record($"{window.Title} received the mouse wheel delta {wheel.Delta}, with {wheel.KeyModifiers}"), RoutingStrategies.Tunnel);
      viewer.ScrollChanged += (_, _) => context.Record($"the offset became {viewer.Offset}");
   }
}
