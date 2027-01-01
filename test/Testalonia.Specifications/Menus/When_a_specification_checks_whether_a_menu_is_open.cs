using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Menus;

public class When_a_specification_checks_whether_a_menu_is_open : DesktopSpecification
{
   static MenuItem CreateItem(string header, params MenuItem[] submenu)
   {
      var item = new MenuItem { Header = header };
      foreach(var it in submenu) item.Items.Add(it);
      return item;
   }

   static Menu CreateMenuBar() => new() { Items = { CreateItem("File", CreateItem("Open")) } };

   ///<summary>The facts that apply to every kind of menu. They have [Fact] instead of [XF], so that each derived class runs them.</summary>
   public abstract class and_one_is : When_a_specification_checks_whether_a_menu_is_open
   {
      [Fact] public void IsMenuOpen_is_true() => Desktop.IsMenuOpen.Must().BeTrue();

      [Fact] public void GetOpenMenu_returns_it() => Desktop.GetOpenMenu().Items.Select(it => it.Text).Must().SequenceEqual(["Copy", "Move to"]);

      [Fact] public void IsMenuOpen_is_still_true_when_a_submenu_of_it_is_open()
      {
         Desktop.GetOpenMenu().OpenSubmenu("Move to");
         Desktop.IsMenuOpen.Must().BeTrue();
      }

      [Fact] public void IsMenuOpen_is_false_after_Escape()
      {
         Keyboard.Press(PhysicalKey.Escape);
         Desktop.IsMenuOpen.Must().BeFalse();
      }

      [Fact] public void IsMenuOpen_is_false_after_an_item_has_been_chosen()
      {
         Desktop.GetOpenMenu().Choose("Copy");
         Desktop.IsMenuOpen.Must().BeFalse();
      }
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class and_a_ContextMenu_is : and_one_is
   {
      public and_a_ContextMenu_is() => Mouse.RightClick(ShowControl("Document", () =>
         new Button { Content = "Text", ContextMenu = new ContextMenu { Items = { CreateItem("Copy"), CreateItem("Move to", CreateItem("Top")) } } }));
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class and_a_MenuFlyout_is : and_one_is
   {
      public and_a_MenuFlyout_is() => Mouse.RightClick(ShowControl("Document", () =>
         new Button { Content = "Text", ContextFlyout = new MenuFlyout { Items = { CreateItem("Copy"), CreateItem("Move to", CreateItem("Top")) } } }));
   }

   ///<summary>The facts that apply whenever no menu is open. They have [Fact] instead of [XF], so that each derived class runs them.</summary>
   public abstract class and_none_is : When_a_specification_checks_whether_a_menu_is_open
   {
      [Fact] public void IsMenuOpen_is_false() => Desktop.IsMenuOpen.Must().BeFalse();

      [Fact] public void GetOpenMenu_throws() => Invoking(() => Desktop.GetOpenMenu()).Must().Throw<ImpossibleUserActionException>().Which.Message.Must().Be("No menu is open.");
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class and_none_has_been_opened : and_none_is
   {
      public and_none_has_been_opened() => ShowControl("Document", () => new Button { Content = "Text", ContextMenu = new ContextMenu { Items = { CreateItem("Copy") } } });
   }

   public class and_the_application_has_prevented_its_ContextMenu_from_opening : and_none_is
   {
      bool _isOpeningCancelled;

      public and_the_application_has_prevented_its_ContextMenu_from_opening() => Mouse.RightClick(ShowControl("Document", () =>
      {
         var menu = new ContextMenu { Items = { CreateItem("Copy") } };
         menu.Opening += (_, it) => it.Cancel = _isOpeningCancelled = true;
         return new Button { Content = "Text", ContextMenu = menu };
      }));

      [XF] public void its_Opening_event_has_been_cancelled() => _isOpeningCancelled.Must().BeTrue();
   }

   ///<summary>The facts that apply to every popup that is not a menu. They have [Fact] instead of [XF], so that each derived class runs them.</summary>
   public abstract class but_another_popup_is : and_none_is
   {
      [Fact] public void the_popup_is_on_the_screen() => Desktop.TopLevels.Must().HaveCount(Desktop.Windows.Count + 1);
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class but_a_drop_down_list_is : but_another_popup_is
   {
      public but_a_drop_down_list_is() => Mouse.Click(ShowControl("Document", () => new ComboBox { Items = { "One", "Two" } }));
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class but_a_tooltip_is : but_another_popup_is
   {
      public but_a_tooltip_is() => Mouse.Hover(ShowControl("Document", () => new Button { Content = "Save", [ToolTip.TipProperty] = "Saves the document" }));
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class but_a_submenu_of_a_menu_bar_is : but_another_popup_is
   {
      public but_a_submenu_of_a_menu_bar_is() => Desktop.GetMenu(ShowControl("Document", CreateMenuBar)).OpenSubmenu("File");
   }

   // ReSharper disable once UnusedMember.Global xUnit runs it: it inherits all its facts, and has none of its own.
   public class but_a_flyout_with_a_menu_bar_is : but_another_popup_is
   {
      public but_a_flyout_with_a_menu_bar_is() => Mouse.Click(ShowControl("Document", () => new Button { Content = "More", Flyout = new Flyout { Content = CreateMenuBar() } }));
   }
}
