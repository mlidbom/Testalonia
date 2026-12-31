using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Testalonia._private.Popups;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Menus;

///<remarks>
/// <see cref="Choose"/> and <see cref="OpenSubmenu"/> are each executed in one <see cref="IDesktop.Run(Action)"/>. In several, an exception that the application throws because of one step would be<br/>
/// thrown by the next in an <see cref="EarlierUnhandledException"/>, which is only for exceptions from before the call.
///</remarks>
///<param name="desktop">The desktop that it's on.</param>
///<param name="popups">The popups that are open there, in which its submenus open.</param>
///<param name="name">What it's called in messages, such as "the open menu".</param>
///<param name="content">What its items are in.</param>
sealed class ShownMenu(IDesktop desktop, OpenPopups popups, string name, Control content) : IMenu
{
   IReadOnlyList<MenuItemSnapshot> Snapshots => desktop.Run<IReadOnlyList<MenuItemSnapshot>>(() => [..content.GetVisualDescendants().OfType<MenuItem>().Where(it => it.IsEffectivelyVisible).Select(MenuItemSnapshot.From)]);

   public IReadOnlyList<IMenuItem> Items => Snapshots;

   ///<summary>The menu that is open. The one that was opened last, if there are several. Null when there is none.</summary>
   public static ShownMenu? FindOpen(IDesktop desktop, OpenPopups popups) =>
      popups.All.Select(it => it.Root.GetVisualDescendants().OfType<MenuBase>().FirstOrDefault()).LastOrDefault(it => it is not null) is {} menu
         ? new ShownMenu(desktop, popups, "the open menu", menu)
         : null;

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

   ///<summary>What the items of the submenu of <paramref name="item"/> are in. Null until it's open, and its items have their places.</summary>
   PopupRoot? FindOpenSubmenu(MenuItem item)
   {
      var root = popups.All.FirstOrDefault(it => it.Popup.TemplatedParent == item)?.Root;
      return root is not null && root.GetVisualDescendants().OfType<MenuItem>().Any(it => it.Bounds.Height > 0) ? root : null;
   }

   ///<exception cref="ImpossibleUserActionException">A person couldn't choose it.</exception>
   MenuItem GetEnabledItem(string text)
   {
      var items = Snapshots;
      return items.Where(it => it.Text == text).ToList() switch
      {
         [{ IsEnabled: true } item] => item.Control,
         [_]                        => throw Impossible($"The item \"{text}\" of {name} is disabled."),
         []                         => throw Impossible($"{name.Capitalize()} has no item \"{text}\"."),
         _                          => throw Impossible($"{name.Capitalize()} has several items \"{text}\".", $" Click the {nameof(IMenuItem)}.{nameof(IMenuItem.Control)} of the right one.")
      };

      ImpossibleUserActionException Impossible(string reason, string advice = "") => new($"{reason} It shows {(items.Count == 0 ? "no items" : string.Join(", ", items.Select(it => it.Describe())))}.{advice}");
   }
}
