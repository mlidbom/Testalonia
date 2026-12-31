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
   ///<summary>Returns no task, as an event handler of an application, so that what it throws has nobody to go to.</summary>
   static async void LoadInVain()
   {
      await Task.Delay(50);
      throw new NotSupportedException("from the application");
   }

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

   public class in_vain : When_a_specification_waits
   {
      readonly string _message;

      public in_vain()
      {
         Show("The document");
         _message = Invoking(() => Desktop.WaitUntil(() => false, "the document was saved", TimeSpan.FromMilliseconds(50), () => "Saved so far: 3 of 5 pages.")).Must().Throw<TimeoutException>().Which.Message;
      }

      [XF] public void the_exception_tells_what_was_waited_for() => _message.Must().StartWith("Waited in vain until the document was saved, for 0.1 seconds.");
      [XF] public void it_tells_the_details_that_the_specification_gives() => _message.Must().Contain("Saved so far: 3 of 5 pages.");
      [XF] public void it_tells_which_windows_are_shown() => _message.Must().Contain("Shown, from the front: the window \"The document\", active.");

      [XF] public void it_tells_where_a_picture_of_the_desktop_is_saved()
      {
         const string label = "A picture of the desktop: ";
         _message[(_message.IndexOf(label, StringComparison.Ordinal) + label.Length)..].Trim().Must().Satisfy(File.Exists);
      }
   }

   public class and_the_application_throws : When_a_specification_waits
   {
      [XF] public void the_wait_throws_the_same_exception() => Invoking(() =>
      {
         Desktop.Run(LoadInVain);
         Desktop.WaitUntil(() => false, "something that never happens", TimeSpan.FromSeconds(5));
      }).Must().Throw<NotSupportedException>().Which.Message.Must().Be("from the application");
   }

   public class not_and_the_application_throws_meanwhile : When_a_specification_waits
   {
      public not_and_the_application_throws_meanwhile()
      {
         Desktop.Run(LoadInVain);
         Thread.Sleep(200);
      }

      static EarlierUnhandledException CatchFromNextCall() => Invoking(() => Desktop.Run(() => {})).Must().Throw<EarlierUnhandledException>().Which;

      [XF] public void the_next_call_throws_that_it_happened_before() =>
         CatchFromNextCall().Message.Must().Be("The application threw NotSupportedException on the UI thread before this call, while no specification was waiting for it. It probably has nothing to do with this call.");

      [XF] public void the_exception_of_the_application_is_in_what_it_throws() => CatchFromNextCall().InnerException!.Message.Must().Be("from the application");

      [XF] public void a_wait_throws_the_exception_of_the_application_itself() =>
         Invoking(() => Desktop.WaitUntil(() => false, "something that never happens", TimeSpan.FromSeconds(5))).Must().Throw<NotSupportedException>();

      [XF] public void the_desktop_can_be_used_after_that_call()
      {
         CatchFromNextCall();
         Read(() => 42).Must().Be(42);
      }

      public class several_times : not_and_the_application_throws_meanwhile
      {
         public several_times()
         {
            Dispatcher.UIThread.Post(LoadInVain);
            Thread.Sleep(200);
         }

         [XF] public void all_exceptions_of_the_application_are_in_what_the_next_call_throws()
         {
            var thrown = CatchFromNextCall();
            thrown.Message.Must().StartWith("The application threw 2 exceptions on the UI thread before this call");
            ((AggregateException)thrown.InnerException!).InnerExceptions.Select(it => it.Message).Must().SequenceEqual(["from the application", "from the application"]);
         }
      }
   }

   public class while_the_application_handles_what_it_throws_itself : When_a_specification_waits
   {
      readonly List<string> _handled = [];

      public while_the_application_handles_what_it_throws_itself() => Desktop.Run(() => Dispatcher.UIThread.UnhandledException += Handle);

      public override void Dispose()
      {
         Desktop.Run(() => Dispatcher.UIThread.UnhandledException -= Handle);
         base.Dispose();
      }

      void Handle(object sender, DispatcherUnhandledExceptionEventArgs unhandled)
      {
         _handled.Add(unhandled.Exception.Message);
         unhandled.Handled = true;
      }

      [XF] public void neither_the_wait_nor_the_next_call_throws()
      {
         Desktop.Run(LoadInVain);
         Desktop.WaitUntil(() => _handled.Count > 0, "the application handled its exception");
         Desktop.Run(() => {});
         _handled.Must().SequenceEqual(["from the application"]);
      }
   }
}
