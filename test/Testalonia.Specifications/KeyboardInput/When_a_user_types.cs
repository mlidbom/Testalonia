using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.KeyboardInput;

public class When_a_user_types : DesktopSpecification
{
   readonly Window _window;
   readonly TextBox _textBox;
   readonly List<string> _keyEvents = [];

   public When_a_user_types()
   {
      _textBox = ShowControl("Editor", () => new TextBox { AcceptsReturn = true });
      _window = Read(() => (Window)TopLevel.GetTopLevel(_textBox)!);
      Desktop.Run(() =>
      {
         _textBox.AddHandler(InputElement.KeyDownEvent, (_, down) => _keyEvents.Add($"{down.Key} down, {down.KeyModifiers}"), RoutingStrategies.Tunnel);
         _textBox.AddHandler(InputElement.KeyUpEvent, (_, up) => _keyEvents.Add($"{up.Key} up, {up.KeyModifiers}"), RoutingStrategies.Tunnel);
      });
      Mouse.Click(_textBox);
   }

   string? Text => Read(() => _textBox.Text);

   [XF] public void letters_digits_and_symbols_are_typed()
   {
      Keyboard.Type("Hello, World! 42 + {x_1}?");
      Text.Must().Be("Hello, World! 42 + {x_1}?");
   }

   [XF] public void a_line_break_is_typed_with_Enter()
   {
      Keyboard.Type("a\r\nb");
      Text!.ReplaceLineEndings("|").Must().Be("a|b");
      _keyEvents.Must().Contain("Return down, None");
   }

   [XF] public void characters_that_the_keyboard_does_not_have_are_entered_without_a_key()
   {
      Keyboard.Type("要する å");
      Text.Must().Be("要する å");
   }

   [XF] public void a_capital_letter_is_typed_with_Shift()
   {
      Keyboard.Type("A");
      _keyEvents.Must().SequenceEqual(["LeftShift down, Shift", "A down, Shift", "A up, Shift", "LeftShift up, None"]);
   }

   [XF] public void pressing_a_key_types_its_character()
   {
      Keyboard.Press(PhysicalKey.A);
      Keyboard.Press(PhysicalKey.Digit1, KeyModifiers.Shift);
      Text.Must().Be("a!");
   }

   [XF] public void a_shortcut_types_nothing_and_does_what_it_is_for()
   {
      Keyboard.Type("one two");
      Keyboard.Press(PhysicalKey.A, KeyModifiers.Control);
      Read(() => _textBox.SelectedText).Must().Be("one two");
      Text.Must().Be("one two");
   }

   [XF] public void a_key_that_the_application_handles_types_nothing()
   {
      Desktop.Run(() => _window.KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.B), Command = new Command(() => {}) }));
      Keyboard.Type("abc");
      Text.Must().Be("ac");
   }

   [XF] public void a_key_that_the_application_handles_by_forwarding_it_to_another_control_types_nothing()
   {
      ForwardKeyPresses(onForwarded: (keyDown, _) => keyDown.Handled = true);
      Keyboard.Press(PhysicalKey.A);
      (Text ?? "").Must().Be("");
   }

   [XF] public void a_key_that_only_the_control_to_which_the_application_forwards_it_handles_types_its_character()
   {
      ForwardKeyPresses(onForwarded: (_, forwardedKeyDown) => forwardedKeyDown.Handled = true);
      Keyboard.Press(PhysicalKey.A);
      Text.Must().Be("a");
   }

   ///<summary>Adds a key handler to the text box that raises a key press of its own on another control.</summary>
   void ForwardKeyPresses(Action<KeyEventArgs, KeyEventArgs> onForwarded) => Desktop.Run(() => _textBox.AddHandler(InputElement.KeyDownEvent, (_, keyDown) =>
   {
      var forwardedKeyDown = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = keyDown.Key };
      new Button().RaiseEvent(forwardedKeyDown);
      onForwarded(keyDown, forwardedKeyDown);
   }, RoutingStrategies.Tunnel));

   [XF] public void a_key_that_is_held_down_can_be_released()
   {
      Keyboard.HoldDown(PhysicalKey.ShiftLeft);
      Keyboard.Press(PhysicalKey.B);
      Keyboard.Release(PhysicalKey.ShiftLeft);
      Keyboard.Press(PhysicalKey.B);
      Text.Must().Be("Bb");
   }

   [XF] public void releasing_a_key_that_is_not_held_down_throws() => Invoking(() => Keyboard.Release(PhysicalKey.A)).Must().Throw<InvalidOperationException>();

   public class with_another_window_active : When_a_user_types
   {
      readonly TextBox _otherTextBox;

      public with_another_window_active()
      {
         _otherTextBox = ShowControl("Other", () => new TextBox(), new PixelPoint(800, 0));
         Mouse.Click(_otherTextBox);
         Keyboard.Type("there");
      }

      [XF] public void the_text_goes_to_that_window() => (Text ?? "", Read(() => _otherTextBox.Text)).Must().Be(("", "there"));

      [XF] public void it_goes_to_the_first_again_when_the_other_closes()
      {
         Desktop.GetFrame((Window)Read(() => TopLevel.GetTopLevel(_otherTextBox))!).ClickCloseButton();
         Keyboard.Type("here");
         Text.Must().Be("here");
      }
   }

   public class with_no_window_active : When_a_user_types
   {
      public with_no_window_active() => Desktop.GetFrame(_window).ClickMinimizeButton();

      [XF] public void it_throws() => Invoking(() => Keyboard.Type("a")).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("Keyboard input is not possible: no window is active.");
   }

   public class with_no_window_active_and_Ctrl_held_down : When_a_user_types
   {
      public with_no_window_active_and_Ctrl_held_down()
      {
         Keyboard.HoldDown(PhysicalKey.ControlLeft);
         Desktop.GetFrame(_window).ClickMinimizeButton();
      }

      [XF] public void Ctrl_remains_held_down_after_a_press_of_Ctrl_that_was_impossible()
      {
         Invoking(() => Keyboard.Press(PhysicalKey.ControlLeft)).Must().Throw<ImpossibleUserActionException>();
         Keyboard.Release(PhysicalKey.ControlLeft);
      }
   }

   sealed class Command(Action execute) : ICommand
   {
      public event EventHandler? CanExecuteChanged { add {} remove {} }
      public bool CanExecute(object? parameter) => true;
      public void Execute(object? parameter) => execute();
   }
}
