using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;

namespace Testalonia._private.Threading;

///<summary>Stores the unhandled exceptions that the application threw on the UI thread, until a call to the desktop throws them.</summary>
sealed class ApplicationFailures
{
   readonly ConcurrentQueue<Exception> _failures = [];

   public void Add(Exception failure) => _failures.Enqueue(failure);

   ///<summary>Throws the stored exceptions at the start of a call, which cannot have caused them.</summary>
   ///<exception cref="EarlierUnhandledException">At least one exception is stored.</exception>
   public void ThrowEarlierIfAny()
   {
      if(TakeAll() is { Count: > 0 } failures) throw new EarlierUnhandledException(failures);
   }

   ///<summary>Throws the stored exception unchanged, or several in an <see cref="AggregateException"/>, for a call that may have caused them.</summary>
   public void ThrowIfAny()
   {
      var failures = TakeAll();
      if(failures.Count == 1) ExceptionDispatchInfo.Throw(failures[0]);
      if(failures.Count > 1) throw new AggregateException($"The application threw {failures.Count} unhandled exceptions on the UI thread.", failures);
   }

   List<Exception> TakeAll()
   {
      List<Exception> failures = [];
      while(_failures.TryDequeue(out var failure)) failures.Add(failure);
      return failures;
   }
}
