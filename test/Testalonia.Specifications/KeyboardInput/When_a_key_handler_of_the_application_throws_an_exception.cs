using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.KeyboardInput;

public class When_a_key_handler_of_the_application_throws_an_exception : DesktopSpecification
{
   readonly TextBox _textBox;
   readonly List<Key> _releasedKeys = [];

   public When_a_key_handler_of_the_application_throws_an_exception()
   {
      _textBox = ShowControl("Editor", () => new TextBox());
      Desktop.Run(() =>
      {
         _textBox.Focus();
         _textBox.AddHandler(InputElement.KeyUpEvent, (_, up) => _releasedKeys.Add(up.Key), RoutingStrategies.Tunnel);
      });
   }

   ///<summary>Adds a handler that throws an exception for <paramref name="key"/>, or for every key when it is null.</summary>
   void ThrowOn(RoutedEvent<KeyEventArgs> keyEvent, string message, Key? key = null) => Desktop.Run(() => _textBox.AddHandler(keyEvent, (_, keyEventArgs) =>
   {
      if(key is null || keyEventArgs.Key == key) throw new NotSupportedException(message);
   }, RoutingStrategies.Tunnel));

   static void MustNotBeHeldDown(PhysicalKey key) => Invoking(() => Keyboard.Release(key)).Must().Throw<InvalidOperationException>();

   public class when_a_key_is_pressed : When_a_key_handler_of_the_application_throws_an_exception
   {
      readonly NotSupportedException _exception;

      public when_a_key_is_pressed()
      {
         ThrowOn(InputElement.KeyDownEvent, "on the press");
         _exception = Invoking(() => Keyboard.Press(PhysicalKey.ControlLeft)).Must().Throw<NotSupportedException>().Which;
      }

      [XF] public void the_call_throws_that_exception() => _exception.Message.Must().Be("on the press");
      [XF] public void the_key_is_not_held_down_afterwards() => MustNotBeHeldDown(PhysicalKey.ControlLeft);
      [XF] public void the_application_receives_the_release_of_the_key() => _releasedKeys.Must().SequenceEqual([Key.LeftCtrl]);
   }

   public class when_a_key_is_pressed_and_another_one_when_it_is_released : When_a_key_handler_of_the_application_throws_an_exception
   {
      readonly AggregateException _exception;

      public when_a_key_is_pressed_and_another_one_when_it_is_released()
      {
         ThrowOn(InputElement.KeyDownEvent, "on the press");
         ThrowOn(InputElement.KeyUpEvent, "on the release");
         _exception = Invoking(() => Keyboard.Press(PhysicalKey.ControlLeft)).Must().Throw<AggregateException>().Which;
      }

      [XF] public void the_call_throws_both_in_the_order_in_which_the_application_threw_them() => _exception.InnerExceptions.Select(it => it.Message).Must().SequenceEqual(["on the press", "on the release"]);
      [XF] public void the_key_is_not_held_down_afterwards() => MustNotBeHeldDown(PhysicalKey.ControlLeft);
   }

   public class whenever_a_key_is_released_and_a_key_is_pressed_with_two_modifiers : When_a_key_handler_of_the_application_throws_an_exception
   {
      readonly AggregateException _exception;

      public whenever_a_key_is_released_and_a_key_is_pressed_with_two_modifiers()
      {
         ThrowOn(InputElement.KeyUpEvent, "on a release");
         _exception = Invoking(() => Keyboard.Press(PhysicalKey.A, KeyModifiers.Control | KeyModifiers.Shift)).Must().Throw<AggregateException>().Which;
      }

      [XF] public void the_call_throws_all_three_exceptions() => _exception.Flatten().InnerExceptions.Must().HaveCount(3);

      [XF] public void no_key_is_held_down_afterwards()
      {
         MustNotBeHeldDown(PhysicalKey.A);
         MustNotBeHeldDown(PhysicalKey.ControlLeft);
         MustNotBeHeldDown(PhysicalKey.ShiftLeft);
      }
   }

   public class when_a_key_is_pressed_with_two_modifiers : When_a_key_handler_of_the_application_throws_an_exception
   {
      public when_a_key_is_pressed_with_two_modifiers()
      {
         ThrowOn(InputElement.KeyDownEvent, "on the press", Key.A);
         Invoking(() => Keyboard.Press(PhysicalKey.A, KeyModifiers.Control | KeyModifiers.Shift)).Must().Throw<NotSupportedException>();
      }

      [XF] public void all_three_keys_are_released() => _releasedKeys.Must().Satisfy(it => it.ToHashSet().SetEquals([Key.A, Key.LeftCtrl, Key.LeftShift]));

      [XF] public void no_key_is_held_down_afterwards()
      {
         MustNotBeHeldDown(PhysicalKey.A);
         MustNotBeHeldDown(PhysicalKey.ControlLeft);
         MustNotBeHeldDown(PhysicalKey.ShiftLeft);
      }
   }

   public class when_a_capital_letter_is_typed : When_a_key_handler_of_the_application_throws_an_exception
   {
      public when_a_capital_letter_is_typed()
      {
         ThrowOn(InputElement.KeyDownEvent, "on the press", Key.A);
         Invoking(() => Keyboard.Type("A")).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_key_and_Shift_are_released() => _releasedKeys.Must().SequenceEqual([Key.A, Key.LeftShift]);

      [XF] public void no_key_is_held_down_afterwards()
      {
         MustNotBeHeldDown(PhysicalKey.A);
         MustNotBeHeldDown(PhysicalKey.ShiftLeft);
      }
   }

   public class when_the_specification_holds_a_key_down : When_a_key_handler_of_the_application_throws_an_exception
   {
      public when_the_specification_holds_a_key_down()
      {
         ThrowOn(InputElement.KeyDownEvent, "on the press");
         Invoking(() => Keyboard.HoldDown(PhysicalKey.ControlLeft)).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_key_remains_held_down_until_the_specification_releases_it()
      {
         _releasedKeys.Must().BeEmpty();
         Keyboard.Release(PhysicalKey.ControlLeft);
         _releasedKeys.Must().SequenceEqual([Key.LeftCtrl]);
      }
   }
}
