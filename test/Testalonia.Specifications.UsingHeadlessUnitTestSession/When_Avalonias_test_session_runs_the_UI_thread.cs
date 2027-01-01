using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Uses Testalonia as an fproj does whose specifications run on the UI thread, each in its own application.</summary>
public class When_Avalonias_test_session_runs_the_UI_thread
{
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(When_Avalonias_test_session_runs_the_UI_thread));

   ///<summary>The session finds this method by its name.</summary>
   // ReSharper disable once UnusedMember.Global
   public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseTestalonia();

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   static (Window Window, Button Button) ShowButton()
   {
      var button = new Button { Content = "Save" };
      var window = new Window { Content = button, Width = 200, Height = 100 };
      window.Show();
      return (window, button);
   }

   [XF] public Task the_mouse_clicks() => RunOnUiThread(() =>
   {
      var clicks = 0;
      ShowButton().Button.Click += (_, _) => clicks++;
      IDesktop.Current.Mouse.Click(IDesktop.Current.Windows[0], position: new Point(20, 50));
      clicks.Must().Be(1);
   });

   [XF] public Task one_window_is_active_at_a_time() => RunOnUiThread(() =>
   {
      var first = ShowButton().Window;
      var second = ShowButton().Window;
      IDesktop.Current.WaitUntil(() => second.IsActive, "the second window was active");
      first.IsActive.Must().BeFalse();
   });

   [XF] public Task timers_run_during_a_wait() => RunOnUiThread(() =>
   {
      var hasRun = false;
      DispatcherTimer.RunOnce(() => hasRun = true, TimeSpan.FromMilliseconds(20));
      IDesktop.Current.WaitUntil(() => hasRun, "the timer ran");
   });

   [XF] public Task what_the_application_throws_reaches_the_wait() => RunOnUiThread(() =>
   {
      Dispatcher.UIThread.Post(() => throw new NotSupportedException("from the application"));
      Invoking(() => IDesktop.Current.WaitUntil(() => false, "something that never happens", TimeSpan.FromSeconds(5))).Must().Throw<NotSupportedException>();
   });

   [XF] public async Task each_application_has_a_desktop_of_its_own()
   {
      IDesktop? first = null;
      await RunOnUiThread(() =>
      {
         first = IDesktop.Current;
         ShowButton();
      });
      await RunOnUiThread(() => (IDesktop.Current == first, IDesktop.Current.Windows.Count).Must().Be((false, 0)));
   }

   [XF] public Task the_screen_has_1920_x_1280_pixels_by_default() => RunOnUiThread(() =>
   {
      var screen = ShowButton().Window.Screens.All.Single();
      (screen.Bounds, screen.WorkingArea).Must().Be((new PixelRect(0, 0, 1920, 1280), new PixelRect(0, 0, 1920, 1280)));
   });

   [XF] public Task there_are_no_screenshots_without_a_rendering_subsystem() => RunOnUiThread(() =>
   {
      var window = ShowButton().Window;
      Invoking(() => IDesktop.Current.CaptureScreenshot(window)).Must().Throw<InvalidOperationException>().Which.Message.Must().Contain("UseSkia");
   });

   [XF] public Task a_call_from_another_thread_throws_and_tells_what_to_do() => RunOnUiThread(() =>
   {
      var desktop = IDesktop.Current;
      var otherThread = new Thread(() => Invoking(() => desktop.Windows).Must().Throw<InvalidOperationException>().Which.Message.Must().Contain("IDesktop.Start"));
      otherThread.Start();
      otherThread.Join();
   });
}
