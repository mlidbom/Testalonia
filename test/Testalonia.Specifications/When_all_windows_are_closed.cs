using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications;

public class When_all_windows_are_closed : DesktopSpecification
{
   [XF] public void no_window_is_shown_and_none_is_active()
   {
      Show("One");
      Show("Two");
      Desktop.CloseAllWindows();
      (Desktop.Windows.Count, Desktop.ActiveWindow).Must().Be((0, (Window?)null));
   }

   [XF] public void keys_that_were_held_down_are_released()
   {
      Show("One");
      Keyboard.HoldDown(PhysicalKey.ControlLeft);
      Desktop.CloseAllWindows();
      Invoking(() => Keyboard.Release(PhysicalKey.ControlLeft)).Must().Throw<InvalidOperationException>();
   }

   [XF] public void it_throws_when_the_application_cancels_the_closing()
   {
      var window = Show("Stubborn");
      Desktop.Run(() => window.Closing += CancelClosing);
      Invoking(() => Desktop.CloseAllWindows()).Must().Throw<InvalidOperationException>().Which.Message.Must().Contain("Stubborn");
      Desktop.Run(() => window.Closing -= CancelClosing);

      static void CancelClosing(object? sender, WindowClosingEventArgs closing) => closing.Cancel = true;
   }
}
