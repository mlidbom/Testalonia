using Compze.Must;
using Testalonia.DesktopScenarios;
using Xunit;

namespace Testalonia.Specifications;

public class When_a_scenario_is_played_that_was_recorded_on_Windows : DesktopSpecification
{
   public static TheoryData<string> Scenarios => [..DesktopScenario.All.Select(it => it.Name)];

   [Theory, MemberData(nameof(Scenarios))] public void the_same_happens_as_on_Windows(string scenarioName)
   {
      var scenario = DesktopScenario.All.Single(it => it.Name == scenarioName);
      var recording = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "RecordedOnWindows", ScenarioRecording.GetFileName(scenario)));
      RemoveOpenedEvents(Desktop.Run(() => scenario.Play(new TestaloniaDesktopUser(Desktop)))).Must().Be(RemoveOpenedEvents(recording));
   }

   ///<summary>Removes the events that differ: on Windows, a window is active before Avalonia raises its event <c>Opened</c>. On Avalonia's headless platform, the window becomes active after that event.</summary>
   static string RemoveOpenedEvents(string recording) => string.Join('\n', recording.Split('\n').Where(it => !it.EndsWith(" opened", StringComparison.Ordinal)));
}
