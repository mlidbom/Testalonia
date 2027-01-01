using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Waiting;

public class When_a_specification_waits : DesktopSpecification
{
   [XF] public void the_timers_of_the_application_run()
   {
      var ticks = 0;
      Desktop.Run(() => DispatcherTimer.Run(() => ++ticks < 3, TimeSpan.FromMilliseconds(10)));
      Desktop.WaitUntil(() => ticks == 3, "the timer ran");
   }

   [XF] public void what_comes_back_from_other_threads_is_done()
   {
      var text = "";
      Desktop.Run(() => { _ = LoadAsync(); });
      Desktop.WaitUntil(() => text == "loaded", "the text was loaded");

      async Task LoadAsync() => text = await Task.Run(() => "loaded");
   }

   [XF] public void animations_run()
   {
      var border = ShowControl("Animated", () => new Border { Opacity = 0, Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(100) }] });
      Desktop.Run(() => border.Opacity = 1);
      Read(() => border.Opacity).Must().BeLessThan(1);
      Desktop.WaitUntil(() => border.Opacity >= 1, "the animation ended");
   }

   [XF] public void it_can_wait_on_the_UI_thread_too() => Desktop.Run(() =>
   {
      var hasRun = false;
      DispatcherTimer.RunOnce(() => hasRun = true, TimeSpan.FromMilliseconds(20));
      Desktop.WaitUntil(() => hasRun, "the timer ran");
   });

   public class and_the_wait_times_out : When_a_specification_waits
   {
      readonly string _message;

      public and_the_wait_times_out()
      {
         Show("The document");
         _message = Invoking(() => Desktop.WaitUntil(() => false, "the document was saved", TimeSpan.FromMilliseconds(50), () => "Saved so far: 3 of 5 pages.")).Must().Throw<TimeoutException>().Which.Message;
      }

      [XF] public void the_exception_tells_what_was_waited_for() => _message.Must().StartWith("Timed out after 0.1 seconds waiting until the document was saved.");
      [XF] public void it_tells_the_details_that_the_specification_gives() => _message.Must().Contain("Saved so far: 3 of 5 pages.");
      [XF] public void it_tells_which_windows_are_shown() => _message.Must().Contain("Windows shown, from front to back: the window \"The document\", active.");

      [XF] public void it_tells_where_a_screenshot_of_the_desktop_is_saved()
      {
         const string label = "Screenshot of the desktop: ";
         _message[(_message.IndexOf(label, StringComparison.Ordinal) + label.Length)..].Trim().Must().Satisfy(File.Exists);
      }
   }
}
