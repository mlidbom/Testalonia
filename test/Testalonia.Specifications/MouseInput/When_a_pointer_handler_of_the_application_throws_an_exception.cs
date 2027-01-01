using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_a_pointer_handler_of_the_application_throws_an_exception : ButtonsSpecification
{
   int _releases;

   public When_a_pointer_handler_of_the_application_throws_an_exception() => Desktop.Run(() => Panel.AddHandler(InputElement.PointerReleasedEvent, (_, _) => _releases++, RoutingStrategies.Tunnel));

   void ThrowOn<TPointerEventArgs>(RoutedEvent<TPointerEventArgs> pointerEvent, string message, Func<TPointerEventArgs, bool>? condition = null) where TPointerEventArgs : PointerEventArgs =>
      Desktop.Run(() => SaveButton.AddHandler(pointerEvent, (_, pointerEventArgs) =>
      {
         if(condition?.Invoke(pointerEventArgs) ?? true) throw new NotSupportedException(message);
      }, RoutingStrategies.Tunnel));

   static void NoMouseButtonMustBeHeldDown() => Invoking(Mouse.Release).Must().Throw<InvalidOperationException>();

   public class on_the_press_of_a_click : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      readonly NotSupportedException _exception;

      public on_the_press_of_a_click()
      {
         ThrowOn(InputElement.PointerPressedEvent, "on the press");
         _exception = Invoking(() => Mouse.Click(SaveButton)).Must().Throw<NotSupportedException>().Which;
      }

      [XF] public void the_call_throws_that_exception() => _exception.Message.Must().Be("on the press");
      [XF] public void the_mouse_button_is_not_held_down_afterwards() => NoMouseButtonMustBeHeldDown();
      [XF] public void the_application_receives_the_release() => _releases.Must().Be(1);

      [XF] public void another_control_can_be_clicked_afterwards()
      {
         var clicks = 0;
         Desktop.Run(() => OtherButton.Click += (_, _) => clicks++);
         Mouse.Click(OtherButton);
         clicks.Must().Be(1);
      }
   }

   public class on_the_press_of_a_click_and_another_one_on_its_release : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      readonly AggregateException _exception;

      public on_the_press_of_a_click_and_another_one_on_its_release()
      {
         ThrowOn(InputElement.PointerPressedEvent, "on the press");
         Desktop.Run(() => Panel.AddHandler(InputElement.PointerReleasedEvent, (_, _) => throw new NotSupportedException("on the release"), RoutingStrategies.Tunnel));
         _exception = Invoking(() => Mouse.Click(SaveButton)).Must().Throw<AggregateException>().Which;
      }

      [XF] public void the_call_throws_both_in_the_order_in_which_the_application_threw_them() => _exception.InnerExceptions.Select(it => it.Message).Must().SequenceEqual(["on the press", "on the release"]);
      [XF] public void the_mouse_button_is_not_held_down_afterwards() => NoMouseButtonMustBeHeldDown();
   }

   public class on_the_second_press_of_a_double_click : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      public on_the_second_press_of_a_double_click()
      {
         ThrowOn(InputElement.PointerPressedEvent, "on the second press", pressed => pressed.ClickCount == 2);
         Invoking(() => Mouse.DoubleClick(SaveButton)).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_mouse_button_is_not_held_down_afterwards() => NoMouseButtonMustBeHeldDown();
      [XF] public void the_application_receives_both_releases() => _releases.Must().Be(2);
   }

   public class during_a_drag_to_a_control : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      public during_a_drag_to_a_control()
      {
         ThrowOn(InputElement.PointerMovedEvent, "during the drag", moved => moved.Properties.IsLeftButtonPressed);
         Invoking(() => Mouse.Drag(SaveButton, OtherButton)).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_mouse_button_is_not_held_down_afterwards() => NoMouseButtonMustBeHeldDown();
      [XF] public void the_application_receives_the_release() => _releases.Must().Be(1);
   }

   public class during_a_drag_by_an_offset : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      public during_a_drag_by_an_offset()
      {
         ThrowOn(InputElement.PointerMovedEvent, "during the drag", moved => moved.Properties.IsLeftButtonPressed);
         Invoking(() => Mouse.Drag(SaveButton, new Vector(20, 0))).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_mouse_button_is_not_held_down_afterwards() => NoMouseButtonMustBeHeldDown();
      [XF] public void the_application_receives_the_release() => _releases.Must().Be(1);
   }

   public class when_the_specification_holds_a_mouse_button_down : When_a_pointer_handler_of_the_application_throws_an_exception
   {
      public when_the_specification_holds_a_mouse_button_down()
      {
         ThrowOn(InputElement.PointerPressedEvent, "on the press");
         Invoking(() => Mouse.HoldDown(SaveButton)).Must().Throw<NotSupportedException>();
      }

      [XF] public void the_mouse_button_remains_held_down_until_the_specification_releases_it()
      {
         _releases.Must().Be(0);
         Mouse.Release();
         _releases.Must().Be(1);
      }
   }
}
