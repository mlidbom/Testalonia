using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Uses an application with a rendering subsystem, and reads the images of its windows through Avalonia.Headless instead of <see cref="IDesktop"/>.</summary>
public class When_a_specification_reads_frames_through_Avalonia
{
   ///<summary>A class of its own, because <see cref="HeadlessUnitTestSession.StartNew(Type)"/> waits until another thread has called <see cref="BuildAvaloniaApp"/>.</summary>
   static class ApplicationWithRenderingSubsystem
   {
      ///<summary>The session finds this method by its name.</summary>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia();
   }

   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(ApplicationWithRenderingSubsystem));

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   ///<summary>Shows a window that is red, and becomes blue when the user clicks it.</summary>
   static (Window Window, DrawingCounter Content) ShowWindow()
   {
      var content = new DrawingCounter { Color = Colors.Red };
      content.PointerPressed += (_, _) => content.Color = Colors.Blue;
      var window = new Window { Content = content, Width = 200, Height = 100 };
      window.Show();
      return (window, content);
   }

   ///<summary>The color of the upper left pixel of <paramref name="frame"/>, which is disposed. The frames of Avalonia's headless platform have the format RGBA.</summary>
   static Color ReadColorAndDispose(WriteableBitmap? frame)
   {
      using(frame)
      {
         using var pixels = frame!.Lock();
         var rgba = new byte[4];
         Marshal.Copy(pixels.Address, rgba, 0, rgba.Length);
         return Color.FromArgb(rgba[3], rgba[0], rgba[1], rgba[2]);
      }
   }

   [XF] public Task a_captured_frame_shows_what_the_user_and_the_specification_have_changed() => RunOnUiThread(() =>
   {
      var (window, content) = ShowWindow();
      ReadColorAndDispose(window.CaptureRenderedFrame()).Must().Be(Colors.Red);
      IDesktop.Current.Mouse.Click(content);
      ReadColorAndDispose(window.CaptureRenderedFrame()).Must().Be(Colors.Blue);
      content.Color = Colors.Yellow;
      ReadColorAndDispose(window.CaptureRenderedFrame()).Must().Be(Colors.Yellow);
   });

   [XF] public Task the_last_frame_shows_the_change_after_the_specification_has_run_a_frame() => RunOnUiThread(() =>
   {
      var (window, content) = ShowWindow();
      IDesktop.Current.Mouse.Click(content);
      AvaloniaHeadlessPlatform.ForceRenderTimerTick();
      ReadColorAndDispose(window.GetLastRenderedFrame()).Must().Be(Colors.Blue);
   });

   [XF] public Task the_window_is_not_drawn_while_Testalonia_works() => RunOnUiThread(() =>
   {
      var content = ShowWindow().Content;
      IDesktop.Current.Mouse.Click(content);
      IDesktop.Current.WaitUntil(() => content.Color == Colors.Blue, "the window was blue");
      IDesktop.Current.WaitUntilIdle();
      content.DrawingCount.Must().Be(0);
   });
}
