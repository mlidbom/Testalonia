namespace Testalonia.DesktopScenarios;

///<summary>Something that happens to windows, in steps. What the windows then do is written down in a <see cref="ScenarioRecording"/>.</summary>
public sealed class DesktopScenario(string name, Action<ScenarioStage> play)
{
   ///<summary>Those that are recorded on Windows, and compared with what Testalonia does.</summary>
   public static IReadOnlyList<DesktopScenario> All { get; } = [..WindowScenarios.All, ..PopupScenarios.All, ..HeldKeyScenarios.All];

   public string Name { get; } = name;

   ///<summary>Plays the scenario on the UI thread, and closes its windows.</summary>
   ///<returns>What happened, a line for each thing.</returns>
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
