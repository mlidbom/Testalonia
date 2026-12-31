using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Menus;

public class When_a_person_uses_a_menu : DesktopSpecification
{
   readonly List<string> _chosen = [];

   MenuItem Item(string header, params MenuItem[] submenu)
   {
      var item = new MenuItem { Header = header };
      foreach(var it in submenu) item.Items.Add(it);
      if(submenu.Length == 0) item.Click += (_, _) => _chosen.Add(header);
      return item;
   }

   List<Control> CreateItems()
   {
      var copy = Item("_Copy");
      copy.InputGesture = new KeyGesture(Key.C, KeyModifiers.Control);
      var cut = Item("Cut");
      cut.IsEnabled = false;
      var wrap = Item("Wrap lines");
      (wrap.ToggleType, wrap.IsChecked) = (MenuItemToggleType.CheckBox, true);
      return [copy, cut, new Separator(), wrap, Item("Move to", Item("Top"), Item("Another place", Item("Here"), Item("There")))];
   }

   public abstract class that_is_open : When_a_person_uses_a_menu
   {
      protected void the_items_are_as_shown() => Desktop.OpenMenu.Items.Select(it => (it.Text, it.Shortcut, it.IsEnabled, it.IsChecked)).Must().SequenceEqual(
      [
         ("Copy", "Ctrl+C", true, false),
         ("Cut", null, false, false),
         ("Wrap lines", null, true, true),
         ("Move to", null, true, false)
      ]);

      protected void choosing_an_item_clicks_it_and_closes_the_menu()
      {
         Desktop.OpenMenu.Choose("Copy");
         _chosen.Must().SequenceEqual(["_Copy"]);
         Invoking(() => Desktop.OpenMenu).Must().Throw<ImpossibleUserActionException>();
      }

      protected void an_item_of_a_submenu_can_be_chosen()
      {
         Desktop.OpenMenu.Choose("Move to", "Another place", "There");
         _chosen.Must().SequenceEqual(["There"]);
      }

      protected void the_items_of_a_submenu_can_be_read() => Desktop.OpenMenu.OpenSubmenu("Move to").Items.Select(it => it.Text).Must().SequenceEqual(["Top", "Another place"]);
   }

   public class of_the_right_mouse_button : that_is_open
   {
      public of_the_right_mouse_button()
      {
         var window = Show("Document", () =>
         {
            var menu = new MenuFlyout();
            foreach(var it in CreateItems()) menu.Items.Add(it);
            return new Button { Content = "Text", ContextFlyout = menu };
         });
         Mouse.RightClick(Read(() => (Control)window.Content!));
      }

      [XF] public void its_items_are_read_as_they_are_shown() => the_items_are_as_shown();
      [XF] public void an_item_can_be_chosen() => choosing_an_item_clicks_it_and_closes_the_menu();
      [XF] public void an_item_of_its_submenus_can_be_chosen() => an_item_of_a_submenu_can_be_chosen();
      [XF] public void its_submenu_can_be_read() => the_items_of_a_submenu_can_be_read();

      [XF] public void a_disabled_item_cannot_be_chosen() => Invoking(() => Desktop.OpenMenu.Choose("Cut")).Must().Throw<ImpossibleUserActionException>()
                                                               .Which.Message.Must().Be("""The item "Cut" of the open menu is disabled. It shows "Copy", "Cut" (disabled), "Wrap lines", "Move to".""");

      [XF] public void an_item_that_is_not_there_cannot_be_chosen() => Invoking(() => Desktop.OpenMenu.Choose("Paste")).Must().Throw<ImpossibleUserActionException>()
                                                                         .Which.Message.Must().Be("""The open menu has no item "Paste". It shows "Copy", "Cut" (disabled), "Wrap lines", "Move to".""");

      [XF] public void an_item_without_a_submenu_opens_none() => Invoking(() => Desktop.OpenMenu.OpenSubmenu("Copy")).Must().Throw<ImpossibleUserActionException>();
   }

   public class of_the_older_kind_of_Avalonia : that_is_open
   {
      public of_the_older_kind_of_Avalonia()
      {
         var window = Show("Document", () =>
         {
            var menu = new ContextMenu();
            foreach(var it in CreateItems()) menu.Items.Add(it);
            return new Button { Content = "Text", ContextMenu = menu };
         });
         Mouse.RightClick(Read(() => (Control)window.Content!));
      }

      [XF] public void its_items_are_read_as_they_are_shown() => the_items_are_as_shown();
      [XF] public void an_item_can_be_chosen() => choosing_an_item_clicks_it_and_closes_the_menu();
      [XF] public void an_item_of_its_submenus_can_be_chosen() => an_item_of_a_submenu_can_be_chosen();
   }

   public class that_a_button_opens : that_is_open
   {
      public that_a_button_opens()
      {
         var window = Show("Document", () =>
         {
            var menu = new MenuFlyout();
            foreach(var it in CreateItems()) menu.Items.Add(it);
            return new Button { Content = "More", Flyout = menu };
         });
         Mouse.Click(Read(() => (Control)window.Content!));
      }

      [XF] public void an_item_can_be_chosen() => choosing_an_item_clicks_it_and_closes_the_menu();
      [XF] public void an_item_of_its_submenus_can_be_chosen() => an_item_of_a_submenu_can_be_chosen();
   }

   public class bar_of_a_window : When_a_person_uses_a_menu
   {
      readonly IMenu _menuBar;

      public bar_of_a_window()
      {
         var window = Show("Document", () => new Menu { Items = { Item("_File", Item("_Open"), Item("Recent", Item("One"), Item("Two"))), Item("_Help", Item("About")) } });
         _menuBar = Desktop.GetMenu(Read(() => (Menu)window.Content!));
      }

      [XF] public void its_menus_can_be_read() => _menuBar.Items.Select(it => it.Text).Must().SequenceEqual(["File", "Help"]);

      [XF] public void an_item_of_a_menu_can_be_chosen()
      {
         _menuBar.Choose("File", "Open");
         _chosen.Must().SequenceEqual(["_Open"]);
      }

      [XF] public void an_item_of_a_submenu_can_be_chosen()
      {
         _menuBar.Choose("File", "Recent", "Two");
         _chosen.Must().SequenceEqual(["Two"]);
      }

      [XF] public void one_can_be_chosen_after_another()
      {
         _menuBar.Choose("File", "Open");
         _menuBar.Choose("Help", "About");
         _chosen.Must().SequenceEqual(["_Open", "About"]);
      }

      [XF] public void it_can_be_used_with_the_keyboard()
      {
         Keyboard.Press(PhysicalKey.F, KeyModifiers.Alt);
         Keyboard.Press(PhysicalKey.O);
         _chosen.Must().SequenceEqual(["_Open"]);
      }
   }

   [XF] public void that_is_not_open_it_throws() => Invoking(() => Desktop.OpenMenu).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("No menu is open.");
}
