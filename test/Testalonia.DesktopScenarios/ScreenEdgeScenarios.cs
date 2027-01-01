using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios with windows that extend beyond the edge of the screen, or that the user attempts to drag beyond it.</summary>
static class ScreenEdgeScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Resizing by the user", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user resizes A", () => context.User.ResizeTo(window, new Size(500, 350)));
         context.RunStep("The user drags the lower right corner of A to the lower right corner of the screen", () => context.User.ResizeTo(window, window.ClientSize + FarBeyondScreen));
      }),
      new("Resizing a window that is partly to the left of the screen", context =>
      {
         var window = Show(context, content: null, _ => new PixelPoint(-300, 100));
         context.RunStep("The user drags the right border of A to the right edge of the screen", () => context.User.ResizeTo(window, window.ClientSize + FarBeyondScreen.WithHeight(0)));
      }),
      new("Resizing a window slightly that is partly above the screen", context =>
      {
         var window = Show(context, content: null, _ => new PixelPoint(100, -150));
         context.RunStep("The user resizes A", () => context.User.ResizeTo(window, new Size(500, 250)));
         context.RunStep("The application moves A above the screen again", () => window.Position = new PixelPoint(100, -150));
         context.RunStep("The user widens A", () => context.User.ResizeTo(window, new Size(600, 250)));
      }),
      new("Resizing a window that is partly above the screen", context =>
      {
         var window = Show(context, content: null, _ => new PixelPoint(100, -150));
         context.RunStep("The user drags the lower border of A to the lower edge of the screen", () => context.User.ResizeTo(window, window.ClientSize + FarBeyondScreen.WithWidth(0)));
      }),
      new("Attempting to resize a maximized window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user maximizes A", () => context.User.ClickMaximizeButton(window));
         context.RunStep("The user attempts to resize A", () => context.User.AttemptImpossibleAction(() => context.User.ResizeTo(window, new Size(500, 350))));
      }),
      new("Attempting to resize a full-screen window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application makes A full screen", () => window.WindowState = WindowState.FullScreen);
         context.RunStep("The user attempts to resize A", () => context.User.AttemptImpossibleAction(() => context.User.ResizeTo(window, new Size(500, 350))));
      }),
      new("Clicking at the edge of the screen", context =>
      {
         var (partlyOutside, outside) = (CreateButton(left: 10, top: 0), CreateButton(left: 150, top: 60));
         partlyOutside.Click += (_, _) => context.Record("the button that is partly outside the screen was clicked");
         outside.Click += (_, _) => context.Record("the button that is outside the screen was clicked");
         ShowAtRightEdge(context, partlyOutside, outside);
         context.RunStep("The user clicks a button that is partly outside the screen", () => context.User.Click(partlyOutside));
         context.RunStep("The user attempts to click a button that is outside the screen", () => context.User.AttemptImpossibleAction(() => context.User.Click(outside)));
      }),
      new("Dragging beyond the edge of the screen", context =>
      {
         var (start, target) = (new Border { Width = 20, Height = 20, Background = Brushes.Gray }, CreateButton(left: 50, top: 0));
         var window = ShowAtRightEdge(context, start, target);
         window.AddHandler(InputElement.PointerReleasedEvent, (_, released) => context.Record($"A received the release {DescribeDistanceToRightEdge(window, released)}"), RoutingStrategies.Tunnel, handledEventsToo: true);
         context.RunStep("The user drags to a button whose center is outside the screen", () => context.User.Drag(start, target));
      })
   ];

   ///<summary>An increase in size by which every window becomes larger than the screen.</summary>
   static readonly Size FarBeyondScreen = new(10000, 10000);

   const int VisibleWidth = 60;

   static Button CreateButton(double left, double top) => new() { Content = "Button", Width = 100, [Canvas.LeftProperty] = left, [Canvas.TopProperty] = top };

   ///<summary>Shows a window of which only the left part, with the width <see cref="VisibleWidth"/>, is on the screen.</summary>
   static Window ShowAtRightEdge(ScenarioContext context, params Control[] controls)
   {
      var canvas = new Canvas { Background = Brushes.White };
      canvas.Children.AddRange(controls);
      return Show(context, canvas, screen => new PixelPoint(screen.Right - VisibleWidth, 100));
   }

   static Window Show(ScenarioContext context, Control? content, Func<PixelRect, PixelPoint> getPosition)
   {
      var window = context.CreateWindow("A", content, getPosition);
      window.Show();
      context.User.Wait();
      return window;
   }

   static string DescribeDistanceToRightEdge(Window window, PointerEventArgs pointer) => $"{window.Screens.Primary!.Bounds.Right - window.PointToScreen(pointer.GetPosition(window)).X} pixels from the right edge of the screen";
}
