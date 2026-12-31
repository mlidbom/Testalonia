using Avalonia.Headless;
using Avalonia.Threading;

namespace Testalonia._private.Threading;

///<summary>The thread that the application's windows live on.</summary>
///<param name="dispatcher">Its dispatcher.</param>
///<param name="failures">Where the failures of the application are collected when the thread is <see cref="DesktopThread"/>'s. Null when something else runs it: that then gets them.</param>
sealed class UiThread(Dispatcher dispatcher, ApplicationFailures? failures)
{
   ///<exception cref="EarlierUnhandledException">The application has thrown something since the last call.</exception>
   public TResult Run<TResult>(Func<TResult> function)
   {
      failures?.ThrowEarlierIfAny();
      return Invoke(function);
   }

   ///<exception cref="EarlierUnhandledException">The application has thrown something since the last call.</exception>
   public void Run(Action action)
   {
      failures?.ThrowEarlierIfAny();
      Invoke(action);
   }

   ///<summary>Runs <paramref name="function"/>, which reads what is on the desktop, after the application has finished what it was doing.</summary>
   public TResult SettleAndRun<TResult>(Func<TResult> function) => Run(() =>
   {
      Settle();
      return function();
   });

   ///<summary>
   /// Runs <paramref name="wait"/>, which waits for what the application does. What the application throws meanwhile is thrown as it is, and also what it has thrown since the last call:<br/>
   /// which of the two it is, only the speed of the machine decides, when what fails was started just before the wait.
   ///</summary>
   public void RunWait(Action wait)
   {
      failures?.ThrowIfAny();
      Invoke(wait);
   }

   ///<summary>Runs what a person does at the desktop: after the application has finished what it was doing, and until it has finished what comes of <paramref name="action"/>.</summary>
   public void RunUserAction(Action action) => Run(() =>
   {
      Settle();
      action();
      Settle();
   });

   ///<summary>Lets the application finish what is waiting to be done on the thread, and draw. Called on the thread.</summary>
   public void Settle()
   {
      const int frames = 2; // The first lays out and draws what has changed. Only from the second on does the mouse find it there.
      dispatcher.RunJobs();
      for(var frame = 0; frame < frames; frame++)
      {
         AvaloniaHeadlessPlatform.ForceRenderTimerTick();
         dispatcher.RunJobs();
      }
   }

   ///<summary>
   /// Lets Avalonia's headless platform finish the resizing of a window, which it posts, and the real platform doesn't. Nothing else that is posted runs, so that the application<br/>
   /// doesn't see a window that has its new size but not yet its new state. Called on the thread.
   ///</summary>
   public void FinishResizing() => dispatcher.RunJobs(DispatcherPriority.Send);

   ///<summary>Lets the application run for <paramref name="time"/> as it does when nobody touches it, with its timers and what comes back from other threads. Called on the thread.</summary>
   public void Pump(TimeSpan time)
   {
      var frame = new DispatcherFrame();
      using(DispatcherTimer.RunOnce(() => frame.Continue = false, time, DispatcherPriority.Send)) dispatcher.PushFrame(frame);
      failures?.ThrowIfAny();
   }

   void Invoke(Action action) => Invoke(() =>
   {
      action();
      return true;
   });

   TResult Invoke<TResult>(Func<TResult> function)
   {
      if(dispatcher.CheckAccess()) return function();

      if(failures is null)
         throw new InvalidOperationException($"This must be called on the UI thread, such as in HeadlessUnitTestSession.Dispatch, because Testalonia doesn't run that thread. To use the desktop from any thread, start the application with {nameof(IDesktop)}.{nameof(IDesktop.Start)}.");

      var result = dispatcher.Invoke(function);
      //bug: For Run, this can throw as it is what the application threw before the function ran: after ThrowEarlierIfAny, while Dispatcher.Invoke still waited for its turn.
      //   IDesktop promises an EarlierUnhandledException for that. For RunWait, it's right.
      failures.ThrowIfAny();
      return result;
   }
}
