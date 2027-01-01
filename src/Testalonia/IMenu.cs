namespace Testalonia;

///<summary>A menu that is shown, such as a context menu, a menu bar or a submenu.</summary>
public interface IMenu
{
   ///<summary>The items that are shown, in display order, without separators.</summary>
   IReadOnlyList<IMenuItem> Items { get; }

   ///<summary>
   /// Clicks the item with the text <paramref name="text"/>.<br/>
   /// With <paramref name="submenuTexts"/>, opens the submenu of that item, and the submenu of the item with each further text except the last. Then clicks the item with the last text.
   ///</summary>
   ///<param name="text">The text of the item, without the underscore that marks an access key.</param>
   ///<param name="submenuTexts">The texts of the items in the submenus, one for each level.</param>
   ///<exception cref="ImpossibleUserActionException">
   /// For one of the texts, there is no item, there are several items, or the item is disabled. The message lists the items that are shown.<br/>
   /// Also thrown when an item before the last has no submenu.
   ///</exception>
   ///<exception cref="TimeoutException">A submenu did not open within 30 seconds.</exception>
   void Choose(string text, params IReadOnlyList<string> submenuTexts);

   ///<summary>Opens the submenu of the item with the text <paramref name="text"/>. Clicks the item, unless the submenu is already open.</summary>
   ///<param name="text">The text of the item, without the underscore that marks an access key.</param>
   ///<returns>The submenu.</returns>
   ///<exception cref="ImpossibleUserActionException">There is no such item, there are several, or the item is disabled or has no submenu.</exception>
   ///<exception cref="TimeoutException">The submenu did not open within 30 seconds.</exception>
   IMenu OpenSubmenu(string text);
}
