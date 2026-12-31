using System.Diagnostics;
using System.Globalization;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Pictures;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Waiting;

///<summary>Waits until a condition is true while the application runs, and after a timeout, tells what is on the desktop.</summary>
sealed class ConditionWaiter(UiThread uiThread, WindowManager windows, DesktopPictures pictures)
{
   static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
   static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(5);

   ///<param name="condition">Runs on the UI thread, many times.</param>
   ///<param name="description">What is waited for, as the end of "Waited in vain until …".</param>
   ///<param name="timeout"><see cref="DefaultTimeout"/> when null.</param>
   ///<param name="getDetails">Returns what else to tell after the timeout.</param>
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
      var inVain = $"Waited in vain until {description}";
      var shown = windows.ShownFromFront.Select(Describe).ToList();
      List<string> lines = [$"{inVain}, for {timeout.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)} seconds."];
      if(getDetails is not null) lines.Add(getDetails());
      lines.Add(shown.Count == 0 ? "No window is shown." : $"Shown, from the front: {string.Join("; ", shown)}.");
      if(pictures.IsAvailable && shown.Count > 0) lines.Add($"A picture of the desktop: {pictures.Save(inVain)}");
      return string.Join(Environment.NewLine, lines);
   }

   static string Describe(ManagedWindow window) => $"{window.Window.Describe()}{(window.Window.IsActive ? ", active" : "")}{(window.IsOnScreen ? "" : ", minimized")}";
}
