namespace Testalonia.DesktopScenarios;

///<summary>The recording of a <see cref="DesktopScenario"/> on real windows, which the recorder saves in the folder <c>RecordedOnWindows</c>.</summary>
public static class ScenarioRecording
{
   public static string GetFileName(DesktopScenario scenario) => $"{scenario.Name}.txt";
}
