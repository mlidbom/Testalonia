using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UnhandledExceptions;

public class When_the_application_throws_while_no_specification_waits : UnhandledExceptionSpecification
{
   static EarlierUnhandledException CatchFromNextCall() => Invoking(() => Desktop.Run(() => {})).Must().Throw<EarlierUnhandledException>().Which;

   public class one_time : When_the_application_throws_while_no_specification_waits
   {
      public one_time() => ThrowInApplication(new NotSupportedException("from the application"));

      [XF] public void the_next_call_throws_that_it_happened_before() =>
         CatchFromNextCall().Message.Must().Be("Before this call, the application threw an unhandled NotSupportedException on the UI thread. This call was not executed and can be retried.");

      [XF] public void the_exception_of_the_application_is_in_what_it_throws() => CatchFromNextCall().InnerException!.Message.Must().Be("from the application");

      [XF] public void a_wait_until_something_throws_the_exception_of_the_application_itself() =>
         Invoking(() => Desktop.WaitUntil(() => false, "something that never happens", TimeSpan.FromSeconds(5))).Must().Throw<NotSupportedException>();

      [XF] public void a_wait_until_the_application_is_idle_throws_the_exception_of_the_application_itself() => Invoking(() => Desktop.WaitUntilIdle()).Must().Throw<NotSupportedException>();

      [XF] public void the_next_call_is_not_executed_and_can_be_retried()
      {
         var executions = 0;
         Invoking(() => Desktop.Run(() => executions++)).Must().Throw<EarlierUnhandledException>();
         executions.Must().Be(0);
         Desktop.Run(() => executions++);
         executions.Must().Be(1);
      }
   }

   public class two_times : When_the_application_throws_while_no_specification_waits
   {
      public two_times()
      {
         ThrowInApplication(new NotSupportedException("the first"));
         ThrowInApplication(new NotSupportedException("the second"));
      }

      [XF] public void both_exceptions_of_the_application_are_in_what_the_next_call_throws()
      {
         var exception = CatchFromNextCall();
         exception.Message.Must().Be("Before this call, the application threw 2 unhandled exceptions on the UI thread. This call was not executed and can be retried.");
         ((AggregateException)exception.InnerException!).InnerExceptions.Select(it => it.Message).Must().SequenceEqual(["the first", "the second"]);
      }
   }

   public class one_exception_with_several_in_it : When_the_application_throws_while_no_specification_waits
   {
      [XF] public void the_next_call_throws_that_it_was_one()
      {
         ThrowInApplication(new AggregateException(new NotSupportedException(), new NotSupportedException()));
         CatchFromNextCall().Message.Must().StartWith("Before this call, the application threw an unhandled AggregateException on the UI thread.");
      }
   }

   public class and_the_next_call_already_waits_for_its_turn_on_the_UI_thread : When_the_application_throws_while_no_specification_waits
   {
      [XF] public void it_throws_that_it_happened_before()
      {
         Dispatcher.UIThread.Post(() => Thread.Sleep(100), DispatcherPriority.Send);
         Dispatcher.UIThread.Post(() => throw new NotSupportedException("from the application"), DispatcherPriority.Send);
         CatchFromNextCall().InnerException!.Message.Must().Be("from the application");
      }
   }
}
