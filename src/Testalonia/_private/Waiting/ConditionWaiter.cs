using System.Diagnostics;
using System.Globalization;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Screenshots;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Waiting;

///<summary>Waits until a condition is true while the application runs. After the timeout, throws an exception that describes the state of the desktop.</summary>
sealed class ConditionWaiter(UiThread uiThread, WindowManager windows, DesktopScreenshots screenshots)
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
         if(condition()) return;
         if(stopwatch.Elapsed > effectiveTimeout) throw new TimeoutException(DescribeTimeout(description, effectiveTimeout, getDetails));
         uiThread.Pump(PollingInterval);
      }
   });

   string DescribeTimeout(string description, TimeSpan timeout, Func<string>? getDetails)
   {
      var windowDescriptions = windows.ShownWindowsFrontToBack.Select(Describe).ToList();
      List<string> lines = [$"Timed out after {timeout.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)} seconds waiting until {description}."];
      if(getDetails is not null) lines.Add(getDetails());
      lines.Add(windowDescriptions.Count == 0 ? "No window is shown." : $"Windows shown, from front to back: {string.Join("; ", windowDescriptions)}.");
      if(screenshots.IsAvailable && windowDescriptions.Count > 0) lines.Add($"Screenshot of the desktop: {screenshots.Save($"Timed out waiting until {description}")}");
      return string.Join(Environment.NewLine, lines);
   }

   static string Describe(ManagedWindow window) => $"{window.Window.Describe()}{(window.Window.IsActive ? ", active" : "")}{(window.IsOnScreen ? "" : ", minimized")}";
}
