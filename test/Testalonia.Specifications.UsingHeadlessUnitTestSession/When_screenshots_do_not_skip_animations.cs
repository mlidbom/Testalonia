using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>Specifies the default of <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/>.</summary>
public class When_screenshots_do_not_skip_animations : AnimationSpecification
{
   ///<summary>A class of its own, because <see cref="HeadlessUnitTestSession.StartNew(Type)"/> waits until another thread has called <see cref="BuildAvaloniaApp"/>.</summary>
   static class ApplicationWithDefaultOptions
   {
      ///<summary>The session finds this method by its name.</summary>
      // ReSharper disable once UnusedMember.Local
      public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseTestalonia();
   }

   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(ApplicationWithDefaultOptions));

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   [XF] public Task a_screenshot_shows_a_transition_as_it_is() => RunOnUiThread(() =>
   {
      var (window, border) = ShowTransition();
      GetColorInScreenshot(window).Must().NotBe(Colors.Red);
      border.Opacity.Must().BeLessThan(1);
   });

   [XF] public Task a_screenshot_shows_an_animation_that_runs_in_the_compositor_as_it_is() => RunOnUiThread(() =>
   {
      var border = CreateRedBorder();
      var window = Show(border);
      FadeInInCompositor(border);
      GetColorInScreenshot(window).Must().NotBe(Colors.Red);
   });
}
