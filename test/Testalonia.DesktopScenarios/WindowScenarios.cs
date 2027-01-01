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
      new("Opening windows", stage =>
      {
         var a = stage.CreateWindow("A");
         var b = stage.CreateWindow("B");
         var c = stage.CreateWindow("C, shown without being activated");
         c.ShowActivated = false;
         stage.Do("A is shown", a.Show);
         stage.Do("B is shown", b.Show);
         stage.Do("C is shown", c.Show);
      }),
      new("Switching between windows", stage =>
      {
         var windows = stage.Show("A", "B", "C");
         stage.Do("The application activates A", windows[0].Activate);
         stage.Do("The application activates A again", windows[0].Activate);
         stage.Do("The person switches to B", () => stage.Person.SwitchTo(windows[1]));
      }),
      new("Closing the active window", stage =>
      {
         var windows = stage.Show("A", "B", "C", "D");
         stage.Person.SwitchTo(windows[1]);
         stage.Person.Wait();
         stage.Person.SwitchTo(windows[3]);
         stage.Do("After switching to B and then to D, the application closes D", windows[3].Close);
         stage.Do("The person closes the active one", () => stage.Person.ClickCloseButton(windows.Single(it => it is { IsVisible: true, IsActive: true })));
      }),
      new("Closing a window that isn't active", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The application closes A", windows[0].Close);
      }),
      new("Refusing to close", stage =>
      {
         var window = stage.Show("A")[0];
         window.Closing += Refuse;
         stage.Do("The person clicks the close button, and the application refuses", () => stage.Person.ClickCloseButton(window));
         window.Closing -= Refuse;
         stage.Do("The person clicks it again", () => stage.Person.ClickCloseButton(window));

         static void Refuse(object? sender, WindowClosingEventArgs closing) => closing.Cancel = true;
      }),
      new("Closing an owned window", stage =>
      {
         var windows = stage.Show("Owner", "Other");
         var owned = stage.CreateWindow("Owned");
         stage.Do("Owned is shown while Other is active", () => owned.Show(windows[0]));
         stage.Do("The application closes Owned", owned.Close);
      }),
      new("Closing an owned window that isn't active", stage =>
      {
         var windows = stage.Show("Owner", "Other");
         var owned = stage.CreateWindow("Owned");
         owned.Show(windows[0]);
         stage.Person.Wait();
         stage.Person.SwitchTo(windows[1]);
         stage.Person.Wait();
         stage.Do("The application closes Owned while Other is active", owned.Close);
      }),
      new("Closing an owner", stage =>
      {
         var windows = stage.Show("Other", "Owner");
         var owned = stage.CreateWindow("Owned");
         owned.Show(windows[1]);
         stage.Person.Wait();
         stage.Do("The application closes Owner while Owned is active", windows[1].Close);
      }),
      new("Hiding the active window", stage =>
      {
         var windows = stage.Show("A", "B", "C");
         stage.Do("The application hides C", windows[2].Hide);
         stage.Do("The application shows C again", windows[2].Show);
      }),
      new("Hiding an owned window", stage =>
      {
         var windows = stage.Show("Owner", "Other");
         var owned = stage.CreateWindow("Owned");
         owned.Show(windows[0]);
         stage.Person.Wait();
         stage.Do("The application hides Owned", owned.Hide);
      }),
      new("Minimizing by the person", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The person minimizes B", () => stage.Person.ClickMinimizeButton(windows[1]));
         stage.Do("The person restores B", () => stage.Person.Restore(windows[1]));
         stage.Do("The person minimizes B", () => stage.Person.ClickMinimizeButton(windows[1]));
         stage.Do("The person minimizes A", () => stage.Person.ClickMinimizeButton(windows[0]));
      }),
      new("Minimizing by the application", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         stage.Do("The application activates B", windows[1].Activate);
         stage.Do("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Minimizing an owner", stage =>
      {
         var windows = stage.Show("Other", "Owner");
         var owned = stage.CreateWindow("Owned");
         owned.Show(windows[1]);
         stage.Person.Wait();
         stage.Do("The person minimizes Owner while Owned is active", () => stage.Person.ClickMinimizeButton(windows[1]));
         stage.Do("The person restores Owner", () => stage.Person.Restore(windows[1]));
      }),
      new("Maximizing by the person", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The person maximizes B", () => stage.Person.ClickMaximizeButton(windows[1]));
         stage.Do("The person minimizes B", () => stage.Person.ClickMinimizeButton(windows[1]));
         stage.Do("The person restores B", () => stage.Person.Restore(windows[1]));
         stage.Do("The person restores B again", () => stage.Person.Restore(windows[1]));
      }),
      new("Maximizing by the application", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The application maximizes A, which isn't active", () => windows[0].WindowState = WindowState.Maximized);
         stage.Do("The application restores A", () => windows[0].WindowState = WindowState.Normal);
      }),
      new("Restoring by the application what was maximized and then minimized", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Person.ClickMaximizeButton(windows[1]);
         stage.Person.Wait();
         stage.Person.ClickMinimizeButton(windows[1]);
         stage.Person.Wait();
         stage.Do("The application restores B", () => windows[1].WindowState = WindowState.Normal);
         stage.Do("The application restores B again", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Hiding a maximized window", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The person maximizes A", () => stage.Person.ClickMaximizeButton(window));
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application shows A again", window.Show);
         stage.Do("The person restores A", () => stage.Person.Restore(window));
      }),
      new("Maximizing a hidden window that was maximized by the person", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The person maximizes A", () => stage.Person.ClickMaximizeButton(window));
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application maximizes the hidden A", () => window.WindowState = WindowState.Maximized);
         stage.Do("The application shows A again", window.Show);
         stage.Do("The person restores A", () => stage.Person.Restore(window));
      }),
      new("Hiding a window that was maximized by the application", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The application maximizes A", () => window.WindowState = WindowState.Maximized);
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application shows A again", window.Show);
         stage.Do("The person restores A", () => stage.Person.Restore(window));
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application shows A again", window.Show);
      }),
      new("Hiding a window that was minimized by the application", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         stage.Do("The application hides B", windows[1].Hide);
         stage.Do("The application shows B again", windows[1].Show);
      }),
      new("Moving a hidden window", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application moves and resizes the hidden A", () => MoveAndResize(window));
         stage.Do("The application shows A again", window.Show);
      }),
      new("Moving a hidden window that was maximized by the person", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The person maximizes A", () => stage.Person.ClickMaximizeButton(window));
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application moves and resizes the hidden A", () => MoveAndResize(window));
         stage.Do("The application shows A again", window.Show);
      }),
      new("Moving and maximizing a hidden window", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application moves and resizes the hidden A", () => MoveAndResize(window));
         stage.Do("The application maximizes the hidden A", () => window.WindowState = WindowState.Maximized);
         stage.Do("The application shows A again", window.Show);
         stage.Do("The person restores A", () => stage.Person.Restore(window));
      }),
      new("Hiding a minimized window", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The person minimizes A", () => stage.Person.ClickMinimizeButton(window));
         stage.Do("The application hides A", window.Hide);
         stage.Do("The application shows A again", window.Show);
      }),
      new("Opening a window maximized", stage =>
      {
         var window = stage.CreateWindow("A");
         window.WindowState = WindowState.Maximized;
         stage.Do("A is shown", window.Show);
         stage.Do("The person restores A", () => stage.Person.Restore(window));
      }),
      new("Full screen", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The application makes A fill the screen", () => window.WindowState = WindowState.FullScreen);
         stage.Do("The application restores A", () => window.WindowState = WindowState.Normal);
      }),
      new("Closing a dialog", stage =>
      {
         var windows = stage.Show("Owner", "Other");
         var dialog = stage.CreateWindow("Dialog");
         stage.Do("Dialog is shown for Owner while Other is active", () => _ = dialog.ShowDialog(windows[0]));
         stage.Do("The application activates Owner, which the dialog blocks", windows[0].Activate);
         stage.Do("The person switches to Other", () => stage.Person.SwitchTo(windows[1]));
         stage.Do("The person switches to Owner, which the dialog blocks", () => stage.Person.SwitchTo(windows[0]));
         stage.Do("The application closes Dialog", dialog.Close);
      }),
      new("Clicking a window behind a dialog", stage =>
      {
         var button = new Button { Content = "A button" };
         button.Click += (_, _) => stage.Record("The button was clicked");
         var owner = stage.CreateWindow("Owner", button);
         owner.Show();
         stage.Person.Wait();
         var dialog = stage.CreateWindow("Dialog");
         dialog.Position = new(100, 300);
         stage.Do("Dialog is shown for Owner", () => _ = dialog.ShowDialog(owner));
         stage.Do("The person clicks a button in Owner", () => stage.Person.TryTo(() => stage.Person.Click(button)));
         stage.Do("The person clicks the close button of Owner", () => stage.Person.TryTo(() => stage.Person.ClickCloseButton(owner)));
         stage.Do("The person closes Dialog", () => stage.Person.ClickCloseButton(dialog));
         stage.Do("The person clicks the button in Owner", () => stage.Person.Click(button));
      }),
      new("Clicking a window that isn't active", stage =>
      {
         var button = new Button { Content = "A button" };
         button.AddHandler(InputElement.PointerPressedEvent, (_, _) => stage.Record("The button was pressed"), RoutingStrategies.Tunnel);
         button.Click += (_, _) => stage.Record("The button was clicked");
         var a = stage.CreateWindow("A", new DockPanel { Children = { button }, LastChildFill = false });
         a.Show();
         stage.Person.Wait();
         var b = stage.CreateWindow("B");
         b.Position = new(100, 300);
         stage.Do("B is shown", b.Show);
         stage.Do("The person clicks a button in A", () => stage.Person.Click(button));
      }),
      new("Minimizing a snapped window", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The person snaps B to the right half of the screen", () => stage.Person.SnapToRightHalf(windows[1]));
         stage.Do("The person minimizes B", () => stage.Person.ClickMinimizeButton(windows[1]));
         stage.Do("The person restores B", () => stage.Person.Restore(windows[1]));
         stage.Do("The application minimizes B", () => windows[1].WindowState = WindowState.Minimized);
         stage.Do("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Maximizing a snapped window", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The person snaps B to the right half of the screen", () => stage.Person.SnapToRightHalf(windows[1]));
         stage.Do("The person maximizes B", () => stage.Person.ClickMaximizeButton(windows[1]));
         stage.Do("The person restores B", () => stage.Person.Restore(windows[1]));
         stage.Do("The application maximizes B", () => windows[1].WindowState = WindowState.Maximized);
         stage.Do("The application restores B", () => windows[1].WindowState = WindowState.Normal);
      }),
      new("Hiding a snapped window", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Do("The person snaps B to the right half of the screen", () => stage.Person.SnapToRightHalf(windows[1]));
         stage.Do("The application hides B", windows[1].Hide);
         stage.Do("The application shows B again", windows[1].Show);
      }),
      new("Snapping a maximized window", stage =>
      {
         var windows = stage.Show("A", "B");
         stage.Person.ClickMaximizeButton(windows[1]);
         stage.Person.Wait();
         stage.Do("The person snaps B to the right half of the screen", () => stage.Person.SnapToRightHalf(windows[1]));
         stage.Do("The application hides B", windows[1].Hide);
         stage.Do("The application shows B again", windows[1].Show);
      }),
      new("Showing a window in front of the active one without activating it", stage =>
      {
         ShowWindowWithButton(stage, "A");
         var b = CreateWindowWithButton(stage, "B");
         b.ShowActivated = false;
         stage.Do("B is shown", b.Show);
         stage.Do("The person clicks where both are", () => stage.Person.ClickAt(InAllWindows));
      }),
      new("Showing an owned window in front of its owner without activating it", stage =>
      {
         var owner = ShowWindowWithButton(stage, "Owner");
         var owned = CreateWindowWithButton(stage, "Owned");
         owned.ShowActivated = false;
         stage.Do("Owned is shown", () => owned.Show(owner));
         stage.Do("The person clicks where both are", () => stage.Person.ClickAt(InAllWindows));
      }),
      new("Showing a dialog of a topmost window", stage =>
      {
         var owner = ShowWindowWithButton(stage, "Owner");
         owner.Topmost = true;
         var dialog = CreateWindowWithButton(stage, "Dialog");
         stage.Do("Dialog is shown", () => _ = dialog.ShowDialog(owner));
         stage.Do("The person clicks where both are", () => stage.Person.ClickAt(InAllWindows));
      }),
      new("Switching to an owner", stage =>
      {
         var owner = ShowWindowWithButton(stage, "Owner");
         var other = ShowWindowWithButton(stage, "Other");
         ShowWindowWithButton(stage, "Owned", owner);
         stage.Person.SwitchTo(other);
         stage.Person.Wait();
         stage.Do("The person switches to Owner", () => stage.Person.SwitchTo(owner));
         stage.Do("The person clicks where all three are", () => stage.Person.ClickAt(InAllWindows));
      }),
      new("Switching to an owned window", stage =>
      {
         var owner = ShowWindowWithButton(stage, "Owner");
         var other = ShowWindowWithButton(stage, "Other");
         var owned = ShowWindowWithButton(stage, "Owned", owner);
         stage.Person.SwitchTo(other);
         stage.Person.Wait();
         stage.Do("The person switches to Owned", () => stage.Person.SwitchTo(owned));
         stage.Do("The person clicks where Owner and Other are, and Owned isn't", () => stage.Person.ClickAt(InFirstTwoWindows));
      }),
      new("Work that is posted while a window changes its state", stage =>
      {
         var window = stage.Show("A")[0];
         window.PositionChanged += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() => stage.Record($"The posted work finds A {window.WindowState}"));
         stage.Do("The person maximizes A", () => stage.Person.ClickMaximizeButton(window));
         stage.Do("The person minimizes A", () => stage.Person.ClickMinimizeButton(window));
         stage.Do("The person restores A", () => stage.Person.Restore(window));
         stage.Do("The person restores A again", () => stage.Person.Restore(window));
         stage.Do("The application maximizes A", () => window.WindowState = WindowState.Maximized);
         stage.Do("The application restores A", () => window.WindowState = WindowState.Normal);
      }),
      new("Moving and resizing by the application", stage =>
      {
         var window = stage.Show("A")[0];
         stage.Do("The application moves A", () => window.Position = new(300, 250));
         stage.Do("The application resizes A", () => (window.Width, window.Height) = (500, 350));
      })
   ];

   ///<summary>A position inside each of the first three windows of a scenario.</summary>
   static readonly PixelPoint InAllWindows = new(300, 245);

   ///<summary>A position inside each of the first two windows of a scenario, and outside the third.</summary>
   static readonly PixelPoint InFirstTwoWindows = new(300, 170);

   static void MoveAndResize(Window window)
   {
      window.Position = new PixelPoint(300, 250);
      (window.Width, window.Height) = (500, 350);
   }

   ///<summary>The button fills the window.</summary>
   static Window CreateWindowWithButton(ScenarioStage stage, string name)
   {
      var button = new Button { Content = name, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch };
      button.Click += (_, _) => stage.Record($"The button in {name} was clicked");
      return stage.CreateWindow(name, button);
   }

   static Window ShowWindowWithButton(ScenarioStage stage, string name, Window? owner = null)
   {
      var window = CreateWindowWithButton(stage, name);
      if(owner is null) window.Show();
      else window.Show(owner);
      stage.Person.Wait();
      return window;
   }
}
