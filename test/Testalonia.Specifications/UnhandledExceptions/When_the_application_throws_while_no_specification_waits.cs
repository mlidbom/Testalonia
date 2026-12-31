using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UnhandledExceptions;

public class When_the_application_throws_while_no_specification_waits : UnhandledExceptionSpecification
{
   public When_the_application_throws_while_no_specification_waits() => LetApplicationThrow();

   ///<summary>Posts it, because a call to <see cref="DesktopSpecification.Desktop"/> would throw what the application has thrown before.</summary>
   static void LetApplicationThrow()
   {
      Dispatcher.UIThread.Post(LoadInVain);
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

   public class several_times : When_the_application_throws_while_no_specification_waits
   {
      public several_times() => LetApplicationThrow();

      [XF] public void all_exceptions_of_the_application_are_in_what_the_next_call_throws()
      {
         var thrown = CatchFromNextCall();
         thrown.Message.Must().StartWith("The application threw 2 exceptions on the UI thread before this call");
         ((AggregateException)thrown.InnerException!).InnerExceptions.Select(it => it.Message).Must().SequenceEqual(["from the application", "from the application"]);
      }
   }
}
