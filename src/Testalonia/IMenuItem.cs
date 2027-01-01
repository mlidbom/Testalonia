using Avalonia.Controls;

namespace Testalonia;

///<summary>The state of a menu item at the time when <see cref="IMenu.Items"/> was read.</summary>
public interface IMenuItem
{
   ///<summary>The displayed text, without the underscore that marks an access key.</summary>
   string Text { get; }

   ///<summary>The displayed keyboard shortcut, such as <c>Ctrl+S</c>. Null when the item has none.</summary>
   string? Shortcut { get; }

   ///<summary>Whether the item is enabled.</summary>
   bool IsEnabled { get; }

   ///<summary>Whether the item is checked.</summary>
   bool IsChecked { get; }

   ///<summary>The Avalonia control of the item, which provides its other properties.</summary>
   MenuItem Control { get; }
}
