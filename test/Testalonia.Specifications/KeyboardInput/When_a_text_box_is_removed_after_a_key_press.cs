using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.KeyboardInput;

public class When_a_text_box_is_removed_after_a_key_press : DesktopSpecification
{
   readonly Window _window;
   readonly WeakReference _textBox;

   public When_a_text_box_is_removed_after_a_key_press()
   {
      _window = Show("Editor", () => new TextBox());
      Desktop.Run(() => TextBox.Focus());
      _textBox = new WeakReference(Read(() => TextBox));
   }

   TextBox TextBox => (TextBox)_window.Content!;

   void RemoveTextBox() => Desktop.Run(() => _window.Content = null);

   public class that_the_user_made : When_a_text_box_is_removed_after_a_key_press
   {
      public that_the_user_made()
      {
         Keyboard.Press(PhysicalKey.A);
         RemoveTextBox();
      }

      [XF] public void it_is_garbage_collected() => WaitUntilGarbageCollected(_textBox, "the text box");
   }

   public class that_made_the_application_throw_an_exception : When_a_text_box_is_removed_after_a_key_press
   {
      public that_made_the_application_throw_an_exception()
      {
         Desktop.Run(() => TextBox.AddHandler(InputElement.KeyDownEvent, (_, _) => throw new NotSupportedException("from the application"), RoutingStrategies.Tunnel));
         Invoking(() => Keyboard.Press(PhysicalKey.A)).Must().Throw<NotSupportedException>();
         RemoveTextBox();
      }

      [XF] public void it_is_garbage_collected() => WaitUntilGarbageCollected(_textBox, "the text box");
   }

   public class that_the_specification_made_without_Testalonia : When_a_text_box_is_removed_after_a_key_press
   {
      public that_the_specification_made_without_Testalonia()
      {
         Desktop.Run(() => _window.KeyPressQwerty(PhysicalKey.A, RawInputModifiers.None));
         RemoveTextBox();
      }

      [XF] public void it_is_garbage_collected() => WaitUntilGarbageCollected(_textBox, "the text box");
   }
}
