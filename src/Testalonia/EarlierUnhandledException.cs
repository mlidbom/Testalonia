namespace Testalonia;

///<summary>
/// Before the call that throws this, the application threw an unhandled exception on the UI thread, such as in code that loads data in the background.<br/>
/// The call was not executed and can be retried.
///</summary>
///<remarks><see cref="Exception.InnerException"/> is the exception that the application threw, or an <see cref="AggregateException"/> of them when it threw several.</remarks>
public sealed class EarlierUnhandledException : Exception
{
   ///<param name="thrown">The unhandled exceptions that the application threw: at least one.</param>
   internal EarlierUnhandledException(IReadOnlyList<Exception> thrown)
      : base($"Before this call, the application threw {(thrown.Count == 1 ? $"an unhandled {thrown[0].GetType().Name}" : $"{thrown.Count} unhandled exceptions")} on the UI thread. This call was not executed and can be retried.",
             thrown.Count == 1 ? thrown[0] : new AggregateException(thrown)) {}
}
