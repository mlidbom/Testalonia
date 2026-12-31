using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Testalonia._private.Menus;

///<param name="desktop">The desktop that it's on.</param>
///<param name="name">What it's called in messages, such as "the open menu".</param>
///<param name="content">What its items are in.</param>
sealed class ShownMenu(Desktop desktop, string name, Control content) : IMenu
{
   IReadOnlyList<MenuItemSnapshot> Snapshots => desktop.Run<IReadOnlyList<MenuItemSnapshot>>(() => [..content.GetVisualDescendants().OfType<MenuItem>().Where(it => it.IsEffectivelyVisible).Select(MenuItemSnapshot.Of)]);

   public IReadOnlyList<IMenuItem> Items => Snapshots;

   public void Choose(string text, params IReadOnlyList<string> submenuTexts)
   {
      if(submenuTexts.Count == 0) desktop.Mouse.Click(FindEnabledItem(text));
      else OpenSubmenu(text).Choose(submenuTexts[0], [..submenuTexts.Skip(1)]);
   }

   public IMenu OpenSubmenu(string text)
   {
      var item = FindEnabledItem(text);
      if(!desktop.Run(() => item.HasSubMenu)) throw new ImpossibleUserActionException($"The item \"{text}\" of {name} has no submenu.");
      if(!desktop.Run(() => item.IsSubMenuOpen)) desktop.Mouse.Click(item);
      Control? submenu = null;
      desktop.WaitUntil(() => (submenu = desktop.FindSubmenu(item)) is not null, $"the submenu \"{text}\" of {name} was open");
      return new ShownMenu(desktop, $"the submenu \"{text}\"", submenu!);
   }

   MenuItem FindEnabledItem(string text)
   {
      var items = Snapshots;
      var shown = $"It shows {(items.Count == 0 ? "no items" : string.Join(", ", items.Select(it => it.Describe())))}.";
      return items.Where(it => it.Text == text).ToList() switch
      {
         []                              => throw new ImpossibleUserActionException($"{char.ToUpperInvariant(name[0])}{name[1..]} has no item \"{text}\". {shown}"),
         [{ IsEnabled: false }]          => throw new ImpossibleUserActionException($"The item \"{text}\" of {name} is disabled. {shown}"),
         [var item]                      => item.Control,
         _                               => throw new ImpossibleUserActionException($"{char.ToUpperInvariant(name[0])}{name[1..]} has several items \"{text}\". {shown} Click the {nameof(IMenuItem)}.{nameof(IMenuItem.Control)} of the right one.")
      };
   }
}
