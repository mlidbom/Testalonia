namespace Testalonia;

///<summary>
/// The application threw an exception on the UI thread before the call that throws this, with nobody there to catch it, such as in what it loads in the background. The call has probably nothing to do with it.
///</summary>
///<remarks><see cref="Exception.InnerException"/> is what the application threw. It's an <see cref="AggregateException"/> when it threw several.</remarks>
public sealed class EarlierUnhandledException : Exception
{
   internal EarlierUnhandledException(Exception thrown)
      : base($"The application threw {Describe(thrown)} on the UI thread before this call, while no specification was waiting for it. It probably has nothing to do with this call.", thrown) {}

   //bug: An AggregateException that the application itself threw, with several exceptions in it, is described as several exceptions too, though the application threw one.
   //   Only ApplicationFailures knows which of the two it is.
   static string Describe(Exception thrown) => thrown is AggregateException { InnerExceptions: { Count: > 1 } several } ? $"{several.Count} exceptions" : thrown.GetType().Name;
}
