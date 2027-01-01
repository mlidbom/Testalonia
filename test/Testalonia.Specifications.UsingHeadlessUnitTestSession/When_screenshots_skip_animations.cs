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
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Specifies <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/>, which applies to an entire application. Here, each specification has its own.</summary>
public class When_screenshots_skip_animations
{
   ///<summary>A class of its own, because <see cref="HeadlessUnitTestSession.StartNew(Type)"/> waits until another thread has called <see cref="BuildAvaloniaApp"/>.</summary>
   static class ApplicationThatSkipsAnimations
   {
      ///<summary>The session finds this method by its name.</summary>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia(new DesktopOptions { SkipAnimationsBeforeScreenshots = true });
   }

   ///<inheritdoc cref="ApplicationThatSkipsAnimations"/>
   static class ApplicationWithDefaultOptions
   {
      ///<inheritdoc cref="ApplicationThatSkipsAnimations.BuildAvaloniaApp"/>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia();
   }

   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(ApplicationThatSkipsAnimations));
   static readonly HeadlessUnitTestSession SessionWithDefaultOptions = HeadlessUnitTestSession.StartNew(typeof(ApplicationWithDefaultOptions));

   ///<summary>Longer than a slow machine takes for a screenshot, so that the animation is still running when nothing skips it.</summary>
   static readonly TimeSpan FadeTime = TimeSpan.FromSeconds(5);

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);
   static Task RunOnUiThreadWithDefaultOptions(Action specification) => SessionWithDefaultOptions.Dispatch(specification, CancellationToken.None);

   ///<summary>Shows a white window with <paramref name="content"/>.</summary>
   static Window Show(Control content)
   {
      var window = new Window { Content = content, Width = 200, Height = 100, Background = Brushes.White };
      window.Show();
      IDesktop.Current.WaitUntilIdle();
      return window;
   }

   static Border CreateRedBorder() => new() { Background = Brushes.Red };

   static void CaptureScreenshot() => IDesktop.Current.CaptureScreenshot().Dispose();

   static Color GetColorInScreenshot(Window window)
   {
      using var screenshot = IDesktop.Current.CaptureScreenshot(window);
      return GetColor(screenshot);
   }

   ///<summary>The color of the upper left pixel.</summary>
   static Color GetColor(Bitmap screenshot)
   {
      using var copy = new WriteableBitmap(screenshot.PixelSize, screenshot.Dpi, PixelFormat.Rgba8888, AlphaFormat.Unpremul);
      using var pixels = copy.Lock();
      screenshot.CopyPixels(pixels);
      var rgba = new byte[4];
      Marshal.Copy(pixels.Address, rgba, 0, rgba.Length);
      return Color.FromArgb(rgba[3], rgba[0], rgba[1], rgba[2]);
   }

   static Animation CreateFadeIn(TimeSpan duration, IterationCount iterations) => new()
   {
      Duration = duration,
      IterationCount = iterations,
      FillMode = FillMode.Forward,
      Children =
      {
         new KeyFrame { Cue = new Cue(0), Setters = { new Setter(Visual.OpacityProperty, 0.0) } },
         new KeyFrame { Cue = new Cue(1), Setters = { new Setter(Visual.OpacityProperty, 1.0) } }
      }
   };

   static Task FadeInAsync(Control control) => CreateFadeIn(FadeTime, new IterationCount(1)).RunAsync(control);

   static Border CreateBorderWithTransition(TimeSpan? duration = null) => new() { Background = Brushes.Red, Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = duration ?? FadeTime }] };

   ///<summary>Shows a red control that has just begun to fade in with a transition.</summary>
   static (Window Window, Border Border) ShowTransition()
   {
      var border = CreateBorderWithTransition();
      var window = Show(border);
      border.Opacity = 1;
      return (window, border);
   }

   ///<summary>Fades <paramref name="control"/> in with an animation that runs in Avalonia's compositor.</summary>
   static void FadeInInCompositor(Control control)
   {
      var visual = ElementComposition.GetElementVisual(control)!;
      var fade = visual.Compositor.CreateScalarKeyFrameAnimation();
      fade.InsertKeyFrame(0, 0);
      fade.InsertKeyFrame(1, 1);
      fade.Duration = FadeTime;
      visual.StartAnimation("Opacity", fade);
   }

   public class the_screenshot_shows_the_end_of : When_screenshots_skip_animations
   {
      [XF] public Task a_transition() => RunOnUiThread(() => GetColorInScreenshot(ShowTransition().Window).Must().Be(Colors.Red));

      [XF] public Task an_animation_in_a_style() => RunOnUiThread(() =>
      {
         var style = new Style(it => it.OfType<Border>()) { Animations = { CreateFadeIn(FadeTime, new IterationCount(1)) } };
         var border = CreateRedBorder();
         border.Styles.Add(style);
         GetColorInScreenshot(Show(border)).Must().Be(Colors.Red);
      });

      [XF] public Task an_animation_that_runs_in_the_compositor() => RunOnUiThread(() =>
      {
         var border = CreateRedBorder();
         var window = Show(border);
         FadeInInCompositor(border);
         GetColorInScreenshot(window).Must().Be(Colors.Red);
      });

      [XF] public Task several_animations_that_each_start_when_the_previous_one_ends() => RunOnUiThread(() =>
      {
         var border = CreateRedBorder();
         var window = Show(border);
         var finished = 0;
         _ = FadeInRepeatedlyAsync();
         (GetColorInScreenshot(window), finished).Must().Be((Colors.Red, 3));

         async Task FadeInRepeatedlyAsync()
         {
            for(; finished < 3; finished++) await FadeInAsync(border);
         }
      });

      [XF] public Task an_animation_in_the_compositor_that_starts_when_a_transition_ends() => RunOnUiThread(() =>
      {
         var (first, second) = (CreateBorderWithTransition(), CreateRedBorder());
         var window = Show(new Panel { Children = { first, second } });
         first.PropertyChanged += (_, change) =>
         {
            if(change.Property == Visual.OpacityProperty && first.Opacity >= 1) FadeInInCompositor(second);
         };
         first.Background = Brushes.Blue;
         first.Opacity = 1;
         GetColorInScreenshot(window).Must().Be(Colors.Red);
      });

      [XF] public Task a_transition_when_a_handler_of_a_click_captures_it() => RunOnUiThread(() =>
      {
         var border = CreateBorderWithTransition();
         var window = Show(new Panel { Background = Brushes.White, Children = { border } });
         var color = Colors.Transparent;
         window.PointerPressed += (_, _) =>
         {
            border.Opacity = 1;
            color = GetColorInScreenshot(window);
         };
         IDesktop.Current.Mouse.Click(window);
         color.Must().Be(Colors.Red);
      });

      [XF] public Task a_transition_when_a_handler_of_the_end_of_another_one_captures_it() => RunOnUiThread(() =>
      {
         var (window, border) = ShowTransition();
         var other = CreateBorderWithTransition();
         var otherWindow = Show(other);
         var color = Colors.Transparent;
         border.PropertyChanged += (_, change) =>
         {
            if(change.Property != Visual.OpacityProperty || border.Opacity < 1 || other.Opacity > 0) return;
            other.Opacity = 1;
            color = GetColorInScreenshot(otherWindow);
         };
         (GetColorInScreenshot(window), color).Must().Be((Colors.Red, Colors.Red));
      });
   }

   public class after_a_screenshot : When_screenshots_skip_animations
   {
      [XF] public Task the_animations_have_ended_for_the_application_too() => RunOnUiThread(() =>
      {
         var border = ShowTransition().Border;
         CaptureScreenshot();
         border.Opacity.Must().Be(1.0);
      });

      [XF] public Task a_new_animation_takes_its_usual_time() => RunOnUiThread(() =>
      {
         ShowTransition();
         CaptureScreenshot();
         var duration = TimeSpan.FromMilliseconds(200);
         var border = CreateBorderWithTransition(duration);
         Show(border);
         var stopwatch = Stopwatch.StartNew();
         border.Opacity = 1;
         IDesktop.Current.WaitUntil(() => border.Opacity >= 1, "the transition ended", TimeSpan.FromSeconds(5));
         stopwatch.Elapsed.Must().BeGreaterThan(duration / 2);
      });

      [XF] public Task an_endless_animation_continues() => RunOnUiThread(() =>
      {
         var border = CreateRedBorder();
         Show(border);
         _ = CreateFadeIn(TimeSpan.FromSeconds(2), IterationCount.Infinite).RunAsync(border);
         CaptureScreenshot();
         var opacity = border.Opacity;
         IDesktop.Current.WaitUntil(() => border.Opacity > opacity && border.Opacity < opacity + 0.5, "the animation continued from there", TimeSpan.FromSeconds(5));
      });
   }

   [XF] public Task an_application_that_always_starts_another_animation_does_not_block_the_screenshot() => RunOnUiThread(() =>
   {
      var border = CreateRedBorder();
      Show(border);
      _ = FadeInForeverAsync();
      CaptureScreenshot();

      async Task FadeInForeverAsync()
      {
         while(border.IsVisible) await FadeInAsync(border);
      }
   });

   [XF] public Task the_screenshot_of_a_wait_that_times_out_shows_the_animations_as_they_are() => RunOnUiThread(() =>
   {
      var border = ShowTransition().Border;
      var message = Invoking(() => IDesktop.Current.WaitUntil(() => false, "the animation ended", TimeSpan.Zero)).Must().Throw<TimeoutException>().Which.Message;
      const string label = "Screenshot of the desktop: ";
      using var screenshot = new Bitmap(message[(message.IndexOf(label, StringComparison.Ordinal) + label.Length)..].Trim());
      (GetColor(screenshot) == Colors.Red, border.Opacity).Must().Satisfy(it => it is { Item1: false, Item2: < 1 });
   });

   public class by_default_a_screenshot_shows_as_it_is : When_screenshots_skip_animations
   {
      [XF] public Task a_transition() => RunOnUiThreadWithDefaultOptions(() =>
      {
         var (window, border) = ShowTransition();
         (GetColorInScreenshot(window) == Colors.Red, border.Opacity).Must().Satisfy(it => it is { Item1: false, Item2: < 1 });
      });

      [XF] public Task an_animation_that_runs_in_the_compositor() => RunOnUiThreadWithDefaultOptions(() =>
      {
         var border = CreateRedBorder();
         var window = Show(border);
         FadeInInCompositor(border);
         GetColorInScreenshot(window).Must().NotBe(Colors.Red);
      });
   }
}
