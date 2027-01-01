using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;

namespace Testalonia._private.Threading;

///<summary>Stores the unhandled exceptions that the application threw on the UI thread, until a call to the desktop throws them.</summary>
sealed class UnhandledExceptionQueue
{
   readonly ConcurrentQueue<Exception> _exceptions = [];

   public void Enqueue(Exception exception) => _exceptions.Enqueue(exception);

   ///<summary>Throws the stored exceptions at the start of a call, which cannot have caused them.</summary>
   ///<exception cref="EarlierUnhandledException">At least one exception is stored.</exception>
   public void ThrowEarlierUnhandledExceptionIfAny()
   {
      if(DequeueAll() is { Count: > 0 } exceptions) throw new EarlierUnhandledException(exceptions);
   }

   ///<summary>Throws the stored exception unchanged, or several in an <see cref="AggregateException"/>, for a call that may have caused them.</summary>
   public void ThrowIfAny()
   {
      var exceptions = DequeueAll();
      if(exceptions.Count == 1) ExceptionDispatchInfo.Throw(exceptions[0]);
      if(exceptions.Count > 1) throw new AggregateException($"The application threw {exceptions.Count} unhandled exceptions on the UI thread.", exceptions);
   }

   List<Exception> DequeueAll()
   {
      List<Exception> exceptions = [];
      while(_exceptions.TryDequeue(out var exception)) exceptions.Add(exception);
      return exceptions;
   }
}
