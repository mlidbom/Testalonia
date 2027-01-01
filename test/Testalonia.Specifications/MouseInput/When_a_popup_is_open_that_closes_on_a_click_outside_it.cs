using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

///<summary>The popup does not cover the buttons. The recorded scenarios show what else happens on such a click, and what happens when several popups are open.</summary>
public class When_a_popup_is_open_that_closes_on_a_click_outside_it : ButtonsSpecification
{
   const string NoMouseInputReason = "a popup, such as a menu or a drop-down list, is open, and the other controls in its window receive no mouse moves and no mouse wheel input until the popup is closed. Close the popup first. Escape closes a menu or a drop-down list.";

   readonly Popup _popup;

   public When_a_popup_is_open_that_closes_on_a_click_outside_it()
   {
      _popup = Read(() => new Popup { IsLightDismissEnabled = true, PlacementTarget = SaveButton, Placement = PlacementMode.Right, Child = new Border { Width = 50, Height = 50 } });
      Desktop.Run(() => Panel.Children.Add(_popup));
   }

   bool IsPopupOpen => Read(() => _popup.IsOpen);

   static void MustThrow(Action action, string message) => Invoking(action).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be(message);

   public class and_does_not_pass_the_click_on : When_a_popup_is_open_that_closes_on_a_click_outside_it
   {
      public and_does_not_pass_the_click_on() => Desktop.Run(() => _popup.IsOpen = true);

      [XF] public void a_button_beside_it_cannot_be_clicked()
      {
         MustThrow(() => Mouse.Click(SaveButton), "The Button \"Save\" cannot be clicked: a popup, such as a menu or a drop-down list, is open, and a click outside the popup only closes it. Close the popup first. Escape closes a menu or a drop-down list.");
         (ClickCount, IsPopupOpen).Must().Be((0, true));
      }

      [XF] public void the_mouse_cannot_reach_a_button_beside_it() => MustThrow(() => Mouse.MoveTo(SaveButton), $"The Button \"Save\" cannot be reached with the mouse pointer: {NoMouseInputReason}");
   }

   public class and_passes_the_click_on : When_a_popup_is_open_that_closes_on_a_click_outside_it
   {
      public and_passes_the_click_on() => Desktop.Run(() => (_popup.OverlayDismissEventPassThrough, _popup.IsOpen) = (true, true));

      public class after_a_click_on_a_button_beside_it : and_passes_the_click_on
      {
         public after_a_click_on_a_button_beside_it() => Mouse.Click(SaveButton);

         [XF] public void the_button_is_clicked_once() => ClickCount.Must().Be(1);
         [XF] public void the_popup_is_closed() => IsPopupOpen.Must().BeFalse();
      }

      public class after_a_right_click_on_a_button_beside_it : and_passes_the_click_on
      {
         public after_a_right_click_on_a_button_beside_it() => Mouse.RightClick(SaveButton);

         [XF] public void the_button_receives_the_press_of_the_right_button() => LastPress!.Properties.PointerUpdateKind.Must().Be(PointerUpdateKind.RightButtonPressed);
      }

      public class after_a_double_click_on_a_button_beside_it : and_passes_the_click_on
      {
         public after_a_double_click_on_a_button_beside_it() => Mouse.DoubleClick(SaveButton);

         [XF] public void the_button_is_clicked_twice() => ClickCount.Must().Be(2);
         [XF] public void the_second_press_belongs_to_a_double_click() => LastPress!.ClickCount.Must().Be(2);
      }

      public class after_the_mouse_button_is_held_down_on_a_button_beside_it : and_passes_the_click_on
      {
         public after_the_mouse_button_is_held_down_on_a_button_beside_it() => Mouse.HoldDown(SaveButton);

         [XF] public void the_button_is_pressed_until_the_mouse_button_is_released()
         {
            Read(() => SaveButton.IsPressed).Must().BeTrue();
            Mouse.Release();
            (Read(() => SaveButton.IsPressed), ClickCount).Must().Be((false, 1));
         }
      }

      public class after_a_drag_from_a_button_beside_it : and_passes_the_click_on
      {
         readonly List<Point> _releasePositions = [];

         public after_a_drag_from_a_button_beside_it()
         {
            Desktop.Run(() => SaveButton.AddHandler(InputElement.PointerReleasedEvent, (_, released) => _releasePositions.Add(released.GetPosition(OtherButton)), RoutingStrategies.Tunnel));
            Mouse.Drag(SaveButton, OtherButton);
         }

         [XF] public void the_button_receives_the_release_over_the_target() => _releasePositions.Must().SequenceEqual([new Point(50, 20)]);
      }

      [XF] public void a_button_that_another_control_covers_cannot_be_clicked()
      {
         Desktop.Run(() =>
         {
            Window.Content = null;
            Window.Content = new Grid { Children = { Panel, new Border { Name = "Curtain", Background = Brushes.Red } } };
            _popup.IsOpen = true; // It closed when its placement target was removed from the window.
         });
         MustThrow(() => Mouse.Click(SaveButton), "The Button \"Save\" cannot be clicked: the Border named Curtain receives the mouse input at the target position instead. It covers the control, or IsHitTestVisible of the control is false.");
         (ClickCount, IsPopupOpen).Must().Be((0, true));
      }

      [XF] public void a_disabled_button_cannot_be_clicked()
      {
         Desktop.Run(() => SaveButton.IsEnabled = false);
         MustThrow(() => Mouse.Click(SaveButton), "The Button \"Save\" cannot be clicked: it is disabled.");
      }

      [XF] public void the_mouse_cannot_reach_a_button_beside_it() => MustThrow(() => Mouse.MoveTo(SaveButton), $"The Button \"Save\" cannot be reached with the mouse pointer: {NoMouseInputReason}");

      [XF] public void the_mouse_cannot_hover_over_a_button_beside_it() => MustThrow(() => Mouse.Hover(SaveButton), $"The Button \"Save\" cannot be reached with the mouse pointer: {NoMouseInputReason}");

      [XF] public void a_control_beside_it_cannot_be_scrolled() => MustThrow(() => Mouse.ScrollDown(SaveButton), $"The Button \"Save\" cannot be scrolled: {NoMouseInputReason}");
   }
}
