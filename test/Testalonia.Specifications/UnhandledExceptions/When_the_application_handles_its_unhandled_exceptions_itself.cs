using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.UnhandledExceptions;

public class When_the_application_handles_its_unhandled_exceptions_itself : UnhandledExceptionSpecification
{
   readonly List<string> _handledMessages = [];

   public When_the_application_handles_its_unhandled_exceptions_itself() => Desktop.Run(() => Dispatcher.UIThread.UnhandledException += Handle);

   public override void Dispose()
   {
      Desktop.Run(() => Dispatcher.UIThread.UnhandledException -= Handle);
      base.Dispose();
   }

   void Handle(object sender, DispatcherUnhandledExceptionEventArgs unhandled)
   {
      _handledMessages.Add(unhandled.Exception.Message);
      unhandled.Handled = true;
   }

   [XF] public void neither_the_wait_nor_the_next_call_throws()
   {
      Desktop.Run(ThrowAfterDelay);
      Desktop.WaitUntil(() => _handledMessages.Count > 0, "the application handled its exception");
      Desktop.Run(() => {});
      _handledMessages.Must().SequenceEqual(["from the application"]);
   }
}
