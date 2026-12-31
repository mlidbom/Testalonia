using Avalonia;
using Avalonia.Threading;
using Testalonia._private.Threading;

namespace Testalonia._private;

///<summary>Runs an application on a UI thread of its own, from its start until the process ends.</summary>
static class DesktopThread
{
   static int _isStarted;

   public static IDesktop Start(Func<AppBuilder> buildApplication, DesktopOptions options)
   {
      if(Interlocked.Exchange(ref _isStarted, 1) == 1) throw new InvalidOperationException("An application has been started on a desktop already. Avalonia allows one per process.");

      var started = new TaskCompletionSource<IDesktop>(TaskCreationOptions.RunContinuationsAsynchronously);
      new Thread(() =>
      {
         try
         {
            Desktop.Configure(buildApplication(), options, () => ApplicationFailures.CollectFrom(Dispatcher.UIThread)).SetupWithoutStarting();
            started.SetResult(Desktop.Current);
         }
#pragma warning disable CA1031 // The caller of Start gets it.
         catch(Exception failure)
#pragma warning restore CA1031
         {
            started.SetException(failure);
            return;
         }

         Dispatcher.UIThread.MainLoop(CancellationToken.None);
      }) { IsBackground = true, Name = "Testalonia's UI thread" }.Start();
      return started.Task.GetAwaiter().GetResult();
   }
}
