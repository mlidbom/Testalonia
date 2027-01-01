using Avalonia;
using Avalonia.Threading;
using Testalonia._private.Threading;

namespace Testalonia._private;

///<summary>Runs an application on a dedicated UI thread until the process exits.</summary>
static class DesktopThread
{
   static int _isStarted;

   public static IDesktop Start(Func<AppBuilder> buildApplication, DesktopOptions options)
   {
      if(Interlocked.Exchange(ref _isStarted, 1) == 1) throw new InvalidOperationException($"{nameof(IDesktop)}.{nameof(IDesktop.Start)} has already been called in this process. Avalonia allows only one application per process.");

      var startCompletion = new TaskCompletionSource<IDesktop>(TaskCreationOptions.RunContinuationsAsynchronously);
      new Thread(() => RunApplication(buildApplication, options, startCompletion)) { IsBackground = true, Name = "Testalonia's UI thread" }.Start();
      return startCompletion.Task.GetAwaiter().GetResult();
   }

   ///<param name="buildApplication">Configures the application.</param>
   ///<param name="options">The options of the desktop.</param>
   ///<param name="startCompletion">Completed with the desktop when the application is initialized, or with the exception that prevented the initialization.</param>
   static void RunApplication(Func<AppBuilder> buildApplication, DesktopOptions options, TaskCompletionSource<IDesktop> startCompletion)
   {
      var unhandledExceptions = new UnhandledExceptionQueue();
      try
      {
         DesktopPlatform.Configure(buildApplication(), options, unhandledExceptions).SetupWithoutStarting();
         startCompletion.SetResult(DesktopPlatform.Current);
      }
#pragma warning disable CA1031 // Start throws it to its caller.
      catch(Exception exception)
#pragma warning restore CA1031
      {
         startCompletion.SetException(exception);
         return;
      }

      while(true) RunUntilUnhandledException(unhandledExceptions);
   }

   ///<summary>Runs the UI thread until the application throws an unhandled exception, which normally terminates the process.</summary>
   static void RunUntilUnhandledException(UnhandledExceptionQueue unhandledExceptions)
   {
      try
      {
         Dispatcher.UIThread.MainLoop(CancellationToken.None);
      }
#pragma warning disable CA1031 // The current or the next call to the desktop throws it.
      catch(Exception exception)
#pragma warning restore CA1031
      {
         unhandledExceptions.Enqueue(exception);
      }
   }
}
