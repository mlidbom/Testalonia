using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using Avalonia.Threading;

namespace Testalonia._private.Threading;

///<summary>What the application threw on the UI thread while no specification was waiting for it, such as in a timer. The next call from a specification throws it.</summary>
sealed class ApplicationFailures
{
   readonly ConcurrentQueue<Exception> _failures = [];

   public static ApplicationFailures CollectFrom(Dispatcher dispatcher)
   {
      var failures = new ApplicationFailures();
      dispatcher.UnhandledException += (_, unhandled) =>
      {
         failures._failures.Enqueue(unhandled.Exception);
         unhandled.Handled = true;
      };
      return failures;
   }

   public void ThrowIfAny()
   {
      List<Exception> failures = [];
      while(_failures.TryDequeue(out var failure)) failures.Add(failure);
      if(failures.Count == 1) ExceptionDispatchInfo.Throw(failures[0]);
      if(failures.Count > 1) throw new AggregateException("The application threw several exceptions on the UI thread.", failures);
   }
}
