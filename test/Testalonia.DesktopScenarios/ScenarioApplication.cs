using Avalonia;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Testalonia.DesktopScenarios;

///<summary>The application in which the scenarios are played.</summary>
public class ScenarioApplication : Application
{
   public override void Initialize()
   {
      Styles.Add(new FluentTheme());
      RequestedThemeVariant = ThemeVariant.Light;
   }
}
