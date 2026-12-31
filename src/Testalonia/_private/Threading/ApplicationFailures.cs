using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;

namespace Testalonia._private.Threading;

///<summary>What the application threw on the UI thread while no specification was waiting for it, such as in a timer. The next call from a specification throws it.</summary>
sealed class ApplicationFailures
{
   readonly ConcurrentQueue<Exception> _failures = [];

   public void Add(Exception failure) => _failures.Enqueue(failure);

   ///<summary>For the start of a call, which hasn't caused any of them.</summary>
   ///<exception cref="EarlierUnhandledException">There are some.</exception>
   public void ThrowEarlierIfAny()
   {
      if(TakeAll() is { Count: > 0 } failures) throw new EarlierUnhandledException(failures);
   }

   ///<summary>Throws what the application threw as it was, for a call that may have caused it.</summary>
   public void ThrowIfAny()
   {
      var failures = TakeAll();
      if(failures.Count == 1) ExceptionDispatchInfo.Throw(failures[0]);
      if(failures.Count > 1) throw new AggregateException("The application threw several exceptions on the UI thread.", failures);
   }

   List<Exception> TakeAll()
   {
      List<Exception> failures = [];
      while(_failures.TryDequeue(out var failure)) failures.Add(failure);
      return failures;
   }
}
