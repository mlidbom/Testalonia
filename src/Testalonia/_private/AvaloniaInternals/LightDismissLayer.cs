using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The layer that Avalonia hides from other assemblies, and puts over the content of a window while a menu or a list is open: a click on it closes the menu or the list.</summary>
sealed class LightDismissLayer
{
   const string TypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer";

   readonly Type _type = typeof(Popup).Assembly.GetType(TypeName)
                      ?? throw new NotSupportedException($"This version of Testalonia doesn't work with Avalonia {typeof(Window).Assembly.GetName().Version}: the type {TypeName} is missing. Look for a newer version of Testalonia.");

   public bool Is(Visual visual) => _type.IsInstanceOfType(visual);
}
