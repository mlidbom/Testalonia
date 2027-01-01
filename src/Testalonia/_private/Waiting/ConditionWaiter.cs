using System.Diagnostics;
using System.Globalization;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Pictures;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Waiting;

///<summary>Waits until a condition is true while the application runs. After the timeout, throws an exception that describes the state of the desktop.</summary>
sealed class ConditionWaiter(UiThread uiThread, WindowManager windows, DesktopPictures pictures)
{
   static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
   static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(5);

   public void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout, Func<string>? getDetails) => uiThread.RunWait(() =>
   {
      var maxWait = timeout ?? DefaultTimeout;
      var waited = Stopwatch.StartNew();
      while(true)
      {
         uiThread.Settle();
         if(condition()) return;
         if(waited.Elapsed > maxWait) throw new TimeoutException(DescribeTimeout(description, maxWait, getDetails));
         uiThread.Pump(PollingInterval);
      }
   });

   string DescribeTimeout(string description, TimeSpan timeout, Func<string>? getDetails)
   {
      var shown = windows.ShownFromFront.Select(Describe).ToList();
      List<string> lines = [$"Timed out after {timeout.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)} seconds waiting until {description}."];
      if(getDetails is not null) lines.Add(getDetails());
      lines.Add(shown.Count == 0 ? "No window is shown." : $"Windows shown, from front to back: {string.Join("; ", shown)}.");
      if(pictures.IsAvailable && shown.Count > 0) lines.Add($"Picture of the desktop: {pictures.Save($"Timed out waiting until {description}")}");
      return string.Join(Environment.NewLine, lines);
   }

   static string Describe(ManagedWindow window) => $"{window.Window.Describe()}{(window.Window.IsActive ? ", active" : "")}{(window.IsOnScreen ? "" : ", minimized")}";
}
