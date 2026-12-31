using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.MouseInput;

public class When_a_person_moves_the_mouse : ButtonsSpecification
{
   public class to_a_button : When_a_person_moves_the_mouse
   {
      public to_a_button() => Mouse.MoveTo(Save);

      [XF] public void the_mouse_is_over_it() => Read(() => Save.IsPointerOver).Must().BeTrue();

      public class and_then_to_another : to_a_button
      {
         public and_then_to_another() => Mouse.MoveTo(Other);

         [XF] public void the_mouse_is_no_longer_over_the_first() => Read(() => Save.IsPointerOver).Must().BeFalse();
         [XF] public void the_mouse_is_over_the_other() => Read(() => Other.IsPointerOver).Must().BeTrue();
      }

      public class and_then_by_an_offset : to_a_button
      {
         public and_then_by_an_offset() => Mouse.MoveBy(new Vector(0, 40));

         [XF] public void the_mouse_is_over_what_is_there() => Read(() => Other.IsPointerOver).Must().BeTrue();
      }

      public class and_then_to_another_window : to_a_button
      {
         readonly Button _inOtherWindow;

         public and_then_to_another_window()
         {
            _inOtherWindow = ShowControl("Beside", () => new Button { Content = "Beside" }, new PixelPoint(800, 0));
            Mouse.MoveTo(_inOtherWindow);
         }

         [XF] public void the_mouse_is_no_longer_over_the_first() => Read(() => Save.IsPointerOver).Must().BeFalse();
         [XF] public void the_mouse_is_over_the_other() => Read(() => _inOtherWindow.IsPointerOver).Must().BeTrue();
      }
   }

   public class to_a_disabled_button : When_a_person_moves_the_mouse
   {
      [XF] public void it_is_allowed()
      {
         Desktop.Run(() => Save.IsEnabled = false);
         Mouse.MoveTo(Save);
      }
   }

   public class and_rests_it_on_a_button_with_a_tooltip : When_a_person_moves_the_mouse
   {
      public and_rests_it_on_a_button_with_a_tooltip()
      {
         Desktop.Run(() => ToolTip.SetTip(Save, "Saves the document"));
         Mouse.RestOn(Save);
      }

      [XF] public void the_tooltip_opens_after_its_normal_delay() => Read(() => ToolTip.GetIsOpen(Save)).Must().BeTrue();

      [XF] public void the_button_can_still_be_clicked()
      {
         Mouse.Click(Save);
         Clicks.Must().Be(1);
      }
   }

   public class and_turns_the_wheel : When_a_person_moves_the_mouse
   {
      readonly ScrollViewer _scrollViewer;

      public and_turns_the_wheel()
      {
         _scrollViewer = Read(() => new ScrollViewer());
         Desktop.Run(() =>
         {
            Window.Content = null;
            Panel.Margin = new Thickness(0, 0, 0, 2000);
            _scrollViewer.Content = Panel;
            Window.Content = _scrollViewer;
         });
         Mouse.ScrollDown(_scrollViewer, notches: 3);
      }

      double Offset => Read(() => _scrollViewer.Offset.Y);

      [XF] public void what_is_below_comes_into_sight() => Offset.Must().BeGreaterThan(0);

      [XF] public void turning_it_back_brings_back_what_is_above()
      {
         Mouse.ScrollUp(_scrollViewer, notches: 3);
         Offset.Must().Be(0.0);
      }
   }
}
