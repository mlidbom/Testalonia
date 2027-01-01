using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_a_user_moves_the_mouse : ButtonsSpecification
{
   public class to_a_button : When_a_user_moves_the_mouse
   {
      public to_a_button() => Mouse.MoveTo(SaveButton);

      [XF] public void the_mouse_is_over_it() => Read(() => SaveButton.IsPointerOver).Must().BeTrue();

      public class and_then_to_another : to_a_button
      {
         public and_then_to_another() => Mouse.MoveTo(OtherButton);

         [XF] public void the_mouse_is_no_longer_over_the_first() => Read(() => SaveButton.IsPointerOver).Must().BeFalse();
         [XF] public void the_mouse_is_over_the_other() => Read(() => OtherButton.IsPointerOver).Must().BeTrue();
      }

      public class and_then_by_an_offset : to_a_button
      {
         public and_then_by_an_offset() => Mouse.MoveBy(new Vector(0, 40));

         [XF] public void the_mouse_is_over_what_is_there() => Read(() => OtherButton.IsPointerOver).Must().BeTrue();
      }

      public class and_then_to_another_window : to_a_button
      {
         readonly Button _buttonInOtherWindow;

         public and_then_to_another_window()
         {
            _buttonInOtherWindow = ShowControl("Beside", () => new Button { Content = "Beside" }, new PixelPoint(800, 0));
            Mouse.MoveTo(_buttonInOtherWindow);
         }

         [XF] public void the_mouse_is_no_longer_over_the_first() => Read(() => SaveButton.IsPointerOver).Must().BeFalse();
         [XF] public void the_mouse_is_over_the_other() => Read(() => _buttonInOtherWindow.IsPointerOver).Must().BeTrue();
      }
   }

   public class to_a_disabled_button : When_a_user_moves_the_mouse
   {
      [XF] public void it_is_allowed()
      {
         Desktop.Run(() => SaveButton.IsEnabled = false);
         Mouse.MoveTo(SaveButton);
      }
   }

   public class and_hovers_over_a_button_with_a_tooltip : When_a_user_moves_the_mouse
   {
      public and_hovers_over_a_button_with_a_tooltip()
      {
         Desktop.Run(() => ToolTip.SetTip(SaveButton, "Saves the document"));
         Mouse.Hover(SaveButton);
      }

      [XF] public void the_tooltip_opens_after_its_normal_delay() => Read(() => ToolTip.GetIsOpen(SaveButton)).Must().BeTrue();

      [XF] public void the_button_can_still_be_clicked()
      {
         Mouse.Click(SaveButton);
         ClickCount.Must().Be(1);
      }
   }

   public class and_turns_the_wheel : When_a_user_moves_the_mouse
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

   public class and_tilts_the_wheel_to_the_right : When_a_user_moves_the_mouse
   {
      readonly ScrollViewer _scrollViewer;

      public and_tilts_the_wheel_to_the_right()
      {
         _scrollViewer = Read(() => new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto });
         Desktop.Run(() =>
         {
            Window.Content = null;
            Panel.Margin = new Thickness(0, 0, 2000, 0);
            _scrollViewer.Content = Panel;
            Window.Content = _scrollViewer;
         });
         Mouse.ScrollRight(_scrollViewer, notches: 3);
      }

      double Offset => Read(() => _scrollViewer.Offset.X);

      [XF] public void what_is_to_the_right_comes_into_sight() => Offset.Must().BeGreaterThan(0);

      [XF] public void tilting_it_to_the_left_brings_back_what_is_to_the_left()
      {
         Mouse.ScrollLeft(_scrollViewer, notches: 3);
         Offset.Must().Be(0.0);
      }

      [XF] public void it_cannot_be_tilted_by_less_than_one_notch() => Invoking(() => Mouse.ScrollRight(_scrollViewer, notches: 0)).Must().Throw<ArgumentOutOfRangeException>();

      [XF] public void it_cannot_scroll_what_another_window_covers()
      {
         Show("In front");
         Invoking(() => Mouse.ScrollRight(_scrollViewer)).Must().Throw<ImpossibleUserActionException>();
      }
   }
}
