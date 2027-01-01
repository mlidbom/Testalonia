using System.Diagnostics;
using System.Globalization;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Rendering;
using Testalonia._private.Screenshots;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Waiting;

///<summary>Waits until a condition is true while the application runs. After the timeout, throws an exception that describes the state of the desktop.</summary>
///<param name="uiThread">The UI thread of the application.</param>
///<param name="rendering">Resumed while the code of the specification runs, which can read the image of a window.</param>
///<param name="windows">The windows that the exception describes.</param>
///<param name="screenshots">Saves the screenshot that the exception refers to. It shows the running animations as they are, because the condition can depend on them.</param>
sealed class ConditionWaiter(UiThread uiThread, WindowRendering rendering, WindowManager windows, DesktopScreenshots screenshots)
{
   static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
   static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(5);

   public void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout, Func<string>? getDetails) => uiThread.RunWait(() =>
   {
      var effectiveTimeout = timeout ?? DefaultTimeout;
      var stopwatch = Stopwatch.StartNew();
      while(true)
      {
         uiThread.RunUntilIdle();
         if(rendering.RunResumed(condition)) return;
         if(stopwatch.Elapsed > effectiveTimeout) throw new TimeoutException(DescribeTimeout(description, effectiveTimeout, getDetails));
         uiThread.Pump(PollingInterval);
      }
   });

   string DescribeTimeout(string description, TimeSpan timeout, Func<string>? getDetails)
   {
      var windowDescriptions = windows.ShownWindowsFrontToBack.Select(Describe).ToList();
      List<string> lines = [$"Timed out after {timeout.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)} seconds waiting until {description}."];
      if(getDetails is not null) lines.Add(rendering.RunResumed(getDetails));
      lines.Add(windowDescriptions.Count == 0 ? "No window is shown." : $"Windows shown, from front to back: {string.Join("; ", windowDescriptions)}.");
      if(screenshots.IsAvailable && windowDescriptions.Count > 0) lines.Add($"Screenshot of the desktop: {screenshots.SaveWithRunningAnimations($"Timed out waiting until {description}")}");
      return string.Join(Environment.NewLine, lines);
   }

   static string Describe(ManagedWindow window) => $"{window.Window.Describe()}{(window.Window.IsActive ? ", active" : "")}{(window.IsOnScreen ? "" : ", minimized")}";
}
