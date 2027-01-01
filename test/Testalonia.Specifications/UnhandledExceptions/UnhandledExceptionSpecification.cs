using Avalonia.Threading;

namespace Testalonia.Specifications.UnhandledExceptions;

///<summary>A specification of how the <see cref="IDesktop"/> reports unhandled exceptions that the application throws on the UI thread.</summary>
public abstract class UnhandledExceptionSpecification : DesktopSpecification
{
   ///<summary>Throws an exception after a delay. Returns void instead of a task, as an event handler does, so that no caller can catch the exception.</summary>
   protected static async void ThrowAfterDelay()
   {
      await Task.Delay(50);
      throw new NotSupportedException("from the application");
   }

   ///<summary>Makes the application throw <paramref name="exception"/> on the UI thread, and returns after that. Does not call the <see cref="IDesktop"/>, which would throw the exception. When called on the UI thread, throws the exception itself.</summary>
   protected static void ThrowInApplication(Exception exception)
   {
      Dispatcher.UIThread.Post(() => throw exception);
      Dispatcher.UIThread.Invoke(() => {}, DispatcherPriority.Background);
   }
}
