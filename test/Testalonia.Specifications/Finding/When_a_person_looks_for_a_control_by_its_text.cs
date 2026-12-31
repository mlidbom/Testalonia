using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_by_its_text : DesktopSpecification
{
   ///<summary>Shows a window with the control among others, and returns the control.</summary>
   static TControl ShowAmongOthers<TControl>(Func<TControl> create, string title = "The document", PixelPoint position = default) where TControl : Control
   {
      TControl? control = null;
      Show(title, () => new StackPanel { Children = { new Button { Content = "Save as" }, (control = create()), new Button { Content = "Cancel" } } }, position);
      return control!;
   }

   static string GetRefusal(Action find) => Invoking(find).Must().Throw<ImpossibleUserActionException>().Which.Message;

   public class that_it_shows : When_a_person_looks_for_a_control_by_its_text
   {
      [XF] public void it_is_found()
      {
         var save = ShowAmongOthers(() => new Button { Content = "Save" });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_by_the_text_without_the_underscore_of_its_access_key()
      {
         var save = ShowAmongOthers(() => new Button { Content = "_Save" });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_when_the_text_is_beside_an_icon_in_it()
      {
         var save = ShowAmongOthers(() => new Button { Content = new StackPanel { Children = { new Rectangle { Width = 10, Height = 10 }, new TextBlock { Text = "Save" } } } });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_when_the_text_has_several_formats()
      {
         var text = ShowAmongOthers(() => new TextBlock { Inlines = [new Run("Saved "), new Bold { Inlines = { new Run("now") } }] });
         Desktop.Find<TextBlock>("Saved now").Must().ReferenceEqual(text);
      }

      [XF] public void it_is_found_when_its_type_is_derived_from_the_wanted_one()
      {
         var bold = ShowAmongOthers(() => new ToggleButton { Content = "Bold" });
         Desktop.Find<Button>("Bold").Must().ReferenceEqual(bold);
      }

      [XF] public void it_is_found_when_it_is_disabled()
      {
         var save = ShowAmongOthers(() => new Button { Content = "Save", IsEnabled = false });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_when_it_is_scrolled_out_of_sight()
      {
         Button? save = null;
         Show("Long", () => new ScrollViewer { Content = save = new Button { Content = "Save", Margin = new Thickness(0, 2000, 0, 0) } });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save!);
      }

      [XF] public void it_is_found_in_what_the_specification_has_just_changed()
      {
         var window = Show("The document");
         Desktop.Run(() => window.Content = new Button { Content = "Save" });
         Desktop.Find<Button>("Save");
      }

      [XF] public void a_window_is_found_by_its_title()
      {
         var window = Show("The document");
         Desktop.Find<Window>("The document").Must().ReferenceEqual(window);
      }
   }

   public class of_which_it_shows_several : When_a_person_looks_for_a_control_by_its_text
   {
      public of_which_it_shows_several() =>
         Show("Dictionary", () => new ListBox { Items = { CreateRow("inu", "dog"), CreateRow("neko", "cat") } });

      static ListBoxItem CreateRow(string word, string translation) => new() { Content = new StackPanel { Children = { new TextBlock { Text = word }, new TextBlock { Text = translation } } } };

      [XF] public void it_is_found_by_each_of_them() => Desktop.Find<ListBoxItem>("neko").Must().ReferenceEqual(Desktop.Find<ListBoxItem>("cat"));
      [XF] public void it_is_found_by_all_of_them() => Desktop.Find<ListBoxItem>("neko cat").Must().ReferenceEqual(Desktop.Find<ListBoxItem>("cat"));
      [XF] public void it_is_not_found_by_a_part_of_one() => GetRefusal(() => Desktop.Find<ListBoxItem>("nek")).Must().Be("No ListBoxItem \"nek\" is shown. These are: \"inu dog\", \"neko cat\".");
   }

   public class and_it_is_in_another_of_its_kind : When_a_person_looks_for_a_control_by_its_text
   {
      public and_it_is_in_another_of_its_kind() => Show("Tree", () => new TreeView
      {
         ItemsSource = new[] { new Node("Fruit", new Node("Apple"), new Node("Pear")) },
         ItemTemplate = new FuncTreeDataTemplate<Node>((node, _) => new TextBlock { Text = node.Name }, node => node.Children)
      });

      sealed record Node(string Name, params IReadOnlyList<Node> Children);

      [XF] public void each_is_found_only_by_its_own_text()
      {
         var fruit = Desktop.Find<TreeViewItem>("Fruit");
         Desktop.Run(() => fruit.IsExpanded = true);
         var apple = Desktop.Find<TreeViewItem>("Apple");
         Desktop.Find<TreeViewItem>("Fruit").Must().ReferenceEqual(fruit);
         Read(() => ((Node)apple.DataContext!).Name).Must().Be("Apple");
      }
   }

   public class and_it_shows_only_an_icon : When_a_person_looks_for_a_control_by_its_text
   {
      [XF] public void it_is_found_by_its_tooltip()
      {
         var save = ShowAmongOthers(() => new Button { Content = new Rectangle { Width = 10, Height = 10 }, [ToolTip.TipProperty] = "Save" });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_by_a_text_in_its_tooltip()
      {
         var save = ShowAmongOthers(() => new Button { Content = new Rectangle { Width = 10, Height = 10 }, [ToolTip.TipProperty] = new TextBlock { Text = "Save" } });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_by_its_name_for_screen_readers()
      {
         var save = ShowAmongOthers(() => new Button { Content = new Rectangle { Width = 10, Height = 10 }, [AutomationProperties.NameProperty] = "Save" });
         Desktop.Find<Button>("Save").Must().ReferenceEqual(save);
      }

      [XF] public void it_is_found_by_its_tooltip_when_the_icon_is_a_character()
      {
         var close = ShowAmongOthers(() => new Button { Content = "×", [ToolTip.TipProperty] = "Close" });
         Desktop.Find<Button>("Close").Must().ReferenceEqual(close);
         Desktop.Find<Button>("×").Must().ReferenceEqual(close);
      }
   }

   public class and_only_the_tooltip_of_one_that_shows_words_is_that_text : When_a_person_looks_for_a_control_by_its_text
   {
      public and_only_the_tooltip_of_one_that_shows_words_is_that_text() => ShowAmongOthers(() => new Button { Content = "Save all", [ToolTip.TipProperty] = "Save" });

      [XF] public void it_is_not_found() => GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. These are: \"Save as\", \"Save all\", \"Cancel\".");
   }

   public class and_it_is_a_text_box : When_a_person_looks_for_a_control_by_its_text
   {
      readonly TextBox _name;

      public and_it_is_a_text_box()
      {
         _name = ShowAmongOthers(() => new TextBox { [AutomationProperties.NameProperty] = "Name" });
         Mouse.Click(_name);
         Keyboard.Type("Anna");
      }

      [XF] public void it_is_found_by_its_name_for_screen_readers_whatever_is_typed_in_it() => Desktop.Find<TextBox>("Name").Must().ReferenceEqual(_name);
      [XF] public void it_is_not_found_by_what_is_typed_in_it() => GetRefusal(() => Desktop.Find<TextBox>("Anna")).Must().Be("No TextBox \"Anna\" is shown. These are: \"Name\".");
   }

   public class and_it_is_not_in_the_window_itself : When_a_person_looks_for_a_control_by_its_text
   {
      [XF] public void it_is_found_in_an_open_menu()
      {
         var copy = Read(() => new MenuItem { Header = "_Copy", InputGesture = new KeyGesture(Key.C, KeyModifiers.Control) });
         Mouse.RightClick(ShowAmongOthers(() => new Button { Content = "Save", ContextFlyout = new MenuFlyout { Items = { copy } } }));
         Desktop.Find<MenuItem>("Copy").Must().ReferenceEqual(copy);
      }

      [XF] public void it_is_found_in_an_open_list()
      {
         var comboBox = ShowAmongOthers(() => new ComboBox { Items = { "One", "Two" } });
         Mouse.Click(comboBox);
         Mouse.Click(Desktop.Find<ComboBoxItem>("Two"));
         Read(() => comboBox.SelectedItem).Must().Be("Two");
      }

      [XF] public void it_is_found_in_a_dialog()
      {
         var owner = Show("The document");
         var yes = Read(() => new Button { Content = "Yes" });
         Desktop.Run(() => { _ = new Window { Title = "Discard changes?", Content = yes }.ShowDialog(owner); });
         Desktop.Find<Button>("Yes").Must().ReferenceEqual(yes);
      }
   }

   public class and_it_is_not_shown : When_a_person_looks_for_a_control_by_its_text
   {
      [XF] public void the_exception_lists_the_others_of_its_kind()
      {
         ShowAmongOthers(() => new Button());
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. These are: \"Save as\", \"Cancel\", 1 without a text.");
      }

      [XF] public void the_exception_tells_when_there_is_no_other_of_its_kind()
      {
         Show("The document");
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. No other Button is shown either.");
      }

      [XF] public void it_is_not_found_when_it_is_hidden()
      {
         ShowAmongOthers(() => new Border { IsVisible = false, Child = new Button { Content = "Save" } });
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. These are: \"Save as\", \"Cancel\".");
      }

      [XF] public void it_is_not_found_in_a_minimized_window()
      {
         Desktop.GetFrame(Read(() => (Window)TopLevel.GetTopLevel(ShowAmongOthers(() => new Button { Content = "Save" }))!)).ClickMinimizeButton();
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("No Button \"Save\" is shown. No other Button is shown either.");
      }

      [XF] public void only_the_first_fifty_others_are_listed()
      {
         Show("Many", () => new ItemsControl { ItemsSource = Enumerable.Range(1, 60).Select(it => new Button { Content = $"{it}" }).ToList() });
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().EndWith("\"49\", \"50\", 10 more.");
      }
   }

   public class and_two_windows_have_one : When_a_person_looks_for_a_control_by_its_text
   {
      readonly Button _first = ShowAmongOthers(() => new Button { Content = "Save" }, "First");
      readonly Button _second = ShowAmongOthers(() => new Button { Content = "Save", ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } } }, "Second", new PixelPoint(800, 0));

      static Window GetWindow(Button button) => Read(() => (Window)TopLevel.GetTopLevel(button)!);

      [XF] public void the_exception_tells_to_look_only_in_the_right_window() =>
         GetRefusal(() => Desktop.Find<Button>("Save")).Must().Be("The Button \"Save\" is shown 2 times. Find the right one with Avalonia's own methods, such as GetVisualDescendants, or look only in the window that it's in.");

      [XF] public void it_is_found_in_the_window_that_is_told()
      {
         Desktop.Find<Button>("Save", GetWindow(_first)).Must().ReferenceEqual(_first);
         Desktop.Find<Button>("Save", GetWindow(_second)).Must().ReferenceEqual(_second);
      }

      [XF] public void it_is_found_in_a_menu_over_the_window_that_is_told()
      {
         Mouse.RightClick(_second);
         Desktop.Find<MenuItem>("Copy", GetWindow(_second));
         GetRefusal(() => Desktop.Find<MenuItem>("Copy", GetWindow(_first))).Must().Be("No MenuItem \"Copy\" is shown in the window \"First\". No other MenuItem is shown either.");
      }

      [XF] public void the_exception_tells_when_the_window_that_is_told_is_minimized()
      {
         Desktop.GetFrame(GetWindow(_first)).ClickMinimizeButton();
         GetRefusal(() => Desktop.Find<Button>("Save", GetWindow(_first))).Must().Be("Nothing can be found in the window \"First\": it isn't on the screen, because it's closed, hidden or minimized.");
      }
   }
}
