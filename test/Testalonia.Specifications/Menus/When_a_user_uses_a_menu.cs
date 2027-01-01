using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Menus;

public class When_a_user_uses_a_menu : DesktopSpecification
{
   readonly List<string> _chosenItems = [];

   MenuItem CreateItem(string header, params MenuItem[] submenu)
   {
      var item = new MenuItem { Header = header };
      foreach(var it in submenu) item.Items.Add(it);
      if(submenu.Length == 0) item.Click += (_, _) => _chosenItems.Add(header);
      return item;
   }

   List<Control> CreateItems()
   {
      var copy = CreateItem("_Copy");
      copy.InputGesture = new KeyGesture(Key.C, KeyModifiers.Control);
      var cut = CreateItem("Cut");
      cut.IsEnabled = false;
      var wrap = CreateItem("Wrap lines");
      (wrap.ToggleType, wrap.IsChecked) = (MenuItemToggleType.CheckBox, true);
      return [copy, cut, new Separator(), wrap, CreateItem("Move to", CreateItem("Top"), CreateItem("Another place", CreateItem("Here"), CreateItem("There")))];
   }

   void AddItems(ItemCollection items)
   {
      foreach(var it in CreateItems()) items.Add(it);
   }

   MenuFlyout CreateFlyout()
   {
      var menu = new MenuFlyout();
      AddItems(menu.Items);
      return menu;
   }

   ///<summary>The facts that apply to every kind of menu. They have [Fact] instead of [XF], so that each derived class runs them.</summary>
   public abstract class that_is_open : When_a_user_uses_a_menu
   {
      [Fact] public void its_items_are_read_as_they_are_shown() => Desktop.GetOpenMenu().Items.Select(it => (it.Text, it.Shortcut, it.IsEnabled, it.IsChecked)).Must().SequenceEqual(
      [
         ("Copy", "Ctrl+C", true, false),
         ("Cut", null, false, false),
         ("Wrap lines", null, true, true),
         ("Move to", null, true, false)
      ]);

      [Fact] public void choosing_an_item_clicks_it_and_closes_the_menu()
      {
         Desktop.GetOpenMenu().Choose("Copy");
         _chosenItems.Must().SequenceEqual(["_Copy"]);
         Invoking(() => Desktop.GetOpenMenu()).Must().Throw<ImpossibleUserActionException>();
      }

      [Fact] public void an_item_of_its_submenus_can_be_chosen()
      {
         Desktop.GetOpenMenu().Choose("Move to", "Another place", "There");
         _chosenItems.Must().SequenceEqual(["There"]);
      }

      [Fact] public void its_submenu_can_be_read() => Desktop.GetOpenMenu().OpenSubmenu("Move to").Items.Select(it => it.Text).Must().SequenceEqual(["Top", "Another place"]);
   }

   public class of_the_right_mouse_button : that_is_open
   {
      public of_the_right_mouse_button() => Mouse.RightClick(ShowControl("Document", () => new Button { Content = "Text", ContextFlyout = CreateFlyout() }));

      [XF] public void a_disabled_item_cannot_be_chosen() => Invoking(() => Desktop.GetOpenMenu().Choose("Cut")).Must().Throw<ImpossibleUserActionException>()
                                                               .Which.Message.Must().Be("""The item "Cut" of the open menu is disabled. Items shown: "Copy", "Cut" (disabled), "Wrap lines", "Move to".""");

      [XF] public void an_item_that_is_not_there_cannot_be_chosen() => Invoking(() => Desktop.GetOpenMenu().Choose("Paste")).Must().Throw<ImpossibleUserActionException>()
                                                                         .Which.Message.Must().Be("""The open menu has no item "Paste". Items shown: "Copy", "Cut" (disabled), "Wrap lines", "Move to".""");

      [XF] public void an_item_without_a_submenu_opens_none() => Invoking(() => Desktop.GetOpenMenu().OpenSubmenu("Copy")).Must().Throw<ImpossibleUserActionException>();
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class of_the_older_kind_of_Avalonia : that_is_open
   {
      public of_the_older_kind_of_Avalonia() => Mouse.RightClick(ShowControl("Document", () =>
      {
         var menu = new ContextMenu();
         AddItems(menu.Items);
         return new Button { Content = "Text", ContextMenu = menu };
      }));
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class that_a_button_opens : that_is_open
   {
      public that_a_button_opens() => Mouse.Click(ShowControl("Document", () => new Button { Content = "More", Flyout = CreateFlyout() }));
   }

   public class bar_of_a_window : When_a_user_uses_a_menu
   {
      readonly IMenu _menuBar;

      public bar_of_a_window() =>
         _menuBar = Desktop.GetMenu(ShowControl("Document", () => new Menu { Items = { CreateItem("_File", CreateItem("_Open"), CreateItem("Recent", CreateItem("One"), CreateItem("Two"))), CreateItem("_Help", CreateItem("About")) } }));

      [XF] public void its_menus_can_be_read() => _menuBar.Items.Select(it => it.Text).Must().SequenceEqual(["File", "Help"]);

      [XF] public void an_item_of_a_menu_can_be_chosen()
      {
         _menuBar.Choose("File", "Open");
         _chosenItems.Must().SequenceEqual(["_Open"]);
      }

      [XF] public void an_item_of_a_submenu_can_be_chosen()
      {
         _menuBar.Choose("File", "Recent", "Two");
         _chosenItems.Must().SequenceEqual(["Two"]);
      }

      [XF] public void one_can_be_chosen_after_another()
      {
         _menuBar.Choose("File", "Open");
         _menuBar.Choose("Help", "About");
         _chosenItems.Must().SequenceEqual(["_Open", "About"]);
      }

      [XF] public void it_can_be_used_with_the_keyboard()
      {
         Keyboard.Press(PhysicalKey.F, KeyModifiers.Alt);
         Keyboard.Press(PhysicalKey.O);
         _chosenItems.Must().SequenceEqual(["_Open"]);
      }
   }

   public class bar_in_a_flyout : When_a_user_uses_a_menu
   {
      readonly Menu _menuBar;

      public bar_in_a_flyout()
      {
         _menuBar = Read(() => new Menu { Items = { CreateItem("_File", CreateItem("_Open")) } });
         Mouse.Click(ShowControl("Document", () => new Button { Content = "More", Flyout = new Flyout { Content = _menuBar } }));
      }

      [XF] public void it_is_not_the_open_menu() => Invoking(() => Desktop.GetOpenMenu()).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("No menu is open.");

      [XF] public void an_item_of_a_menu_can_be_chosen()
      {
         Desktop.GetMenu(_menuBar).Choose("File", "Open");
         _chosenItems.Must().SequenceEqual(["_Open"]);
      }
   }

   public class with_two_items_of_the_same_text : When_a_user_uses_a_menu
   {
      readonly IMenu _menuBar;

      public with_two_items_of_the_same_text() => _menuBar = Desktop.GetMenu(ShowControl("Document", () => new Menu { Items = { CreateItem("Copy"), CreateItem("_Copy") } }));

      [XF] public void choosing_by_the_text_throws_and_tells_what_to_do() => Invoking(() => _menuBar.Choose("Copy")).Must().Throw<ImpossibleUserActionException>()
                                                                             .Which.Message.Must().Be("""The menu has several items "Copy". Items shown: "Copy", "Copy". To choose one of them, click its IMenuItem.Control.""");

      [XF] public void the_control_of_the_right_one_can_be_clicked()
      {
         Mouse.Click(_menuBar.Items[1].Control);
         _chosenItems.Must().SequenceEqual(["_Copy"]);
      }
   }

   [XF] public void that_is_not_open_it_throws() => Invoking(() => Desktop.GetOpenMenu()).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("No menu is open.");
}
