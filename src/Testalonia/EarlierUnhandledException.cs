namespace Testalonia;

///<summary>
/// The application threw an exception on the UI thread before the call that throws this, with nobody there to catch it, such as in what it loads in the background. The call has probably nothing to do with it.
///</summary>
///<remarks><see cref="Exception.InnerException"/> is what the application threw. It's an <see cref="AggregateException"/> when it threw several.</remarks>
public sealed class EarlierUnhandledException : Exception
{
   ///<param name="thrown">What the application threw: at least one.</param>
   internal EarlierUnhandledException(IReadOnlyList<Exception> thrown)
      : base($"The application threw {(thrown.Count == 1 ? thrown[0].GetType().Name : $"{thrown.Count} exceptions")} on the UI thread before this call, while no specification was waiting for it. It probably has nothing to do with this call.",
             thrown.Count == 1 ? thrown[0] : new AggregateException(thrown)) {}
}
