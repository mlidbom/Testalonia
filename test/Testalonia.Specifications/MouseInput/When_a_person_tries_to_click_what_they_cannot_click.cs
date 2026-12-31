using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

///<summary>Each fact checks that the message tells why, and that the button isn't clicked.</summary>
public class When_a_person_tries_to_click_what_they_cannot_click : ButtonsSpecification
{
   void MustRefuse(string reason)
   {
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be($"The Button \"Save\" can't be clicked: {reason}");
      Clicks.Must().Be(0);
   }

   [XF] public void a_disabled_button()
   {
      Desktop.Run(() => Save.IsEnabled = false);
      MustRefuse("it's disabled.");
   }

   [XF] public void a_button_in_a_disabled_panel()
   {
      Desktop.Run(() => Panel.IsEnabled = false);
      MustRefuse("the StackPanel named Toolbar, which it is in, is disabled.");
   }

   [XF] public void a_hidden_button()
   {
      Desktop.Run(() => Save.IsVisible = false);
      MustRefuse("it's hidden.");
   }

   [XF] public void a_button_in_a_hidden_panel()
   {
      Desktop.Run(() => Panel.IsVisible = false);
      MustRefuse("the StackPanel named Toolbar, which it is in, is hidden.");
   }

   [XF] public void a_button_that_is_in_no_window()
   {
      Desktop.Run(() => Panel.Children.Remove(Save));
      MustRefuse("it isn't in a window that is shown.");
   }

   [XF] public void a_button_that_another_control_covers()
   {
      Desktop.Run(() =>
      {
         Window.Content = null;
         Window.Content = new Grid { Children = { Panel, new Border { Name = "Curtain", Background = Brushes.Red } } };
      });
      MustRefuse("the Border named Curtain is in front of it.");
   }

   [XF] public void a_button_that_the_mouse_goes_through()
   {
      Desktop.Run(() => (Window.Background, Window.TransparencyLevelHint, Save.IsHitTestVisible) = (null, [], false));
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>();
      Clicks.Must().Be(0);
   }

   [XF] public void a_button_that_is_scrolled_out_of_sight()
   {
      Desktop.Run(() =>
      {
         Window.Content = null;
         Panel.Margin = new Thickness(0, 200, 0, 0);
         Window.Content = new ScrollViewer { Height = 100, Content = Panel };
      });
      MustRefuse("it's scrolled or cut off out of sight there.");
   }

   [XF] public void a_button_behind_another_window()
   {
      Show("Front");
      MustRefuse("the window \"Front\" is in front of it. Bring its window to the front first, with IDesktop.SwitchTo.");
   }

   [XF] public void a_button_in_a_window_that_a_dialog_blocks()
   {
      Desktop.Run(() => { _ = new Window { Title = "Discard changes?", Position = new PixelPoint(1000, 700), Width = 100, Height = 100 }.ShowDialog(Window); });
      MustRefuse("the dialog \"Discard changes?\" is open and blocks the window \"Buttons\".");
   }

   [XF] public void a_button_in_a_minimized_window()
   {
      Desktop.GetFrame(Window).ClickMinimizeButton();
      MustRefuse("the window \"Buttons\" is minimized.");
   }

   [XF] public void a_button_beside_an_open_menu()
   {
      Desktop.Run(() => Other.ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });
      Mouse.RightClick(Other);
      MustRefuse("a menu or a list is open, and a click beside it only closes it. Close it first, such as with Escape.");
   }

   [XF] public void a_point_outside_of_the_button() =>
      Invoking(() => Mouse.Click(Save, at: new Point(200, 5))).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Contain("outside of it");

   [XF] public void a_button_with_an_access_key_is_described_as_it_is_shown()
   {
      Desktop.Run(() => (Save.Content, Save.IsEnabled) = ("_Save all__files_", false));
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("The Button \"Save all_files_\" can't be clicked: it's disabled.");
   }
}
