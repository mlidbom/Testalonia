using Compze.Must;
using Testalonia.DesktopScenarios;
using Xunit;

namespace Testalonia.Specifications;

public class When_a_scenario_is_played_that_was_recorded_on_Windows : DesktopSpecification
{
   static readonly IReadOnlyList<DesktopScenario> All = [..WindowScenarios.All, ..PopupScenarios.All];

   public static TheoryData<string> Scenarios => [..All.Select(it => it.Name)];

   [Theory, MemberData(nameof(Scenarios))] public void the_same_happens_as_on_Windows(string scenario)
   {
      var played = All.Single(it => it.Name == scenario);
      var recorded = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "RecordedOnWindows", ScenarioRecording.GetFileName(played)));
      WithoutOpened(Desktop.Run(() => played.Play(new PersonAtDesktop(Desktop)))).Must().Be(WithoutOpened(recorded));
   }

   ///<summary>The one known difference: on Windows, a window is active before Avalonia raises its event <c>Opened</c>. On Avalonia's headless platform, it becomes active soon after it.</summary>
   static string WithoutOpened(string recording) => string.Join('\n', recording.Split('\n').Where(it => !it.EndsWith(" opened", StringComparison.Ordinal)));
}
