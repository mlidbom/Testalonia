namespace Testalonia.DesktopScenarios;

///<summary>A sequence of actions on windows. The resulting events and states of the windows are recorded: <see cref="ScenarioRecording"/>.</summary>
public sealed class DesktopScenario(string name, Action<ScenarioStage> play)
{
   ///<summary>The scenarios that are recorded on Windows. The specifications compare the behavior of Testalonia with these recordings.</summary>
   public static IReadOnlyList<DesktopScenario> All { get; } = [..WindowScenarios.All, ..PopupScenarios.All, ..HeldKeyScenarios.All];

   public string Name { get; } = name;

   ///<summary>Plays the scenario and closes its windows. Must be called on the UI thread.</summary>
   ///<returns>The recording, with one line for each action, event and state.</returns>
   public string Play(IPerson person)
   {
      var stage = new ScenarioStage(person);
      try
      {
         play(stage);
      }
      finally
      {
         stage.CloseWindows();
      }

      return stage.Recording;
   }

   public override string ToString() => Name;
}
