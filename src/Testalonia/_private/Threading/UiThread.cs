using Avalonia.Headless;
using Avalonia.Threading;
using Testalonia._private.Rendering;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Threading;

///<summary>The UI thread of the application.</summary>
///<param name="dispatcher">The dispatcher of the thread.</param>
///<param name="unhandledExceptions">Stores the unhandled exceptions of the application, when <see cref="DesktopThread"/> runs the thread. Null when other code runs it, which then receives the exceptions.</param>
///<param name="rendering">Suspended in each method that runs frames.</param>
sealed class UiThread(Dispatcher dispatcher, UnhandledExceptionQueue? unhandledExceptions, WindowRendering rendering)
{
   ///<exception cref="EarlierUnhandledException">The application threw an unhandled exception after the previous call.</exception>
   public TResult Run<TResult>(Func<TResult> function) => Invoke(() =>
   {
      unhandledExceptions?.ThrowEarlierUnhandledExceptionIfAny(); // Checked on the UI thread, because the application can still throw an exception while the function is queued.
      return function();
   });

   ///<exception cref="EarlierUnhandledException">The application threw an unhandled exception after the previous call.</exception>
   public void Run(Action action) => Run(action.ToFunc());

   ///<summary>Executes <paramref name="function"/>, which reads the state of the desktop, after <see cref="RunUntilIdle"/>.</summary>
   public TResult RunWhenIdle<TResult>(Func<TResult> function) => Run(() =>
   {
      RunUntilIdle();
      return function();
   });

   ///<summary>
   /// Executes <paramref name="wait"/>, which waits for the application. Throws unhandled exceptions of the application unchanged, both those thrown during the wait and those thrown since the previous call:<br/>
   /// when an operation that was started just before the wait fails, only timing determines whether it throws before or during the wait.
   ///</summary>
   public void RunWait(Action wait)
   {
      unhandledExceptions?.ThrowIfAny();
      Invoke(wait.ToFunc());
   }

   ///<summary>Executes <paramref name="action"/>, which performs a user action, with <see cref="RunUntilIdle"/> before and after it, so that the application has processed earlier work first, and the effects of the action when this method returns.</summary>
   public void RunUserAction(Action action) => Run(() => rendering.RunSuspended(() => // Avalonia's headless platform runs frames before and after each input.
   {
      RunUntilIdle();
      action();
      RunUntilIdle();
   }));

   ///<summary>Executes all queued dispatcher operations, and lays out the windows, without rendering them. Must be called on the UI thread.</summary>
   public void RunUntilIdle() => rendering.RunSuspended(RunFrames);

   ///<summary>
   /// Does the same as <see cref="RunUntilIdle"/>, but renders the windows. This takes longer in a large window. Work of the application on other threads, such as loading a picture, often finishes meanwhile.<br/>
   /// Must be called on the UI thread.
   ///</summary>
   public void RenderUntilIdle() => rendering.RunResumed(RunFrames);

   void RunFrames()
   {
      const int frames = 2; // The first frame lays out the changes. Hit testing takes them into account only from the second frame on.
      dispatcher.RunJobs();
      for(var frame = 0; frame < frames; frame++)
      {
         AvaloniaHeadlessPlatform.ForceRenderTimerTick();
         dispatcher.RunJobs();
      }
   }

   ///<summary>
   /// Completes the resizing of a window, which Avalonia's headless platform posts to the dispatcher, unlike the real platform. Executes only operations with the priority <see cref="DispatcherPriority.Send"/>,<br/>
   /// so that other posted operations of the application do not run while a window has its new size but not yet its new state. Must be called on the UI thread.
   ///</summary>
   public void FinishResizing() => dispatcher.RunJobs(DispatcherPriority.Send);

   ///<summary>Runs the dispatcher for <paramref name="time"/>, including timers and continuations of work on other threads. Must be called on the UI thread.</summary>
   public void Pump(TimeSpan time)
   {
      var frame = new DispatcherFrame();
      using(DispatcherTimer.RunOnce(() => frame.Continue = false, time, DispatcherPriority.Send)) rendering.RunSuspended(() => dispatcher.PushFrame(frame));
      unhandledExceptions?.ThrowIfAny();
   }

   TResult Invoke<TResult>(Func<TResult> function)
   {
      if(dispatcher.CheckAccess()) return function();

      if(unhandledExceptions is null)
         throw new InvalidOperationException($"This member must be called on the UI thread, for example in HeadlessUnitTestSession.Dispatch, because Testalonia does not run that thread. To call the desktop from any thread, start the application with {nameof(IDesktop)}.{nameof(IDesktop.Start)}.");

      var result = dispatcher.Invoke(function);
      unhandledExceptions.ThrowIfAny();
      return result;
   }
}
