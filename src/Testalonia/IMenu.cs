namespace Testalonia;

///<summary>A menu, as a person sees and uses it.</summary>
public interface IMenu
{
   ///<summary>The items that are shown, in their order, without separators.</summary>
   IReadOnlyList<IMenuItem> Items { get; }

   ///<summary>Clicks the item with the text <paramref name="text"/>. More texts each click an item in the submenu that the one before opened.</summary>
   ///<param name="text">The text without the underscore that marks an access key.</param>
   ///<param name="submenuTexts">The texts of the items in the submenus.</param>
   ///<exception cref="ImpossibleUserActionException">There is no such item, or it's disabled. The message lists the items that are shown.</exception>
   void Choose(string text, params IReadOnlyList<string> submenuTexts);

   ///<summary>Opens the submenu of the item with the text <paramref name="text"/> by clicking the item, unless it's open.</summary>
   ///<exception cref="ImpossibleUserActionException">There is no such item, it's disabled, or it has no submenu.</exception>
   IMenu OpenSubmenu(string text);
}
