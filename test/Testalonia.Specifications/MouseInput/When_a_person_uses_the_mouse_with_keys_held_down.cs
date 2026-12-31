using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_a_person_uses_the_mouse_with_keys_held_down : ButtonsSpecification
{
   readonly List<string> _events = [];

   public When_a_person_uses_the_mouse_with_keys_held_down() => Desktop.Run(() => RecordEventsOf(Window));

   void RecordEventsOf(Window window)
   {
      window.AddHandler(InputElement.KeyDownEvent, (_, key) => _events.Add($"{key.Key} down"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.KeyUpEvent, (_, key) => _events.Add($"{key.Key} up"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerPressedEvent, (_, pressed) => _events.Add($"{pressed.Properties.PointerUpdateKind} with {pressed.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerReleasedEvent, (_, released) => _events.Add($"{released.Properties.PointerUpdateKind} with {released.KeyModifiers}"), RoutingStrategies.Tunnel);
      window.AddHandler(InputElement.PointerWheelChangedEvent, (_, turned) => _events.Add($"wheel {turned.Delta.Y} with {turned.KeyModifiers}"), RoutingStrategies.Tunnel);
   }

   [XF] public void a_click_comes_between_the_press_and_the_release_of_the_key()
   {
      Mouse.Click(Save, modifiers: KeyModifiers.Control);
      _events.Must().SequenceEqual(["LeftCtrl down", "LeftButtonPressed with Control", "LeftButtonReleased with Control", "LeftCtrl up"]);
   }

   [XF] public void several_keys_can_be_held_down()
   {
      Mouse.Click(Save, modifiers: KeyModifiers.Control | KeyModifiers.Shift);
      _events.Must().SequenceEqual(["LeftCtrl down", "LeftShift down", "LeftButtonPressed with Control, Shift", "LeftButtonReleased with Control, Shift", "LeftShift up", "LeftCtrl up"]);
   }

   [XF] public void a_click_with_the_right_button_has_them_too()
   {
      Mouse.RightClick(Save, modifiers: KeyModifiers.Shift);
      _events.Must().SequenceEqual(["LeftShift down", "RightButtonPressed with Shift", "RightButtonReleased with Shift", "LeftShift up"]);
   }

   [XF] public void both_clicks_of_a_double_click_have_them()
   {
      Mouse.DoubleClick(Save, modifiers: KeyModifiers.Control);
      _events.Count(it => it == "LeftButtonPressed with Control").Must().Be(2);
      LastPress!.ClickCount.Must().Be(2);
   }

   [XF] public void a_drag_to_a_control_has_them_until_its_end()
   {
      Mouse.Drag(Save, Other, KeyModifiers.Alt);
      _events.Must().SequenceEqual(["LeftAlt down", "LeftButtonPressed with Alt", "LeftButtonReleased with Alt", "LeftAlt up"]);
   }

   [XF] public void a_drag_by_an_offset_has_them_until_its_end()
   {
      Mouse.Drag(Save, new Vector(10, 10), KeyModifiers.Control);
      _events.Must().SequenceEqual(["LeftCtrl down", "LeftButtonPressed with Control", "LeftButtonReleased with Control", "LeftCtrl up"]);
   }

   [XF] public void the_wheel_has_them_both_ways()
   {
      Mouse.ScrollDown(Save, notches: 2, KeyModifiers.Control);
      Mouse.ScrollUp(Save, modifiers: KeyModifiers.Control);
      _events.Must().SequenceEqual(["LeftCtrl down", "wheel -1 with Control", "wheel -1 with Control", "LeftCtrl up", "LeftCtrl down", "wheel 1 with Control", "LeftCtrl up"]);
   }

   [XF] public void a_key_that_was_held_down_before_stays_so()
   {
      Keyboard.HoldDown(PhysicalKey.ControlRight);
      Mouse.Click(Save, modifiers: KeyModifiers.Control);
      Mouse.Click(Save);
      Keyboard.Release(PhysicalKey.ControlRight);
      _events.Must().Satisfy(it => it.First() == "RightCtrl down" && it.Last() == "RightCtrl up" && !it.Any(IsOfLeftCtrl));
      LastPress!.KeyModifiers.Must().Be(KeyModifiers.Control);

      static bool IsOfLeftCtrl(string line) => line.StartsWith("LeftCtrl", StringComparison.Ordinal);
   }

   [XF] public void they_are_released_also_when_the_click_is_impossible()
   {
      Desktop.Run(() => Save.IsEnabled = false);
      Invoking(() => Mouse.Click(Save, modifiers: KeyModifiers.Control)).Must().Throw<ImpossibleUserActionException>();
      Mouse.Click(Other);
      _events.Must().SequenceEqual(["LeftCtrl down", "LeftCtrl up", "LeftButtonPressed with None", "LeftButtonReleased with None"]);
   }

   public class while_another_window_is_active : When_a_person_uses_the_mouse_with_keys_held_down
   {
      public while_another_window_is_active()
      {
         var beside = Show("Beside", position: new PixelPoint(800, 0));
         Desktop.Run(() => beside.KeyDown += (_, key) => _events.Add($"{key.Key} down in Beside"));
      }

      [XF] public void the_active_window_is_told_of_the_press_and_the_clicked_one_of_the_release()
      {
         Mouse.Click(Save, modifiers: KeyModifiers.Control);
         _events.Must().SequenceEqual(["LeftCtrl down in Beside", "LeftButtonPressed with Control", "LeftButtonReleased with Control", "LeftCtrl up"]);
      }
   }

   public class while_no_window_is_active : When_a_person_uses_the_mouse_with_keys_held_down
   {
      readonly Button _button = Read(() => new Button { Content = "Save", Width = 100, Height = 40 });

      public while_no_window_is_active()
      {
         Desktop.CloseAllWindows();
         Desktop.Run(() =>
         {
            var window = new Window { Title = "Not activated", ShowActivated = false, Content = _button };
            RecordEventsOf(window);
            window.Show();
         });
         Desktop.ActiveWindow.Must().BeNull();
         _events.Clear();
      }

      [XF] public void no_window_is_told_of_the_press_and_the_clicked_one_is_told_of_the_release()
      {
         Mouse.Click(_button, modifiers: KeyModifiers.Control);
         _events.Must().SequenceEqual(["LeftButtonPressed with Control", "LeftButtonReleased with Control", "LeftCtrl up"]);
      }
   }
}
