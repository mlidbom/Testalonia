using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_a_user_scrolls_a_control_into_view : DesktopSpecification
{
   static Button CreateButton(double top = 0, double left = 0) => new() { Content = "Save", Width = 80, Height = 30, Margin = new Thickness(left, top, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };

   static ScrollViewer CreateViewer(Control content, double height = double.NaN, double width = double.NaN) => new() { Height = height, Width = width, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };

   static Panel CreateSpace(double height, double width = 10) => new() { Height = height, Width = width, Background = Brushes.LightGray };

   static StackPanel CreateStack(params Control[] children)
   {
      var panel = new StackPanel();
      panel.Children.AddRange(children);
      return panel;
   }

   ///<summary>Whether all of <paramref name="control"/> is inside each control that clips it.</summary>
   static bool IsEntirelyVisible(Control control) => Read(() => control.GetVisualAncestors().Where(it => it.ClipToBounds || it is TopLevel).All(it =>
      new Rect(it.Bounds.Size).Inflate(0.5).Contains(new Rect(control.Bounds.Size).TransformToAABB(control.TransformToVisual(it)!.Value))));

   static int ClickAndCount(Button button)
   {
      var clicks = 0;
      Desktop.Run(() => button.Click += (_, _) => clicks++);
      Mouse.Click(button);
      return clicks;
   }

   static string GetExceptionMessage(Control control) => Invoking(() => Mouse.ScrollIntoView(control)).Must().Throw<ImpossibleUserActionException>().Which.Message;

   public class that_is_below_the_visible_part : When_a_user_scrolls_a_control_into_view
   {
      readonly Button _button;
      readonly ScrollViewer _viewer;

      public that_is_below_the_visible_part()
      {
         _button = Read(() => CreateButton(top: 2000));
         _viewer = ShowControl("The document", () => CreateViewer(CreateStack(_button, CreateSpace(1000))));
         Mouse.ScrollIntoView(_button);
      }

      [XF] public void all_of_it_is_visible() => IsEntirelyVisible(_button).Must().BeTrue();
      [XF] public void it_can_be_clicked() => ClickAndCount(_button).Must().Be(1);
      [XF] public void it_is_scrolled_no_further_than_needed() => Read(() => _viewer.Offset.Y + _viewer.Viewport.Height).Must().Satisfy(it => it is >= 2030 and < 2030 + 50);

      [XF] public void doing_it_again_scrolls_nothing()
      {
         var offset = Read(() => _viewer.Offset);
         Mouse.ScrollIntoView(_button);
         Read(() => _viewer.Offset).Must().Be(offset);
      }

      [XF] public void what_is_above_can_be_scrolled_into_view_again()
      {
         Desktop.Run(() => _viewer.Offset = new Vector(0, 2500));
         Mouse.ScrollIntoView(_button);
         IsEntirelyVisible(_button).Must().BeTrue();
      }
   }

   [XF] public void a_control_to_the_right_of_the_visible_part_and_below_it_becomes_visible()
   {
      var button = Read(() => CreateButton(top: 1000, left: 1500));
      Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000, width: 3000))));
      Mouse.ScrollIntoView(button);
      IsEntirelyVisible(button).Must().BeTrue();
   }

   [XF] public void a_visible_control_is_left_where_it_is_without_turning_the_wheel()
   {
      var button = ShowControl("The document", () => CreateButton());
      var wheelTurns = 0;
      Desktop.Run(() => TopLevel.GetTopLevel(button)!.AddHandler(InputElement.PointerWheelChangedEvent, (_, _) => wheelTurns++, RoutingStrategies.Tunnel, handledEventsToo: true));
      Mouse.ScrollIntoView(button);
      wheelTurns.Must().Be(0);
   }

   [XF] public void a_control_in_a_list_that_is_out_of_view_itself_becomes_visible()
   {
      var button = Read(() => CreateButton(top: 700));
      Show("The document", () => CreateViewer(CreateStack(CreateSpace(900), CreateViewer(CreateStack(button, CreateSpace(500)), height: 120), CreateSpace(900))));
      Mouse.ScrollIntoView(button);
      (IsEntirelyVisible(button), ClickAndCount(button)).Must().Be((true, 1));
   }

   [XF] public void a_control_in_a_window_that_is_mostly_outside_the_screen_becomes_visible()
   {
      var button = Read(() => CreateButton(top: 1000));
      var screenWidth = Read(() => new Window().Screens.Primary!.Bounds.Width);
      Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000))), new PixelPoint(screenWidth - 100, 0));
      Mouse.ScrollIntoView(button);
      (IsEntirelyVisible(button), ClickAndCount(button)).Must().Be((true, 1));
   }

   [XF] public void a_partly_visible_row_of_a_virtualizing_list_becomes_visible()
   {
      var list = ShowControl("The document", () => new ListBox { Height = 110, ItemsSource = Enumerable.Range(1, 100).ToList() });
      var row = Read(() => list.GetVisualDescendants().OfType<ListBoxItem>().First(it => it.TranslatePoint(new Point(0, it.Bounds.Height), list)!.Value.Y > list.Bounds.Height));
      var wasEntirelyVisible = IsEntirelyVisible(row);
      Mouse.ScrollIntoView(row);
      (wasEntirelyVisible, IsEntirelyVisible(row)).Must().Be((false, true));
   }

   public class that_is_below_another_list : When_a_user_scrolls_a_control_into_view
   {
      ScrollViewer _list = null!;

      Button ShowBelowList(double listWidth)
      {
         var button = Read(() => CreateButton());
         Show("The document", () => CreateViewer(CreateStack(_list = CreateViewer(CreateSpace(800, width: 10), height: 600, width: listWidth), button, CreateSpace(600))));
         Desktop.Run(() => _list.HorizontalAlignment = HorizontalAlignment.Left);
         Desktop.WaitUntilIdle();
         return button;
      }

      [XF] public void the_wheel_is_turned_beside_the_list_which_stays_where_it_is()
      {
         var button = ShowBelowList(listWidth: 250);
         Mouse.ScrollIntoView(button);
         (IsEntirelyVisible(button), ListOffset: Read(() => _list.Offset.Y)).Must().Be((true, 0.0));
      }

      [XF] public void the_list_is_scrolled_to_its_end_first_when_it_leaves_no_room_beside_it()
      {
         var button = ShowBelowList(listWidth: 400);
         Mouse.ScrollIntoView(button);
         (IsEntirelyVisible(button), ListOffset: Read(() => _list.Offset.Y)).Must().Be((true, 200.0));
      }
   }

   public class that_is_larger_than_the_visible_part : When_a_user_scrolls_a_control_into_view
   {
      readonly Button _button;

      public that_is_larger_than_the_visible_part()
      {
         _button = Read(() => CreateButton(top: 1000));
         Desktop.Run(() => _button.Height = 500);
         Show("The document", () => CreateViewer(CreateStack(_button, CreateSpace(1000)), height: 100));
         Mouse.ScrollIntoView(_button);
      }

      [XF] public void it_can_be_clicked_in_its_visible_part() => ClickAndCount(_button).Must().Be(1);
   }

   [XF] public void a_control_that_one_notch_scrolls_too_far_is_partly_visible()
   {
      var button = Read(() => CreateButton(top: 1010));
      Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000)), height: 40));
      Mouse.ScrollIntoView(button);
      ClickAndCount(button).Must().Be(1);
   }

   public class is_impossible : When_a_user_scrolls_a_control_into_view
   {
      [XF] public void when_nothing_scrolls_it()
      {
         var button = Read(() => CreateButton(top: 1000));
         Show("The document", () => new Canvas { Children = { button } });
         GetExceptionMessage(button).Must().Be("The Button \"Save\" cannot be scrolled into view: it is outside the visible part of the window \"The document\", and the mouse wheel does not scroll it into that part.");
      }

      [XF] public void when_it_is_hidden()
      {
         var button = Read(() => CreateButton(top: 1000));
         Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000))));
         Desktop.Run(() => button.IsVisible = false);
         GetExceptionMessage(button).Must().Be("The Button \"Save\" cannot be scrolled into view: it is hidden.");
      }

      [XF] public void when_a_dialog_blocks_its_window()
      {
         var button = Read(() => CreateButton(top: 1000));
         var window = Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000))));
         Desktop.Run(() => { _ = new Window { Title = "Discard changes?", Width = 100, Height = 100 }.ShowDialog(window); });
         GetExceptionMessage(button).Must().Be("The Button \"Save\" cannot be scrolled into view: the dialog \"Discard changes?\" is modal and blocks input to the window \"The document\".");
      }

      [XF] public void when_another_window_covers_what_scrolls_it()
      {
         var button = Read(() => CreateButton(top: 1000));
         Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000))));
         Show("In front");
         GetExceptionMessage(button).Must().Contain("cannot be scrolled: the window \"In front\" covers it at the target position.");
      }
   }

   [XF] public void a_disabled_control_becomes_visible_too()
   {
      var button = Read(() => CreateButton(top: 1000));
      Show("The document", () => CreateViewer(CreateStack(button, CreateSpace(1000))));
      Desktop.Run(() => button.IsEnabled = false);
      Mouse.ScrollIntoView(button);
      IsEntirelyVisible(button).Must().BeTrue();
   }
}
