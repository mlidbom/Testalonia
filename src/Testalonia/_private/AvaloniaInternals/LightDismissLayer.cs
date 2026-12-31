using Avalonia;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The layer that Avalonia hides from other assemblies, and puts over the content of a window while a menu or a list is open: a click on it closes the menu or the list.</summary>
sealed class LightDismissLayer
{
   const string TypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer";

   readonly Type _type = typeof(Popup).Assembly.GetType(TypeName) ?? throw MissingMember.CreateException($"the type {TypeName}");

   public bool Is(Visual visual) => _type.IsInstanceOfType(visual);
}
