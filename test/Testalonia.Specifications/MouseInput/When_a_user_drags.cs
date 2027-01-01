using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_a_user_drags : ButtonsSpecification
{
   readonly List<string> _events = [];

   public When_a_user_drags() => Desktop.Run(() =>
   {
      Panel.AddHandler(InputElement.PointerPressedEvent, (_, _) => _events.Add("pressed"), RoutingStrategies.Tunnel);
      Panel.AddHandler(InputElement.PointerMovedEvent, (_, moved) =>
      {
         if(moved.Properties.IsLeftButtonPressed) _events.Add($"dragged to {moved.GetPosition(Panel)}");
      }, RoutingStrategies.Tunnel);
      Panel.AddHandler(InputElement.PointerReleasedEvent, (_, _) => _events.Add("released"), RoutingStrategies.Tunnel);
   });

   public class one_control_onto_another : When_a_user_drags
   {
      public one_control_onto_another() => Mouse.Drag(SaveButton, OtherButton);

      [XF] public void it_goes_there_in_steps() => _events.Must().SequenceEqual(["pressed", "dragged to 50, 40", "dragged to 50, 60", "released"]);
      [XF] public void it_clicks_nothing() => ClickCount.Must().Be(0);
   }

   public class a_control_out_of_the_window : When_a_user_drags
   {
      public a_control_out_of_the_window()
      {
         Desktop.Run(() => Window.Position = new PixelPoint(300, 0));
         Mouse.Drag(SaveButton, new Vector(-200, 0));
      }

      [XF] public void the_window_gets_the_moves_and_the_release_there_too() => _events.Must().SequenceEqual(["pressed", "dragged to -50, 20", "dragged to -150, 20", "released"]);
   }

   public class step_by_step : When_a_user_drags
   {
      public step_by_step() => Mouse.HoldDown(SaveButton);

      [XF] public void the_button_is_held_down_until_it_is_released()
      {
         Read(() => SaveButton.IsPressed).Must().BeTrue();
         Mouse.Release();
         Read(() => SaveButton.IsPressed).Must().BeFalse();
      }

      [XF] public void the_mouse_can_be_moved_to_a_point_outside_of_a_control()
      {
         Mouse.MoveTo(OtherButton, position: new Point(50, 200));
         Mouse.Release();
         _events[^2].Must().Be("dragged to 50, 240");
      }

      [XF] public void hovering_over_a_control_in_another_window_only_moves_the_mouse_there()
      {
         var otherWindow = Show("Beside", () => new Button { Content = "Beside" }, new PixelPoint(800, 0));
         _events.Clear();
         Mouse.Hover(Read(() => (Button)otherWindow.Content!));
         _events.Count.Must().Be(1);
         Mouse.Release();
      }

      [XF] public void nothing_else_can_be_clicked_meanwhile() => Invoking(() => Mouse.Click(OtherButton)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("A mouse button cannot be pressed: the Left button is already held down.");

      [XF] public void the_button_remains_held_down_after_a_click_that_was_therefore_impossible()
      {
         Invoking(() => Mouse.Click(OtherButton)).Must().Throw<ImpossibleUserActionException>();
         Read(() => SaveButton.IsPressed).Must().BeTrue();
         Mouse.Release();
      }
   }

   public class one_control_onto_another_that_is_not_shown : When_a_user_drags
   {
      public one_control_onto_another_that_is_not_shown() => Invoking(() => Mouse.Drag(SaveButton, Read(() => new Button()))).Must().Throw<ImpossibleUserActionException>();

      [XF] public void the_button_is_released() => _events.Must().SequenceEqual(["pressed", "released"]);
      [XF] public void the_button_is_not_held_down_afterwards() => Invoking(Mouse.Release).Must().Throw<InvalidOperationException>();
   }

   [XF] public void a_release_without_a_press_throws() => Invoking(() => Mouse.Release()).Must().Throw<InvalidOperationException>();
}
