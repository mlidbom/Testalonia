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
      if(Take() is {} failure) throw new EarlierUnhandledException(failure);
   }

   ///<summary>Throws what the application threw as it was, for a call that may have caused it.</summary>
   public void ThrowIfAny()
   {
      if(Take() is {} failure) ExceptionDispatchInfo.Throw(failure);
   }

   Exception? Take()
   {
      List<Exception> failures = [];
      while(_failures.TryDequeue(out var failure)) failures.Add(failure);
      return failures.Count > 1 ? new AggregateException("The application threw several exceptions on the UI thread.", failures) : failures.SingleOrDefault();
   }
}
