using Avalonia;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaInternals;

///<summary>Identifies the layer that Avalonia places over the content of a window while a menu or drop-down list is open. A click on the layer closes the menu or list. The type of the layer is private API of Avalonia.</summary>
sealed class LightDismissLayer
{
   const string TypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer";

   readonly Type _type = typeof(Popup).Assembly.GetType(TypeName) ?? throw MissingMember.CreateException($"the type {TypeName}");

   public bool Is(Visual visual) => _type.IsInstanceOfType(visual);
}
