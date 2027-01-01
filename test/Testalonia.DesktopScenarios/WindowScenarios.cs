using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios in which windows are opened, closed, hidden, minimized, maximized, snapped, moved and switched between.</summary>
static class WindowScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Opening windows", context =>
      {
         var a = context.CreateWindow("A");
         var b = context.CreateWindow("B");
         var c = context.CreateWindow("C, shown without being activated");
         c.ShowActivated = false;
         context.RunStep("A is shown", a.Show);
         context.RunStep("B is shown", b.Show);
         context.RunStep("C is shown", c.Show);
      }),
      new("Switching between windows", context =>
      {
         var windows = context.ShowWindows("A", "B", "C");
         context.RunStep("The application activates A", windows[0].Activate);
         context.RunStep("The application activates A again", windows[0].Activate);
         context.RunStep("The user switches to B", () => context.User.SwitchTo(windows[1]));
      }),
      new("Closing the active window", context =>
      {
         var windows = context.ShowWindows("A", "B", "C", "D");
         context.User.SwitchTo(windows[1]);
         context.User.Wait();
         context.User.SwitchTo(windows[3]);
         context.RunStep("After switching to B and then to D, the application closes D", windows[3].Close);
         context.RunStep("The user closes the active one", () => context.User.ClickCloseButton(windows.Single(it => it is { IsVisible: true, IsActive: true })));
      }),
      new("Closing a window that isn't active", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The application closes A", windows[0].Close);
      }),
      new("Cancelling the closing", context =>
      {
         var window = context.ShowWindows("A")[0];
         window.Closing += CancelClosing;
         context.RunStep("The user clicks the close button, and the application cancels the closing", () => context.User.ClickCloseButton(window));
         window.Closing -= CancelClosing;
         context.RunStep("The user clicks it again", () => context.User.ClickCloseButton(window));

         static void CancelClosing(object? sender, WindowClosingEventArgs closing) => closing.Cancel = true;
      }),
      new("Closing an owned window", context =>
      {
         var windows = context.ShowWindows("Owner", "Other");
         var ownedWindow = context.CreateWindow("Owned");
         context.RunStep("Owned is shown while Other is active", () => ownedWindow.Show(windows[0]));
         context.RunStep("The application closes Owned", ownedWindow.Close);
      }),
      new("Closing an owned window that isn't active", context =>
      {
         var windows = context.ShowWindows("Owner", "Other");
         var ownedWindow = context.CreateWindow("Owned");
         ownedWindow.Show(windows[0]);
         context.User.Wait();
         context.User.SwitchTo(windows[1]);
         context.User.Wait();
         context.RunStep("The application closes Owned while Other is active", ownedWindow.Close);
      }),
      new("Closing an owner", context =>
      {
         var windows = context.ShowWindows("Other", "Owner");
         var ownedWindow = context.CreateWindow("Owned");
         ownedWindow.Show(windows[1]);
         context.User.Wait();
         context.RunStep("The application closes Owner while Owned is active", windows[1].Close);
      }),
      new("Hiding the active window", context =>
      {
         var windows = context.ShowWindows("A", "B", "C");
         context.RunStep("The application hides C", windows[2].Hide);
         context.RunStep("The application shows C again", windows[2].Show);
      }),
      new("Hiding an owned window", context =>
      {
         var windows = context.ShowWindows("Owner", "Other");
         var ownedWindow = context.CreateWindow("Owned");
         ownedWindow.Show(windows[0]);
         context.User.Wait();
         context.RunStep("The application hides Owned", ownedWindow.Hide);
      }),
      new("Minimizing by the user", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The user minimizes B", () => context.User.ClickMinimizeButton(windows[1]));
         context.RunStep("The user restores B", () => context.User.Restore(windows[1]));
         context.RunStep("The user minimizes B", () => context.User.ClickMinimizeButton(windows[1]));
         context.RunStep("The user minimizes A", () => context.User.ClickMinimizeButton(windows[0]));
      }),
      new("Minimizing by the application", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         context.RunStep("The application activates B", windows[1].Activate);
         context.RunStep("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Minimizing an owner", context =>
      {
         var windows = context.ShowWindows("Other", "Owner");
         var ownedWindow = context.CreateWindow("Owned");
         ownedWindow.Show(windows[1]);
         context.User.Wait();
         context.RunStep("The user minimizes Owner while Owned is active", () => context.User.ClickMinimizeButton(windows[1]));
         context.RunStep("The user restores Owner", () => context.User.Restore(windows[1]));
      }),
      new("Maximizing by the user", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The user maximizes B", () => context.User.ClickMaximizeButton(windows[1]));
         context.RunStep("The user minimizes B", () => context.User.ClickMinimizeButton(windows[1]));
         context.RunStep("The user restores B", () => context.User.Restore(windows[1]));
         context.RunStep("The user restores B again", () => context.User.Restore(windows[1]));
      }),
      new("Maximizing by the application", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The application maximizes A, which isn't active", () => windows[0].WindowState = WindowState.Maximized);
         context.RunStep("The application restores A", () => windows[0].WindowState = WindowState.Normal);
      }),
      new("Restoring by the application what was maximized and then minimized", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.User.ClickMaximizeButton(windows[1]);
         context.User.Wait();
         context.User.ClickMinimizeButton(windows[1]);
         context.User.Wait();
         context.RunStep("The application restores B", () => windows[1].WindowState = WindowState.Normal);
         context.RunStep("The application restores B again", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Hiding a maximized window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user maximizes A", () => context.User.ClickMaximizeButton(window));
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application shows A again", window.Show);
         context.RunStep("The user restores A", () => context.User.Restore(window));
      }),
      new("Maximizing a hidden window that was maximized by the user", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user maximizes A", () => context.User.ClickMaximizeButton(window));
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application maximizes the hidden A", () => window.WindowState = WindowState.Maximized);
         context.RunStep("The application shows A again", window.Show);
         context.RunStep("The user restores A", () => context.User.Restore(window));
      }),
      new("Hiding a window that was maximized by the application", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application maximizes A", () => window.WindowState = WindowState.Maximized);
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application shows A again", window.Show);
         context.RunStep("The user restores A", () => context.User.Restore(window));
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application shows A again", window.Show);
      }),
      new("Hiding a window that was minimized by the application", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         context.RunStep("The application hides B", windows[1].Hide);
         context.RunStep("The application shows B again", windows[1].Show);
      }),
      new("Moving a hidden window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application moves and resizes the hidden A", () => MoveAndResize(window));
         context.RunStep("The application shows A again", window.Show);
      }),
      new("Moving a hidden window that was maximized by the user", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user maximizes A", () => context.User.ClickMaximizeButton(window));
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application moves and resizes the hidden A", () => MoveAndResize(window));
         context.RunStep("The application shows A again", window.Show);
      }),
      new("Moving and maximizing a hidden window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application moves and resizes the hidden A", () => MoveAndResize(window));
         context.RunStep("The application maximizes the hidden A", () => window.WindowState = WindowState.Maximized);
         context.RunStep("The application shows A again", window.Show);
         context.RunStep("The user restores A", () => context.User.Restore(window));
      }),
      new("Hiding a minimized window", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The user minimizes A", () => context.User.ClickMinimizeButton(window));
         context.RunStep("The application hides A", window.Hide);
         context.RunStep("The application shows A again", window.Show);
      }),
      new("Opening a window maximized", context =>
      {
         var window = context.CreateWindow("A");
         window.WindowState = WindowState.Maximized;
         context.RunStep("A is shown", window.Show);
         context.RunStep("The user restores A", () => context.User.Restore(window));
      }),
      new("Full screen", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application makes A fill the screen", () => window.WindowState = WindowState.FullScreen);
         context.RunStep("The application restores A", () => window.WindowState = WindowState.Normal);
      }),
      new("Closing a dialog", context =>
      {
         var windows = context.ShowWindows("Owner", "Other");
         var dialog = context.CreateWindow("Dialog");
         context.RunStep("Dialog is shown for Owner while Other is active", () => _ = dialog.ShowDialog(windows[0]));
         context.RunStep("The application activates Owner, which the dialog blocks", windows[0].Activate);
         context.RunStep("The user switches to Other", () => context.User.SwitchTo(windows[1]));
         context.RunStep("The user switches to Owner, which the dialog blocks", () => context.User.SwitchTo(windows[0]));
         context.RunStep("The application closes Dialog", dialog.Close);
      }),
      new("Clicking a window behind a dialog", context =>
      {
         var button = new Button { Content = "A button" };
         button.Click += (_, _) => context.Record("The button was clicked");
         var owner = context.CreateWindow("Owner", button);
         owner.Show();
         context.User.Wait();
         var dialog = context.CreateWindow("Dialog");
         dialog.Position = new(100, 300);
         context.RunStep("Dialog is shown for Owner", () => _ = dialog.ShowDialog(owner));
         context.RunStep("The user clicks a button in Owner", () => context.User.AttemptImpossibleAction(() => context.User.Click(button)));
         context.RunStep("The user clicks the close button of Owner", () => context.User.AttemptImpossibleAction(() => context.User.ClickCloseButton(owner)));
         context.RunStep("The user closes Dialog", () => context.User.ClickCloseButton(dialog));
         context.RunStep("The user clicks the button in Owner", () => context.User.Click(button));
      }),
      new("Clicking a window that isn't active", context =>
      {
         var button = new Button { Content = "A button" };
         button.AddHandler(InputElement.PointerPressedEvent, (_, _) => context.Record("The button was pressed"), RoutingStrategies.Tunnel);
         button.Click += (_, _) => context.Record("The button was clicked");
         var a = context.CreateWindow("A", new DockPanel { Children = { button }, LastChildFill = false });
         a.Show();
         context.User.Wait();
         var b = context.CreateWindow("B");
         b.Position = new(100, 300);
         context.RunStep("B is shown", b.Show);
         context.RunStep("The user clicks a button in A", () => context.User.Click(button));
      }),
      new("Minimizing a snapped window", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The user snaps B to the right half of the screen", () => context.User.SnapToRightHalf(windows[1]));
         context.RunStep("The user minimizes B", () => context.User.ClickMinimizeButton(windows[1]));
         context.RunStep("The user restores B", () => context.User.Restore(windows[1]));
         context.RunStep("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         context.RunStep("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Maximizing a snapped window", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The user snaps B to the right half of the screen", () => context.User.SnapToRightHalf(windows[1]));
         context.RunStep("The user maximizes B", () => context.User.ClickMaximizeButton(windows[1]));
         context.RunStep("The user restores B", () => context.User.Restore(windows[1]));
         context.RunStep("The application maximizes B", () => windows[1].WindowState = WindowState.Maximized);
         context.RunStep("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Hiding a snapped window", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.RunStep("The user snaps B to the right half of the screen", () => context.User.SnapToRightHalf(windows[1]));
         context.RunStep("The application hides B", windows[1].Hide);
         context.RunStep("The application shows B again", windows[1].Show);
      }),
      new("Snapping a maximized window", context =>
      {
         var windows = context.ShowWindows("A", "B");
         context.User.ClickMaximizeButton(windows[1]);
         context.User.Wait();
         context.RunStep("The user snaps B to the right half of the screen", () => context.User.SnapToRightHalf(windows[1]));
         context.RunStep("The application hides B", windows[1].Hide);
         context.RunStep("The application shows B again", windows[1].Show);
      }),
      new("Showing a window in front of the active one without activating it", context =>
      {
         ShowWindowWithButton(context, "A");
         var b = CreateWindowWithButton(context, "B");
         b.ShowActivated = false;
         context.RunStep("B is shown", b.Show);
         context.RunStep("The user clicks where both are", () => context.User.ClickAt(PositionInAllWindows));
      }),
      new("Showing an owned window in front of its owner without activating it", context =>
      {
         var owner = ShowWindowWithButton(context, "Owner");
         var ownedWindow = CreateWindowWithButton(context, "Owned");
         ownedWindow.ShowActivated = false;
         context.RunStep("Owned is shown", () => ownedWindow.Show(owner));
         context.RunStep("The user clicks where both are", () => context.User.ClickAt(PositionInAllWindows));
      }),
      new("Showing a dialog of a topmost window", context =>
      {
         var owner = ShowWindowWithButton(context, "Owner");
         owner.Topmost = true;
         var dialog = CreateWindowWithButton(context, "Dialog");
         context.RunStep("Dialog is shown", () => _ = dialog.ShowDialog(owner));
         context.RunStep("The user clicks where both are", () => context.User.ClickAt(PositionInAllWindows));
      }),
      new("Switching to an owner", context =>
      {
         var owner = ShowWindowWithButton(context, "Owner");
         var otherWindow = ShowWindowWithButton(context, "Other");
         ShowWindowWithButton(context, "Owned", owner);
         context.User.SwitchTo(otherWindow);
         context.User.Wait();
         context.RunStep("The user switches to Owner", () => context.User.SwitchTo(owner));
         context.RunStep("The user clicks where all three are", () => context.User.ClickAt(PositionInAllWindows));
      }),
      new("Switching to an owned window", context =>
      {
         var owner = ShowWindowWithButton(context, "Owner");
         var otherWindow = ShowWindowWithButton(context, "Other");
         var ownedWindow = ShowWindowWithButton(context, "Owned", owner);
         context.User.SwitchTo(otherWindow);
         context.User.Wait();
         context.RunStep("The user switches to Owned", () => context.User.SwitchTo(ownedWindow));
         context.RunStep("The user clicks where Owner and Other are, and Owned isn't", () => context.User.ClickAt(PositionInFirstTwoWindows));
      }),
      new("Work that is posted while a window changes its state", context =>
      {
         var window = context.ShowWindows("A")[0];
         window.PositionChanged += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() => context.Record($"The posted work finds A {window.WindowState}"));
         context.RunStep("The user maximizes A", () => context.User.ClickMaximizeButton(window));
         context.RunStep("The user minimizes A", () => context.User.ClickMinimizeButton(window));
         context.RunStep("The user restores A", () => context.User.Restore(window));
         context.RunStep("The user restores A again", () => context.User.Restore(window));
         context.RunStep("The application maximizes A", () => window.WindowState = WindowState.Maximized);
         context.RunStep("The application restores A", () => window.WindowState = WindowState.Normal);
      }),
      new("Moving and resizing by the application", context =>
      {
         var window = context.ShowWindows("A")[0];
         context.RunStep("The application moves A", () => window.Position = new(300, 250));
         context.RunStep("The application resizes A", () => (window.Width, window.Height) = (500, 350));
      })
   ];

   ///<summary>A position inside each of the first three windows of a scenario.</summary>
   static readonly PixelPoint PositionInAllWindows = new(300, 245);

   ///<summary>A position inside each of the first two windows of a scenario, and outside the third.</summary>
   static readonly PixelPoint PositionInFirstTwoWindows = new(300, 170);

   static void MoveAndResize(Window window)
   {
      window.Position = new PixelPoint(300, 250);
      (window.Width, window.Height) = (500, 350);
   }

   ///<summary>The button fills the window.</summary>
   static Window CreateWindowWithButton(ScenarioContext context, string name)
   {
      var button = new Button { Content = name, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch };
      button.Click += (_, _) => context.Record($"The button in {name} was clicked");
      return context.CreateWindow(name, button);
   }

   static Window ShowWindowWithButton(ScenarioContext context, string name, Window? owner = null)
   {
      var window = CreateWindowWithButton(context, name);
      if(owner is null) window.Show();
      else window.Show(owner);
      context.User.Wait();
      return window;
   }
}
