using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;

namespace Testalonia.Specifications.UsingHeadlessUnitTestSession;

///<summary>A specification of what a screenshot shows of a red control that fades in on a white window.</summary>
public abstract class AnimationSpecification
{
   ///<summary>Longer than a slow machine takes for a screenshot, so that the animation is still running when nothing skips it.</summary>
   protected static readonly TimeSpan FadeTime = TimeSpan.FromSeconds(5);

   ///<summary>Shows a white window with <paramref name="content"/>.</summary>
   protected static Window Show(Control content)
   {
      var window = new Window { Content = content, Width = 200, Height = 100, Background = Brushes.White };
      window.Show();
      IDesktop.Current.WaitUntilIdle();
      return window;
   }

   protected static Border CreateRedBorder() => new() { Background = Brushes.Red };

   protected static Border CreateBorderWithTransition(TimeSpan? duration = null) => new() { Background = Brushes.Red, Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = duration ?? FadeTime }] };

   ///<summary>Shows a red control that has just begun to fade in with a transition.</summary>
   protected static (Window Window, Border Border) ShowTransition()
   {
      var border = CreateBorderWithTransition();
      var window = Show(border);
      border.Opacity = 1;
      return (window, border);
   }

   ///<summary>Fades <paramref name="control"/> in with an animation that runs in Avalonia's compositor.</summary>
   protected static void FadeInInCompositor(Control control)
   {
      var visual = ElementComposition.GetElementVisual(control)!;
      var fade = visual.Compositor.CreateScalarKeyFrameAnimation();
      fade.InsertKeyFrame(0, 0);
      fade.InsertKeyFrame(1, 1);
      fade.Duration = FadeTime;
      visual.StartAnimation("Opacity", fade);
   }

   protected static Color GetColorInScreenshot(Window window)
   {
      using var screenshot = IDesktop.Current.CaptureScreenshot(window);
      return screenshot.GetColorAt(0, 0);
   }
}
