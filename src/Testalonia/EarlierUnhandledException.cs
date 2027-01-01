namespace Testalonia;

///<summary>
/// Thrown when the application threw an unhandled exception on the UI thread before the call, for example in code that loads data in the background.<br/>
/// The call was not executed and can be retried.
///</summary>
///<remarks><see cref="Exception.InnerException"/> is the unhandled exception, or an <see cref="AggregateException"/> that contains all of them when the application threw several.</remarks>
public sealed class EarlierUnhandledException : Exception
{
   ///<param name="unhandledExceptions">The unhandled exceptions, at least one.</param>
   internal EarlierUnhandledException(IReadOnlyList<Exception> unhandledExceptions)
      : base($"Before this call, the application threw {(unhandledExceptions.Count == 1 ? $"an unhandled {unhandledExceptions[0].GetType().Name}" : $"{unhandledExceptions.Count} unhandled exceptions")} on the UI thread. This call was not executed and can be retried.",
             unhandledExceptions.Count == 1 ? unhandledExceptions[0] : new AggregateException(unhandledExceptions)) {}
}
