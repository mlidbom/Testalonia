using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.AvaloniaBX.ControlsBX;

namespace Testalonia._private.Menus;

sealed record MenuItemSnapshot(string Text, string? Shortcut, bool IsEnabled, bool IsChecked, MenuItem Control) : IMenuItem
{
   public static MenuItemSnapshot From(MenuItem item) => new(GetText(item), item.InputGesture is {} gesture ? PlatformKeyGestureConverter.ToPlatformString(gesture) : null, item.IsEffectivelyEnabled, item.IsChecked, item);

   public string Describe() => IsEnabled ? $"\"{Text}\"" : $"\"{Text}\" (disabled)";

   static string GetText(MenuItem item) =>
      item.Header is string header
         ? header.RemoveAccessKeyMarker()
         : item.VisibleTextBlocks.Where(it => it.Name != "PART_InputGestureText").JoinDisplayedTexts();
}
