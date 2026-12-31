using Avalonia.Controls;
using Avalonia.VisualTree;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications;

public class When_popups_are_open : DesktopSpecification
{
   readonly Window _window;

   public When_popups_are_open()
   {
      _window = Show("A window", () => new Button { Content = "Save" });
      Desktop.Run(() => ToolTip.SetTip((Button)_window.Content!, "Saves the document"));
      Mouse.RestOn(Read(() => (Button)_window.Content!));
   }

   [XF] public void they_are_on_the_screen_in_front_of_their_window() =>
      (Desktop.TopLevels.Count, IsWindowAtBack: ReferenceEquals(Desktop.TopLevels[^1], _window)).Must().Be((2, true));

   [XF] public void what_is_in_them_is_found_there() =>
      Read(() => Desktop.TopLevels.SelectMany(it => it.GetVisualDescendants().OfType<ToolTip>()).Single().Content).Must().Be("Saves the document");

   [XF] public void a_minimized_window_is_not_on_the_screen()
   {
      Desktop.GetFrame(_window).ClickMinimizeButton();
      Desktop.TopLevels.Must().BeEmpty();
   }
}
