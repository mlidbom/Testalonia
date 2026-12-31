using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Testalonia._private.Menus;

sealed record MenuItemSnapshot(string Text, string? Shortcut, bool IsEnabled, bool IsChecked, MenuItem Control) : IMenuItem
{
   public static MenuItemSnapshot Of(MenuItem item) => new(GetText(item), item.InputGesture is {} gesture ? PlatformKeyGestureConverter.ToPlatformString(gesture) : null, item.IsEffectivelyEnabled, item.IsChecked, item);

   ///<summary>As a person reads it in the message of an exception.</summary>
   public string Describe() => IsEnabled ? $"\"{Text}\"" : $"\"{Text}\" (disabled)";

   static string GetText(MenuItem item) =>
      item.Header is string header
         ? WithoutAccessKey(header)
         : string.Join(" ", item.GetVisualDescendants().OfType<TextBlock>().Where(it => it.IsEffectivelyVisible && it.Name != "PART_InputGestureText").Select(it => it.Text));

   ///<summary>An underscore marks the character after it as the access key. Two of them are shown as one.</summary>
   static string WithoutAccessKey(string header)
   {
      const string shownUnderscore = "\u0001";
      return header.Replace("__", shownUnderscore, StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal).Replace(shownUnderscore, "_", StringComparison.Ordinal);
   }
}
