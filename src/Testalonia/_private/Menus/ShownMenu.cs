using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Testalonia._private.Popups;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Menus;

///<remarks>
/// <see cref="Choose"/> and <see cref="OpenSubmenu"/> each execute all their steps in one call of <see cref="IDesktop.Run(Action)"/>. With a call for each step, an exception that the application throws because of one step<br/>
/// would be thrown by the next step in an <see cref="EarlierUnhandledException"/>, which is only for exceptions that were thrown before the call.
///</remarks>
///<param name="desktop">The desktop on which the menu is shown.</param>
///<param name="popups">The open popups of the desktop, which include the open submenus.</param>
///<param name="name">The name of the menu in exception messages, such as "the open menu".</param>
///<param name="content">The control that contains the items.</param>
sealed class ShownMenu(IDesktop desktop, OpenPopups popups, string name, Control content) : IMenu
{
   IReadOnlyList<MenuItemSnapshot> Snapshots => desktop.Run<IReadOnlyList<MenuItemSnapshot>>(() => [..content.GetVisualDescendants().OfType<MenuItem>().Where(it => it.IsEffectivelyVisible).Select(MenuItemSnapshot.From)]);

   public IReadOnlyList<IMenuItem> Items => Snapshots;

   ///<summary>The context menu or menu flyout that is open. When several are open, the one that was opened last. Null when none is open.</summary>
   public static ShownMenu? FindOpenMenu(IDesktop desktop, OpenPopups popups) =>
      popups.All.Select(it => FindContextMenuOrMenuFlyout(it.Root)).LastOrDefault(it => it is not null) is {} menu
         ? new ShownMenu(desktop, popups, "the open menu", menu)
         : null;

   ///<summary>The context menu or menu flyout that <paramref name="popup"/> shows. Null when it shows something else, such as a <see cref="Flyout"/>, also when that contains a <see cref="Menu"/>, which is a menu bar.</summary>
   static MenuBase? FindContextMenuOrMenuFlyout(PopupRoot popup) => popup.GetVisualDescendants().OfType<MenuBase>().FirstOrDefault(it => it is not Menu);

   public void Choose(string text, params IReadOnlyList<string> submenuTexts) => desktop.Run(() =>
   {
      if(submenuTexts.Count == 0) desktop.Mouse.Click(GetEnabledItem(text));
      else OpenSubmenu(text).Choose(submenuTexts[0], [..submenuTexts.Skip(1)]);
   });

   public IMenu OpenSubmenu(string text) => desktop.Run(() =>
   {
      var item = GetEnabledItem(text);
      if(!item.HasSubMenu) throw new ImpossibleUserActionException($"The item \"{text}\" of {name} has no submenu.");
      if(!item.IsSubMenuOpen) desktop.Mouse.Click(item);
      Control? submenu = null;
      desktop.WaitUntil(() => (submenu = FindOpenSubmenu(item)) is not null, $"the submenu \"{text}\" of {name} was open");
      return new ShownMenu(desktop, popups, $"the submenu \"{text}\"", submenu!);
   });

   ///<summary>The root of the popup that contains the submenu of <paramref name="item"/>. Null until the submenu is open and its items are laid out.</summary>
   PopupRoot? FindOpenSubmenu(MenuItem item)
   {
      var root = popups.All.FirstOrDefault(it => it.Popup.TemplatedParent == item)?.Root;
      return root is not null && root.GetVisualDescendants().OfType<MenuItem>().Any(it => it.Bounds.Height > 0) ? root : null;
   }

   ///<exception cref="ImpossibleUserActionException">There is no such item, there are several, or the item is disabled.</exception>
   MenuItem GetEnabledItem(string text)
   {
      var items = Snapshots;
      return items.Where(it => it.Text == text).ToList() switch
      {
         [{ IsEnabled: true } item] => item.Control,
         [_]                        => throw CreateImpossibleUserActionException($"The item \"{text}\" of {name} is disabled."),
         []                         => throw CreateImpossibleUserActionException($"{name.Capitalize()} has no item \"{text}\"."),
         _                          => throw CreateImpossibleUserActionException($"{name.Capitalize()} has several items \"{text}\".", $" To choose one of them, click its {nameof(IMenuItem)}.{nameof(IMenuItem.Control)}.")
      };

      ImpossibleUserActionException CreateImpossibleUserActionException(string reason, string advice = "") => new($"{reason} Items shown: {(items.Count == 0 ? "none" : string.Join(", ", items.Select(it => it.Describe())))}.{advice}");
   }
}
