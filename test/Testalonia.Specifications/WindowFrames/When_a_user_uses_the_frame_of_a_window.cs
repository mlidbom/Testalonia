using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.WindowFrames;

///<summary>The scenarios that are recorded on Windows specify the effects of the title bar buttons.</summary>
public class When_a_user_uses_the_frame_of_a_window : DesktopSpecification
{
   readonly Window _window;
   readonly IWindowFrame _frame;

   public When_a_user_uses_the_frame_of_a_window()
   {
      _window = Show("A window");
      _frame = Desktop.GetFrame(_window);
   }

   [XF] public void the_window_can_be_moved()
   {
      _frame.MoveTo(new PixelPoint(300, 200));
      Read(() => _window.Position).Must().Be(new PixelPoint(300, 200));
   }

   [XF] public void the_window_can_be_resized()
   {
      _frame.ResizeTo(new Size(500, 350));
      Read(() => _window.ClientSize).Must().Be(new Size(500, 350));
   }

   [XF] public void it_becomes_no_smaller_than_the_application_allows()
   {
      Desktop.Run(() => _window.MinWidth = 300);
      _frame.ResizeTo(new Size(100, 350));
      Read(() => _window.ClientSize).Must().Be(new Size(300, 350));
   }

   [XF] public void it_becomes_no_larger_than_the_screen()
   {
      _frame.ResizeTo(new Size(3000, 1800));
      Read(() => (_window.Position, _window.ClientSize)).Must().Be((new PixelPoint(0, 0), new Size(1920 - 8, 1280 - 31)));
   }

   [XF] public void its_lower_right_corner_stops_at_that_of_the_screen()
   {
      _frame.MoveTo(new PixelPoint(300, 200));
      _frame.ResizeTo(new Size(3000, 1800));
      Read(() => (_window.Position, _window.ClientSize)).Must().Be((new PixelPoint(300, 200), new Size(1620 - 8, 1080 - 31)));
   }

   [XF] public void it_becomes_slightly_larger_than_the_screen_when_it_is_partly_outside_and_its_title_bar_is_moved_onto_the_screen()
   {
      _frame.MoveTo(new PixelPoint(-300, -100));
      _frame.ResizeTo(new Size(3000, 1800));
      Read(() => (_window.Position, _window.ClientSize)).Must().Be((new PixelPoint(-300, 0), new Size(1920 + 4, 1280 - 19)));
   }

   [XF] public void a_window_that_the_application_has_made_larger_than_the_screen_can_only_be_made_smaller()
   {
      Desktop.Run(() => (_window.Width, _window.Height) = (3000, 1800));
      _frame.ResizeTo(new Size(3500, 1700));
      Read(() => _window.ClientSize).Must().Be(new Size(3000, 1700));
      _frame.ResizeTo(new Size(2500, 1500));
      Read(() => _window.ClientSize).Must().Be(new Size(2500, 1500));
   }

   [XF] public void a_size_that_followed_the_content_no_longer_does()
   {
      Desktop.Run(() => _window.SizeToContent = SizeToContent.WidthAndHeight);
      _frame.ResizeTo(new Size(500, 350));
      Read(() => (_window.SizeToContent, _window.ClientSize)).Must().Be((SizeToContent.Manual, new Size(500, 350)));
   }

   [XF] public void a_maximized_window_fills_the_screen_except_for_its_title_bar()
   {
      _frame.ClickMaximizeButton();
      Read(() => _window.ClientSize).Must().Be(new Size(1920, 1280 - 23));
   }

   [XF] public void buttons_that_the_window_does_not_have_cannot_be_clicked()
   {
      Desktop.Run(() => (_window.CanMinimize, _window.CanMaximize) = (false, false));
      Invoking(() => _frame.ClickMinimizeButton()).Must().Throw<ImpossibleUserActionException>();
      Invoking(() => _frame.ClickMaximizeButton()).Must().Throw<ImpossibleUserActionException>();
   }

   [XF] public void a_window_of_a_fixed_size_cannot_be_resized()
   {
      Desktop.Run(() => _window.CanResize = false);
      Invoking(() => _frame.ResizeTo(new Size(500, 350))).Must().Throw<ImpossibleUserActionException>();
   }

   [XF] public void a_maximized_window_cannot_be_resized_until_it_is_restored()
   {
      _frame.ClickMaximizeButton();
      Invoking(() => _frame.ResizeTo(new Size(500, 350))).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Contain("the window is maximized");
      Read(() => _window.ClientSize).Must().Be(new Size(1920, 1257));
      _frame.ClickMaximizeButton();
      _frame.ResizeTo(new Size(500, 350));
      Read(() => _window.ClientSize).Must().Be(new Size(500, 350));
   }

   [XF] public void a_full_screen_window_cannot_be_resized()
   {
      Desktop.Run(() => _window.WindowState = WindowState.FullScreen);
      Invoking(() => _frame.ResizeTo(new Size(500, 350))).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Contain("the window is full screen");
   }

   [XF] public void a_window_without_a_frame_has_none_to_use()
   {
      Desktop.Run(() => _window.WindowDecorations = WindowDecorations.None);
      Invoking(() => _frame.ClickCloseButton()).Must().Throw<ImpossibleUserActionException>();
   }

   [XF] public void the_frame_of_a_closed_window_cannot_be_used()
   {
      _frame.ClickCloseButton();
      Invoking(() => _frame.ClickCloseButton()).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("The user cannot close the window \"A window\": the window is not shown.");
   }

   [XF] public void work_that_the_application_posts_while_the_window_is_maximized_finds_it_maximized()
   {
      List<(WindowState State, Size Size)> observedStates = [];
      Desktop.Run(() => _window.PositionChanged += (_, _) => Dispatcher.UIThread.Post(() => observedStates.Add((_window.WindowState, _window.ClientSize)), DispatcherPriority.Background));
      _frame.ClickMaximizeButton();
      observedStates.Must().SequenceEqual([(WindowState.Maximized, new Size(1920, 1257))]);
   }

   [XF] public void the_window_can_be_snapped_to_either_half_of_the_screen()
   {
      _frame.SnapToLeftHalf();
      var leftHalf = Read(() => (_window.Position.X, _window.ClientSize.Width));
      _frame.SnapToRightHalf();
      var rightHalf = Read(() => (_window.Position.X, _window.ClientSize.Width));
      (leftHalf, rightHalf).Must().Be(((-8, 960.0), (952, 960.0)));
   }

   [XF] public void a_snapped_window_that_is_then_moved_is_shown_again_where_it_was_moved_to()
   {
      _frame.SnapToRightHalf();
      _frame.MoveTo(new PixelPoint(300, 200));
      Desktop.Run(() =>
      {
         _window.Hide();
         _window.Show();
      });
      Read(() => _window.Position).Must().Be(new PixelPoint(300, 200));
   }
}
