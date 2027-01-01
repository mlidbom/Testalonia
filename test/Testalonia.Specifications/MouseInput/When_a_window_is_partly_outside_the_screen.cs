using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

///<summary>Only the left 60 pixels of the window are on the screen, which has the default size of 1920 x 1280.</summary>
public class When_a_window_is_partly_outside_the_screen : DesktopSpecification
{
   readonly Window _window;
   readonly Border _start = Read(() => new Border { Width = 20, Height = 20, Background = Brushes.Gray, [Canvas.TopProperty] = 100.0 });
   readonly Button _partlyOutside = Read(() => new Button { Content = "Partly outside", Width = 100, Height = 40, [Canvas.LeftProperty] = 10.0 });
   readonly Button _outside = Read(() => new Button { Content = "Outside", Width = 100, Height = 40, [Canvas.LeftProperty] = 150.0 });
   readonly List<string> _clicks = [];
   PixelPoint? _pressPosition;
   PixelPoint? _releasePosition;

   public When_a_window_is_partly_outside_the_screen()
   {
      _window = Show("At the edge", () => new Canvas { Background = Brushes.White, Children = { _start, _partlyOutside, _outside } }, new PixelPoint(1920 - 60, 0));
      Desktop.Run(() =>
      {
         _partlyOutside.Click += (_, _) => _clicks.Add("partly outside");
         _outside.Click += (_, _) => _clicks.Add("outside");
         _window.AddHandler(InputElement.PointerPressedEvent, (_, pressed) => _pressPosition = GetScreenPosition(pressed), RoutingStrategies.Tunnel);
         _window.AddHandler(InputElement.PointerReleasedEvent, (_, released) => _releasePosition = GetScreenPosition(released), RoutingStrategies.Tunnel);
      });
   }

   PixelPoint GetScreenPosition(PointerEventArgs pointer) => _window.PointToScreen(pointer.GetPosition(_window));

   static string GetMessage(Action action) => Invoking(action).Must().Throw<ImpossibleUserActionException>().Which.Message;

   const string OutsideReason = "it is outside the screen at the target position. The mouse pointer stops at the edge of the screen, whose size is 1920, 1280. Move the window first, or specify another size with DesktopOptions.ScreenSize.";

   public class a_button_that_is_partly_on_the_screen : When_a_window_is_partly_outside_the_screen
   {
      [XF] public void is_clicked_in_the_center_of_that_part()
      {
         Mouse.Click(_partlyOutside);
         (_clicks.Single(), _pressPosition!.Value).Must().Be(("partly outside", new PixelPoint(1920 - 60 + 35, 20)));
      }

      [XF] public void can_be_clicked_at_the_last_position_on_the_screen()
      {
         Mouse.Click(_partlyOutside, position: new Point(49, 20));
         _pressPosition.Must().Be(new PixelPoint(1919, 20));
      }

      [XF] public void cannot_be_clicked_beyond_it() => GetMessage(() => Mouse.Click(_partlyOutside, position: new Point(50, 20))).Must().Be($"The Button \"Partly outside\" cannot be clicked: {OutsideReason}");
   }

   public class a_button_that_is_outside_the_screen : When_a_window_is_partly_outside_the_screen
   {
      [XF] public void cannot_be_clicked()
      {
         GetMessage(() => Mouse.Click(_outside)).Must().Be($"The Button \"Outside\" cannot be clicked: {OutsideReason}");
         _clicks.Must().BeEmpty();
      }

      [XF] public void cannot_be_used_with_the_mouse_in_any_other_way_either()
      {
         foreach(var action in new Action[] { () => Mouse.RightClick(_outside), () => Mouse.DoubleClick(_outside), () => Mouse.HoldDown(_outside), () => Mouse.Drag(_outside, new Vector(-10, 0)), () => Mouse.MoveTo(_outside), () => Mouse.Hover(_outside), () => Mouse.ScrollDown(_outside) })
            GetMessage(action).Must().Contain(OutsideReason);
      }

      [XF] public void can_be_clicked_after_the_window_has_been_moved()
      {
         Desktop.GetFrame(_window).MoveTo(new PixelPoint(0, 0));
         Mouse.Click(_outside);
         _clicks.Must().SequenceEqual(["outside"]);
      }
   }

   public class and_the_user_drags : When_a_window_is_partly_outside_the_screen
   {
      [XF] public void by_an_offset_the_mouse_pointer_stops_at_the_edge()
      {
         Mouse.Drag(_start, new Vector(500, 0));
         _releasePosition.Must().Be(new PixelPoint(1919, 110));
      }

      [XF] public void to_a_button_that_is_partly_on_the_screen_the_drag_ends_in_that_part()
      {
         Mouse.Drag(_start, _partlyOutside);
         _releasePosition.Must().Be(new PixelPoint(1919, 20));
      }

      [XF] public void to_a_button_that_is_outside_the_screen_the_drag_is_impossible()
      {
         GetMessage(() => Mouse.Drag(_start, _outside)).Must().Be($"The mouse pointer cannot be moved to the Button \"Outside\": {OutsideReason}");
         Invoking(Mouse.Release).Must().Throw<InvalidOperationException>();
      }

      [XF] public void step_by_step_the_mouse_pointer_moves_back_from_the_edge()
      {
         Mouse.HoldDown(_start);
         Mouse.MoveTo(_outside, position: new Point(0, 110));
         Mouse.MoveBy(new Vector(-9, 0));
         Mouse.Release();
         _releasePosition.Must().Be(new PixelPoint(1910, 110));
      }
   }

   public class and_a_menu_opens_there : When_a_window_is_partly_outside_the_screen
   {
      [XF] public void its_items_can_be_clicked()
      {
         Desktop.Run(() =>
         {
            var item = new MenuItem { Header = "Copy the whole document" };
            item.Click += (_, _) => _clicks.Add("menu item");
            _partlyOutside.ContextFlyout = new MenuFlyout { Items = { item } };
         });
         Mouse.RightClick(_partlyOutside);
         Mouse.Click(Desktop.Find<MenuItem>("Copy the whole document"));
         _clicks.Must().SequenceEqual(["menu item"]);
      }
   }

   public class and_is_then_maximized : When_a_window_is_partly_outside_the_screen
   {
      public and_is_then_maximized()
      {
         Desktop.Run(() => Canvas.SetLeft(_partlyOutside, 0));
         Desktop.GetFrame(_window).ClickMaximizeButton();
      }

      [XF] public void a_button_at_its_left_edge_can_be_clicked_there()
      {
         Mouse.Click(_partlyOutside, position: new Point(1, 20));
         _clicks.Must().SequenceEqual(["partly outside"]);
      }

      [XF] public void the_button_that_was_outside_can_be_clicked()
      {
         Mouse.Click(_outside);
         _clicks.Must().SequenceEqual(["outside"]);
      }
   }
}
