using System.Diagnostics;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Specifies <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/>, which applies to an entire application. Here, each specification has its own.</summary>
public class When_screenshots_skip_animations : AnimationSpecification
{
   ///<summary>A class of its own, because <see cref="HeadlessUnitTestSession.StartNew(Type)"/> waits until another thread has called <see cref="BuildAvaloniaApp"/>.</summary>
   static class ApplicationThatSkipsAnimations
   {
      ///<summary>The session finds this method by its name.</summary>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia(new DesktopOptions { SkipAnimationsBeforeScreenshots = true });
   }

   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(ApplicationThatSkipsAnimations));

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   static void CaptureScreenshot() => IDesktop.Current.CaptureScreenshot().Dispose();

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
      screenshot.GetColorAt(0, 0).Must().NotBe(Colors.Red);
      border.Opacity.Must().BeLessThan(1);
   });
}
