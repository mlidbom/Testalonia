using System.Reflection;
using Avalonia;
using Avalonia.Threading;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.Recorder;

// Plays the scenarios on real windows, with the real mouse and keyboard, and saves the recordings in the folder RecordedOnWindows.
// The program controls the mouse and the keyboard, so it runs only on a CI machine, which has no interactive user: .github/workflows/record-scenarios.yml.
// It cannot run on a hidden desktop. There, no other window becomes active when the active one is closed or hidden, minimized windows have another position,
// and mouse and keyboard input is not possible (observed 2026-12-31, Windows 11).

if(Environment.GetEnvironmentVariable("CI") != "true") throw new InvalidOperationException("This program controls the mouse and the keyboard, and runs only on a CI machine.");

AppBuilder.Configure<ScenarioApplication>().UsePlatformDetect().SetupWithoutStarting();

var folder = Directory.CreateDirectory(typeof(RealDesktopUser).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(it => it.Key == "RecordingsFolder").Value!).FullName;
foreach(var previousRecording in Directory.EnumerateFiles(folder, "*.txt")) File.Delete(previousRecording); // Otherwise, the recordings of renamed and removed scenarios would remain.
using var mainLoopCancellation = new CancellationTokenSource();
Dispatcher.UIThread.Post(() =>
{
   foreach(var scenario in DesktopScenario.All)
   {
      Console.WriteLine($"=== {scenario.Name}");
      using var watchdog = new Timer(_ => Environment.FailFast($"The scenario \"{scenario.Name}\" hangs."), null, TimeSpan.FromSeconds(30), Timeout.InfiniteTimeSpan);
      var recording = Play(scenario);
      Console.WriteLine(recording);
      File.WriteAllText(Path.Combine(folder, ScenarioRecording.GetFileName(scenario)), recording);
   }

   mainLoopCancellation.Cancel();
});
Dispatcher.UIThread.MainLoop(mainLoopCancellation.Token);

static string Play(DesktopScenario scenario)
{
   try
   {
      return scenario.Play(new RealDesktopUser());
   }
#pragma warning disable CA1031 // The other scenarios are recorded even if one fails. The recording of the failed one contains the exception.
   catch(Exception exception)
#pragma warning restore CA1031
   {
      return $"FAILED: {exception}";
   }
}
