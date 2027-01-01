using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Platform;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Uses a screen that is larger than the default. <see cref="DesktopOptions.ScreenSize"/> applies to an entire application, and here each specification has its own.</summary>
public class When_the_options_specify_the_size_of_the_screen
{
   ///<summary>A class of its own, because <see cref="HeadlessUnitTestSession.StartNew(Type)"/> waits until another thread has called <see cref="BuildAvaloniaApp"/>.</summary>
   static class ApplicationOnLargeScreen
   {
      public static PixelSize ScreenSize { get; } = new(3840, 2160);

      ///<summary>The session finds this method by its name.</summary>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseTestalonia(new DesktopOptions { ScreenSize = ScreenSize });
   }

   static readonly PixelRect EntireScreen = new(ApplicationOnLargeScreen.ScreenSize);
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(ApplicationOnLargeScreen));

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   static Window Show(PixelPoint position = default, Control? content = null)
   {
      var window = new Window { Width = 400, Height = 300, Position = position, Content = content };
      window.Show();
      return window;
   }

   static IWindowFrame Frame(Window window) => IDesktop.Current.GetFrame(window);

   static (PixelPoint Position, Size ClientSize) GetBounds(Window window) => (window.Position, window.ClientSize);

   ///<summary>The part of the screen that <paramref name="topLevel"/> covers.</summary>
   static PixelRect GetScreenBounds(TopLevel topLevel) => new(topLevel.PointToScreen(default), PixelSize.FromSize(topLevel.ClientSize, 1));

   ///<summary>A control that fills its window and has a menu.</summary>
   static Border CreateControlWithMenu(params object[] items) => new() { Background = Avalonia.Media.Brushes.White, ContextFlyout = new MenuFlyout { ItemsSource = items } };

   ///<summary>Stores the screen that the constructor of a window of the application reads.</summary>
   sealed class WindowThatReadsTheScreen : Window
   {
      public Screen ScreenInConstructor { get; }
      public WindowThatReadsTheScreen() => ScreenInConstructor = Screens.All.Single();
   }

   ///<summary>Stores the bounds of the screen that it reads when it is added to a window or popup.</summary>
   sealed class ControlThatReadsTheScreen : Control
   {
      public PixelRect? BoundsWhenAttached { get; private set; }

      protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
      {
         base.OnAttachedToVisualTree(e);
         BoundsWhenAttached = TopLevel.GetTopLevel(this)!.Screens!.All.Single().Bounds;
      }
   }

   [XF] public Task the_constructor_of_each_window_reads_that_size() => RunOnUiThread(() =>
   {
      foreach(var window in new[] { new WindowThatReadsTheScreen(), new WindowThatReadsTheScreen() })
         (window.ScreenInConstructor.Bounds, window.ScreenInConstructor.WorkingArea, window.ScreenInConstructor.IsPrimary).Must().Be((EntireScreen, EntireScreen, true));
   });

   [XF] public Task the_content_of_a_popup_reads_that_size_when_the_popup_opens() => RunOnUiThread(() =>
   {
      var itemContent = new ControlThatReadsTheScreen();
      var control = CreateControlWithMenu(new MenuItem { Header = itemContent });
      Show(content: control);
      IDesktop.Current.Mouse.RightClick(control);
      itemContent.BoundsWhenAttached.Must().Be(EntireScreen);
   });

   [XF] public Task a_maximized_window_fills_the_screen_except_for_its_title_bar() => RunOnUiThread(() =>
   {
      var window = Show();
      Frame(window).ClickMaximizeButton();
      GetBounds(window).Must().Be((new PixelPoint(-8, -8), new Size(3840, 2160 - 23)));
   });

   [XF] public Task a_full_screen_window_fills_the_screen() => RunOnUiThread(() =>
   {
      var window = Show();
      window.WindowState = WindowState.FullScreen;
      IDesktop.Current.WaitUntilIdle();
      GetBounds(window).Must().Be((new PixelPoint(0, 0), new Size(3840, 2160)));
   });

   [XF] public Task a_snapped_window_fills_half_of_the_screen_except_for_its_title_bar() => RunOnUiThread(() =>
   {
      var window = Show();
      Frame(window).SnapToRightHalf();
      GetBounds(window).Must().Be((new PixelPoint(1920 - 8, 0), new Size(1920, 2160 - 31)));
   });

   [XF] public Task a_window_that_opens_in_the_center_of_the_screen_is_there() => RunOnUiThread(() =>
   {
      var window = new Window { Width = 400, Height = 300, WindowStartupLocation = WindowStartupLocation.CenterScreen };
      window.Show();
      window.Position.Must().Be(new PixelPoint((3840 - 400) / 2, (2160 - 300) / 2));
   });

   [XF] public Task a_dialog_beside_the_edge_of_the_screen_stays_on_the_screen() => RunOnUiThread(() =>
   {
      var owner = Show(new PixelPoint(3840 - 400, 2160 - 300));
      var dialog = new Window { Width = 600, Height = 500, WindowStartupLocation = WindowStartupLocation.CenterOwner };
      _ = dialog.ShowDialog(owner);
      dialog.Position.Must().Be(new PixelPoint(3840 - 600, 2160 - 500));
   });

   public class and_a_menu_opens : When_the_options_specify_the_size_of_the_screen
   {
      static PixelRect OpenMenu(PixelPoint windowPosition, Point position)
      {
         var control = CreateControlWithMenu(new MenuItem { Header = "Copy" });
         Show(windowPosition, control);
         IDesktop.Current.Mouse.RightClick(control, position);
         return GetScreenBounds(IDesktop.Current.TopLevels[0]);
      }

      [XF] public Task beyond_the_edge_of_the_default_screen_it_opens_at_the_mouse_pointer() => RunOnUiThread(() =>
         OpenMenu(new PixelPoint(2500, 1500), new Point(100, 100)).TopLeft.Must().Satisfy(it => Math.Abs(it.X - 2600) < 10 && Math.Abs(it.Y - 1600) < 10));

      [XF] public Task in_the_corner_of_the_screen_it_stays_on_the_screen_beside_the_mouse_pointer() => RunOnUiThread(() =>
         OpenMenu(new PixelPoint(3840 - 400, 2160 - 300), new Point(395, 295)).Must().Satisfy(it => EntireScreen.Contains(it) && it is { Right: > 3820, Bottom: > 2140 }));
   }

   [XF] public void a_size_that_is_not_positive_is_refused()
   {
      foreach(var size in new[] { new PixelSize(0, 1080), new PixelSize(1920, 0), new PixelSize(-1920, 1080) })
         Invoking(() => new DesktopOptions { ScreenSize = size }).Must().Throw<ArgumentOutOfRangeException>().Which.ActualValue.Must().Be(size);
   }
}
