using System.Reflection;
using Avalonia;
using Avalonia.Threading;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.Recorder;

// Plays the scenarios on real windows, with the real mouse and keyboard, and saves what the windows did in the folder RecordedOnWindows.
// It takes over the desktop, so it runs only on a CI machine, whose desktop nobody uses: .github/workflows/record-scenarios.yml. A hidden desktop won't do: there, no other window
// becomes active when the active one closes or hides, minimized windows go elsewhere, and the mouse and keyboard can't be used (observed 2026-12-31, Windows 11).

if(Environment.GetEnvironmentVariable("CI") != "true") throw new InvalidOperationException("This program takes over the mouse, the keyboard and the desktop. It runs only on a CI machine.");

AppBuilder.Configure<ScenarioApplication>().UsePlatformDetect().SetupWithoutStarting();

var folder = Directory.CreateDirectory(typeof(RealPerson).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(it => it.Key == "RecordingsFolder").Value!).FullName;
using var isDone = new CancellationTokenSource();
Dispatcher.UIThread.Post(() =>
{
   foreach(var scenario in WindowScenarios.All.Concat(PopupScenarios.All))
   {
      Console.WriteLine($"=== {scenario.Name}");
      using var watchdog = new Timer(_ => Environment.FailFast($"The scenario \"{scenario.Name}\" hangs."), null, TimeSpan.FromSeconds(30), Timeout.InfiniteTimeSpan);
      var recording = Play(scenario);
      Console.WriteLine(recording);
      File.WriteAllText(Path.Combine(folder, ScenarioRecording.GetFileName(scenario)), recording);
   }

   isDone.Cancel();
});
Dispatcher.UIThread.MainLoop(isDone.Token);

static string Play(DesktopScenario scenario)
{
   try
   {
      return scenario.Play(new RealPerson());
   }
#pragma warning disable CA1031 // The other scenarios are worth recording even if one fails. The recording shows the failure.
   catch(Exception failure)
#pragma warning restore CA1031
   {
      return $"FAILED: {failure}";
   }
}
