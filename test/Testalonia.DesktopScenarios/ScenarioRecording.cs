namespace Testalonia.DesktopScenarios;

///<summary>What real windows did in a <see cref="DesktopScenario"/>, as the recorder saved it in the folder <c>RecordedOnWindows</c>.</summary>
public static class ScenarioRecording
{
   public static string GetFileName(DesktopScenario scenario) => $"{scenario.Name}.txt";
}
