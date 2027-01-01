using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.MouseInput;

public class When_a_user_clicks_a_button : ButtonsSpecification
{
   public class one_time : When_a_user_clicks_a_button
   {
      public one_time() => Mouse.Click(SaveButton);

      [XF] public void it_is_clicked_once() => ClickCount.Must().Be(1);
      [XF] public void it_is_pressed_in_its_middle() => LastPressPosition.Must().Be(new Point(50, 20));
      [XF] public void it_gets_the_focus() => Read(() => SaveButton.IsFocused).Must().BeTrue();
   }

   public class two_times : When_a_user_clicks_a_button
   {
      public two_times()
      {
         Mouse.Click(SaveButton);
         Mouse.Click(SaveButton);
      }

      [XF] public void it_is_clicked_twice() => ClickCount.Must().Be(2);
      [XF] public void it_is_no_double_click() => LastPress!.ClickCount.Must().Be(1);
   }

   public class with_a_double_click : When_a_user_clicks_a_button
   {
      int _doubleTaps;

      public with_a_double_click()
      {
         Desktop.Run(() => SaveButton.DoubleTapped += (_, _) => _doubleTaps++);
         Mouse.Click(SaveButton);
         Mouse.DoubleClick(SaveButton);
      }

      [XF] public void the_second_press_belongs_to_a_double_click() => LastPress!.ClickCount.Must().Be(2);
      [XF] public void Avalonia_raises_DoubleTapped_once() => _doubleTaps.Must().Be(1);
   }

   public class at_a_point_in_it : When_a_user_clicks_a_button
   {
      public at_a_point_in_it() => Mouse.Click(SaveButton, position: new Point(3, 4));

      [XF] public void it_is_pressed_there() => LastPressPosition.Must().Be(new Point(3, 4));
   }

   public class by_a_point_in_the_window : When_a_user_clicks_a_button
   {
      public by_a_point_in_the_window() => Mouse.Click(Window, position: new Point(10, 10));

      [XF] public void it_is_clicked() => ClickCount.Must().Be(1);
   }

   public class while_holding_down_Ctrl : When_a_user_clicks_a_button
   {
      public while_holding_down_Ctrl()
      {
         Keyboard.HoldDown(PhysicalKey.ControlLeft);
         Mouse.Click(SaveButton);
         Keyboard.Release(PhysicalKey.ControlLeft);
      }

      [XF] public void the_press_tells_that_Ctrl_is_held_down() => LastPress!.KeyModifiers.Must().Be(KeyModifiers.Control);
   }

   public class that_is_partly_scrolled_out_of_sight : When_a_user_clicks_a_button
   {
      readonly double _visibleHeight;

      public that_is_partly_scrolled_out_of_sight()
      {
         const double scrolledHeight = 30;
         const double bottomMargin = 500;
         var scrollViewer = Read(() => new ScrollViewer { Height = 60 });
         Desktop.Run(() =>
         {
            Window.Content = null;
            Panel.Margin = new Thickness(0, 0, 0, bottomMargin);
            scrollViewer.Content = Panel;
            Window.Content = scrollViewer;
         });
         Desktop.WaitUntil(() => scrollViewer.Extent.Height > bottomMargin, "there was something to scroll");
         Desktop.Run(() => scrollViewer.Offset = new Vector(0, scrolledHeight));
         _visibleHeight = 40 - scrolledHeight;
         Mouse.Click(SaveButton);
      }

      [XF] public void it_is_pressed_in_the_middle_of_what_is_seen_of_it() => LastPressPosition.Y.Must().Be(40 - _visibleHeight / 2);
   }

   public class whose_press_disables_it : When_a_user_clicks_a_button
   {
      public whose_press_disables_it()
      {
         Desktop.Run(() => SaveButton.AddHandler(InputElement.PointerPressedEvent, (_, _) => SaveButton.IsEnabled = false, RoutingStrategies.Tunnel));
         Mouse.Click(SaveButton);
      }

      [XF] public void it_is_not_clicked_since_it_is_disabled_when_the_mouse_is_released() => ClickCount.Must().Be(0);
   }
}
