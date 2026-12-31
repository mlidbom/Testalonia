using Avalonia;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Testalonia.DesktopScenarios;

///<summary>The application that the scenarios are played in.</summary>
public class ScenarioApplication : Application
{
   public override void Initialize()
   {
      Styles.Add(new FluentTheme());
      RequestedThemeVariant = ThemeVariant.Light;
   }
}
