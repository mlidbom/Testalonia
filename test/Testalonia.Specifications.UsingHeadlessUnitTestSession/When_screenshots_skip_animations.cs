using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Rendering.Composition;
using Avalonia.Styling;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>PROTOTYPE of <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/>.</summary>
public class When_screenshots_skip_animations
{
   static class SkippingApplication
   {
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia(new DesktopOptions { SkipAnimationsBeforeScreenshots = true });
   }

   static class DefaultApplication
   {
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia();
   }

   static readonly HeadlessUnitTestSession Skipping = HeadlessUnitTestSession.StartNew(typeof(SkippingApplication));
   static readonly HeadlessUnitTestSession Default = HeadlessUnitTestSession.StartNew(typeof(DefaultApplication));

   static readonly TimeSpan FadeTime = TimeSpan.FromMilliseconds(250);

   static Task Run(HeadlessUnitTestSession session, Action specification) => session.Dispatch(specification, CancellationToken.None);

   static Window Show(Control content)
   {
      var window = new Window { Content = content, Width = 200, Height = 100 };
      window.Show();
      return window;
   }

   static void Capture() => IDesktop.Current.CaptureScreenshot().Dispose();

   static Animation CreateAnimation(TimeSpan duration, IterationCount iterations, double from = 0, double to = 1) => new()
   {
      Duration = duration,
      IterationCount = iterations,
      FillMode = FillMode.Forward,
      Children =
      {
         new KeyFrame { Cue = new Cue(0), Setters = { new Setter(Visual.OpacityProperty, from) } },
         new KeyFrame { Cue = new Cue(1), Setters = { new Setter(Visual.OpacityProperty, to) } }
      }
   };

   static Border ShowFadingByTransition()
   {
      var border = new Border { Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = FadeTime }] };
      Show(border);
      IDesktop.Current.WaitUntilIdle();
      border.Opacity = 1;
      return border;
   }

   ///<summary>As the dialog of a theme does that fades in.</summary>
   static Border ShowFadingByStyle()
   {
      var style = new Style(it => it.OfType<Border>());
      style.Animations.Add(CreateAnimation(FadeTime, new IterationCount(1)));
      var border = new Border { Styles = { style } };
      Show(border);
      return border;
   }

   [XF] public Task by_default_a_transition_is_unfinished_after_a_screenshot() => Run(Default, () =>
   {
      var border = ShowFadingByTransition();
      Capture();
      border.Opacity.Must().BeLessThan(1);
   });

   [XF] public Task a_transition_ends() => Run(Skipping, () =>
   {
      var border = ShowFadingByTransition();
      Capture();
      border.Opacity.Must().Be(1.0);
   });

   [XF] public Task an_animation_of_a_style_ends() => Run(Skipping, () =>
   {
      var border = ShowFadingByStyle();
      Capture();
      border.Opacity.Must().Be(1.0);
   });

   [XF] public Task a_button_of_the_theme_that_has_just_been_enabled_looks_enabled() => Run(Skipping, () =>
   {
      var button = new Button { Content = "Save", IsEnabled = false, Transitions = [new BrushTransition { Property = Avalonia.Controls.Primitives.TemplatedControl.BackgroundProperty, Duration = FadeTime }], Background = Brushes.Red };
      Show(button);
      Capture();
      button.IsEnabled = true;
      button.Background = Brushes.Blue;
      Capture();
      ((ISolidColorBrush)button.Background!).Color.Must().Be(Colors.Blue);
   });

   [XF] public Task animations_that_start_when_others_end_end_too() => Run(Skipping, () =>
   {
      var border = new Border();
      Show(border);
      var finished = 0;
      _ = AnimateAsync();
      Capture();
      finished.Must().Be(3);

      async Task AnimateAsync()
      {
         for(var animation = 0; animation < 3; animation++)
         {
            await CreateAnimation(FadeTime, new IterationCount(1)).RunAsync(border);
            finished++;
         }
      }
   });

   [XF] public Task an_animation_that_runs_in_the_compositor_ends() => Run(Skipping, () =>
   {
      GetColorAfterCompositorAnimation().Must().Be(Colors.Red);
   });

   [XF] public Task by_default_an_animation_that_runs_in_the_compositor_is_unfinished() => Run(Default, () =>
   {
      GetColorAfterCompositorAnimation().Must().NotBe(Colors.Red);
   });

   ///<summary>Fades a red control in, which fills a white window, and returns the color of a screenshot that is captured at once.</summary>
   static Color GetColorAfterCompositorAnimation()
   {
      var red = new Border { Background = Brushes.Red };
      var window = Show(red);
      window.Background = Brushes.White;
      IDesktop.Current.WaitUntilIdle();
      var visual = ElementComposition.GetElementVisual(red)!;
      var fade = visual.Compositor.CreateScalarKeyFrameAnimation();
      fade.InsertKeyFrame(0, 0);
      fade.InsertKeyFrame(1, 1);
      fade.Duration = FadeTime;
      visual.StartAnimation("Opacity", fade);
      using var screenshot = IDesktop.Current.CaptureScreenshot(window);
      using var copy = new WriteableBitmap(screenshot.PixelSize, screenshot.Dpi, PixelFormat.Rgba8888, AlphaFormat.Unpremul);
      using var pixels = copy.Lock();
      screenshot.CopyPixels(pixels);
      var rgba = new byte[4];
      Marshal.Copy(pixels.Address, rgba, 0, rgba.Length);
      return Color.FromArgb(rgba[3], rgba[0], rgba[1], rgba[2]);
   }

   [XF] public Task an_endless_animation_neither_blocks_the_screenshot_nor_stops() => Run(Skipping, () =>
   {
      var border = new Border();
      var other = new Border { Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = FadeTime }] };
      Show(new StackPanel { Children = { border, other } });
      _ = CreateAnimation(TimeSpan.FromSeconds(3), IterationCount.Infinite).RunAsync(border);
      IDesktop.Current.WaitUntilIdle();
      other.Opacity = 1;
      var stopwatch = Stopwatch.StartNew();
      Capture();
      stopwatch.Elapsed.Must().BeLessThan(TimeSpan.FromSeconds(1));
      other.Opacity.Must().Be(1.0);

      var afterScreenshot = border.Opacity;
      IDesktop.Current.WaitUntil(() => border.Opacity > afterScreenshot + 0.05 && border.Opacity < afterScreenshot + 0.3, "the endless animation continued", TimeSpan.FromSeconds(6));
   });

   [XF] public Task an_animation_that_starts_after_the_screenshot_takes_its_usual_time() => Run(Skipping, () =>
   {
      ShowFadingByTransition();
      Capture();
      var border = ShowFadingByTransition();
      var stopwatch = Stopwatch.StartNew();
      IDesktop.Current.WaitUntil(() => border.Opacity >= 1, "the transition ended", TimeSpan.FromSeconds(5));
      stopwatch.Elapsed.Must().Satisfy(it => it > FadeTime / 2 && it < FadeTime * 4);
   });
}
