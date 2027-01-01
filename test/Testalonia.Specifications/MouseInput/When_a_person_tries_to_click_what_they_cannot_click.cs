using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

///<summary>Each fact checks that the message states the reason, and that the button is not clicked.</summary>
public class When_a_person_tries_to_click_what_they_cannot_click : ButtonsSpecification
{
   void MustRefuse(string reason)
   {
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be($"The Button \"Save\" cannot be clicked: {reason}");
      Clicks.Must().Be(0);
   }

   [XF] public void a_disabled_button()
   {
      Desktop.Run(() => Save.IsEnabled = false);
      MustRefuse("it is disabled.");
   }

   [XF] public void a_button_whose_command_cannot_execute()
   {
      Desktop.Run(() => Save.Command = new CommandThatCannotExecute());
      MustRefuse("it is disabled, because its Command cannot execute.");
   }

   [XF] public void a_control_that_its_own_class_disables()
   {
      var control = ShowControl("Self-disabling", () => new SelfDisablingControl());
      Invoking(() => Mouse.Click(control)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("A SelfDisablingControl cannot be clicked: it is disabled.");
   }

   [XF] public void a_button_in_a_disabled_panel()
   {
      Desktop.Run(() => Panel.IsEnabled = false);
      MustRefuse("the StackPanel named Toolbar, which contains it, is disabled.");
   }

   [XF] public void a_hidden_button()
   {
      Desktop.Run(() => Save.IsVisible = false);
      MustRefuse("it is hidden.");
   }

   [XF] public void a_button_in_a_hidden_panel()
   {
      Desktop.Run(() => Panel.IsVisible = false);
      MustRefuse("the StackPanel named Toolbar, which contains it, is hidden.");
   }

   [XF] public void a_button_that_is_in_no_window()
   {
      Desktop.Run(() => Panel.Children.Remove(Save));
      MustRefuse("it is not in a window or popup that is shown.");
   }

   [XF] public void a_button_that_another_control_covers()
   {
      Desktop.Run(() =>
      {
         Window.Content = null;
         Window.Content = new Grid { Children = { Panel, new Border { Name = "Curtain", Background = Brushes.Red } } };
      });
      MustRefuse("the Border named Curtain receives the mouse input at the target position instead. It covers the control, or IsHitTestVisible of the control is false.");
   }

   [XF] public void a_button_that_the_mouse_goes_through()
   {
      Desktop.Run(() => (Window.Background, Window.TransparencyLevelHint, Save.IsHitTestVisible) = (null, [], false));
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>();
      Clicks.Must().Be(0);
   }

   [XF] public void a_button_that_the_mouse_goes_through_to_a_panel_behind_it()
   {
      Desktop.Run(() => (Panel.Background, Save.IsHitTestVisible) = (Brushes.White, false));
      MustRefuse("the StackPanel named Toolbar receives the mouse input at the target position instead. It covers the control, or IsHitTestVisible of the control is false.");
   }

   [XF] public void a_button_in_a_window_that_the_mouse_goes_through()
   {
      Desktop.Run(() => Window.IsHitTestVisible = false);
      MustRefuse("no window or popup receives mouse input at the target position. The position is outside its window, or IsHitTestVisible of the window is false.");
   }

   [XF] public void a_button_that_is_scrolled_out_of_sight()
   {
      Desktop.Run(() =>
      {
         Window.Content = null;
         Panel.Margin = new Thickness(0, 200, 0, 0);
         Window.Content = new ScrollViewer { Height = 100, Content = Panel };
      });
      MustRefuse("it is scrolled out of view or clipped at the target position.");
   }

   [XF] public void a_button_behind_another_window()
   {
      Show("Front");
      MustRefuse("the window \"Front\" covers it at the target position. Bring the window that contains it to the front first, with IDesktop.SwitchTo.");
   }

   [XF] public void a_button_in_a_window_that_a_dialog_blocks()
   {
      Desktop.Run(() => { _ = new Window { Title = "Discard changes?", Position = new PixelPoint(1000, 700), Width = 100, Height = 100 }.ShowDialog(Window); });
      MustRefuse("the dialog \"Discard changes?\" is modal and blocks input to the window \"Buttons\".");
   }

   [XF] public void a_button_in_a_minimized_window()
   {
      Desktop.GetFrame(Window).ClickMinimizeButton();
      MustRefuse("the window \"Buttons\" or its owner is minimized.");
   }

   [XF] public void a_button_in_a_window_whose_owner_is_minimized()
   {
      var button = Read(() => new Button { Content = "Apply" });
      Desktop.Run(() => new Window { Title = "Owned", Content = button, Position = new PixelPoint(800, 0) }.Show(Window));
      Desktop.GetFrame(Window).ClickMinimizeButton();
      Invoking(() => Mouse.Click(button)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("The Button \"Apply\" cannot be clicked: the window \"Owned\" or its owner is minimized.");
   }

   [XF] public void a_button_beside_an_open_menu()
   {
      Desktop.Run(() => Other.ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });
      Mouse.RightClick(Other);
      MustRefuse("a menu or drop-down list is open, and a click outside the menu or list only closes it. Close it first, for example by pressing Escape.");
   }

   [XF] public void a_point_outside_of_the_button() =>
      Invoking(() => Mouse.Click(Save, at: new Point(200, 5))).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("The Button \"Save\" cannot be clicked: the position 200, 5 is outside its bounds. Its size is 100, 40.");

   [XF] public void a_button_with_an_access_key_is_described_as_it_is_shown()
   {
      Desktop.Run(() => (Save.Content, Save.IsEnabled) = ("_Save all__files_", false));
      Invoking(() => Mouse.Click(Save)).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("The Button \"Save all_files_\" cannot be clicked: it is disabled.");
   }

   sealed class CommandThatCannotExecute : ICommand
   {
      public event EventHandler? CanExecuteChanged { add {} remove {} }
      public bool CanExecute(object? parameter) => false;
      public void Execute(object? parameter) => throw new InvalidOperationException("The command cannot execute.");
   }

   sealed class SelfDisablingControl : Border
   {
      protected override bool IsEnabledCore => false;
   }
}
