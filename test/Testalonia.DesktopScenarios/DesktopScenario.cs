namespace Testalonia.DesktopScenarios;

///<summary>A sequence of actions on windows. The resulting events and states of the windows are recorded: <see cref="ScenarioRecording"/>.</summary>
public sealed class DesktopScenario(string name, Action<ScenarioContext> play)
{
   ///<summary>The scenarios that are recorded on Windows. The specifications compare the behavior of Testalonia with these recordings.</summary>
   public static IReadOnlyList<DesktopScenario> All { get; } = [..WindowScenarios.All, ..ScreenEdgeScenarios.All, ..PopupScenarios.All, ..LightDismissScenarios.All, ..HeldKeyScenarios.All, ..ScrollingScenarios.All, ..TransparencyScenarios.All];

   public string Name { get; } = name;

   ///<summary>Plays the scenario and closes its windows. Must be called on the UI thread.</summary>
   ///<returns>The recording, with one line for each action, event and state.</returns>
   public string Play(IDesktopUser user)
   {
      var context = new ScenarioContext(user);
      try
      {
         play(context);
      }
      finally
      {
         context.CloseWindows();
      }

      return context.Recording;
   }

   public override string ToString() => Name;
}
