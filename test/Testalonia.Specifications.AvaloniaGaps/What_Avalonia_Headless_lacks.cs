using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;

namespace Testalonia.Specifications.AvaloniaGaps;

///<summary>
/// Specifies the gaps in Avalonia.Headless that Testalonia closes. Does not use Testalonia.<br/>
/// When a fact fails with a new version of Avalonia, Avalonia may have closed the gap. The code of Testalonia for that gap may then be unnecessary or incorrect.
///</summary>
public class What_Avalonia_Headless_lacks
{
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(What_Avalonia_Headless_lacks));

   ///<summary>The session finds this method by its name.</summary>
   // ReSharper disable once UnusedMember.Global
   public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<ScenarioApplication>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { OverlayPopups = false, UseHeadlessDrawing = false });

   static Task RunOnUiThread(Action specification) => Session.Dispatch(specification, CancellationToken.None);

   static Window Show(Control? content = null)
   {
      var window = new Window { Content = content, Width = 200, Height = 100 };
      window.Show();
      Dispatcher.UIThread.RunJobs();
      return window;
   }

   ///<summary>A button that fills its window.</summary>
   static Button CreateButton(Action? onClick = null)
   {
      var button = new Button { Content = "Save", HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch };
      button.Click += (_, _) => onClick?.Invoke();
      return button;
   }

   static void Click(Window window)
   {
      window.MouseDown(new Point(50, 50), MouseButton.Left);
      window.MouseUp(new Point(50, 50), MouseButton.Left);
   }

   [XF] public Task all_windows_are_active_at_once() => RunOnUiThread(() =>
   {
      var (first, second) = (Show(), Show());
      (first.IsActive, second.IsActive).Must().Be((true, true));
   });

   [XF] public Task a_minimized_window_stays_active() => RunOnUiThread(() =>
   {
      var window = Show();
      window.WindowState = WindowState.Minimized;
      Dispatcher.UIThread.RunJobs();
      window.IsActive.Must().BeTrue();
   });

   [XF] public Task a_maximized_window_keeps_its_size() => RunOnUiThread(() =>
   {
      var window = Show();
      window.WindowState = WindowState.Maximized;
      Dispatcher.UIThread.RunJobs();
      window.ClientSize.Must().Be(new Size(200, 100));
   });

   [XF] public void there_is_no_option_for_the_screen() => typeof(AvaloniaHeadlessPlatformOptions).GetProperties().Select(it => it.Name).Must(it => !it.Any(name => name.Contains("Screen", StringComparison.Ordinal)));

   [XF] public Task a_window_that_a_dialog_blocks_can_be_clicked() => RunOnUiThread(() =>
   {
      var clicks = 0;
      var owner = Show(CreateButton(() => clicks++));
      _ = new Window().ShowDialog(owner);
      Click(owner);
      clicks.Must().Be(1);
   });

   [XF] public Task a_window_can_be_clicked_through_another_in_front_of_it() => RunOnUiThread(() =>
   {
      var clicks = 0;
      var coveredWindow = Show(CreateButton(() => clicks++));
      Show();
      Click(coveredWindow);
      clicks.Must().Be(1);
   });

   [XF] public Task a_menu_becomes_the_active_window() => RunOnUiThread(() =>
   {
      var button = CreateButton();
      Show(button);
      var item = new MenuItem { Header = "Copy" };
      new MenuFlyout { Items = { item } }.ShowAt(button);
      Dispatcher.UIThread.RunJobs();
      ((WindowBase)TopLevel.GetTopLevel(item)!).IsActive.Must().BeTrue();
   });

   [XF] public Task the_transparent_pixels_of_a_frame_are_marked_as_opaque() => RunOnUiThread(() =>
   {
      var window = new Window { TransparencyLevelHint = [WindowTransparencyLevel.Transparent], Background = Brushes.Transparent, Width = 200, Height = 100 };
      window.Show();
      using var frame = window.CaptureRenderedFrame()!;
      using var pixels = frame.Lock();
      (FirstPixel: Marshal.ReadInt32(pixels.Address), pixels.AlphaFormat).Must().Be((0, AlphaFormat.Opaque));
   });

   [XF] public Task a_window_is_drawn_on_each_change_although_nothing_reads_its_image() => RunOnUiThread(() =>
   {
      var content = new DrawingCounter { Color = Colors.Red };
      var window = Show(content);
      content.PointerPressed += (_, _) => content.Color = Colors.Blue;
      var initialCount = content.DrawingCount;
      Click(window);
      content.DrawingCount.Must().BeGreaterThan(initialCount);
   });

   [XF] public Task a_frame_shows_a_rounded_corner_slightly_differently_after_a_part_of_it_was_redrawn() => RunOnUiThread(() =>
   {
      var content = new RoundedRectangle();
      var window = Show(content);
      using var firstFrame = window.CaptureRenderedFrame()!;
      content.RequestRedrawOfCorner();
      using var secondFrame = window.CaptureRenderedFrame()!;
      secondFrame.GetPixelsThatDifferFrom(firstFrame).Must().NotBeEmpty();
   });

   [XF] public Task no_number_of_frames_ends_an_animation_before_its_time() => RunOnUiThread(() =>
   {
      var content = new Border { Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMinutes(1) }] };
      Show(content);
      content.Opacity = 1;
      for(var frame = 0; frame < 100; frame++)
      {
         AvaloniaHeadlessPlatform.ForceRenderTimerTick();
         Dispatcher.UIThread.RunJobs();
      }

      content.Opacity.Must().BeLessThan(1);
   });

   [XF] public Task pressing_a_key_types_nothing() => RunOnUiThread(() =>
   {
      var textBox = new TextBox();
      var window = Show(textBox);
      textBox.Focus();
      window.KeyPressQwerty(PhysicalKey.A, RawInputModifiers.None);
      window.KeyReleaseQwerty(PhysicalKey.A, RawInputModifiers.None);
      (textBox.Text ?? "").Must().Be("");
   });

   [XF] public Task running_the_waiting_jobs_does_not_run_the_timers_that_are_due() => RunOnUiThread(() =>
   {
      var hasRun = false;
      DispatcherTimer.RunOnce(() => hasRun = true, TimeSpan.FromMilliseconds(1));
      Thread.Sleep(50);
      Dispatcher.UIThread.RunJobs();
      hasRun.Must().BeFalse();
   });
}
