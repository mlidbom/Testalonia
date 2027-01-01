using Avalonia;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The type of the layer that Avalonia places over the content of a window while a menu or drop-down list is open. A click on the layer closes the menu or list. The type is private API of Avalonia.</summary>
sealed class LightDismissLayerType
{
   const string TypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer";

   readonly Type _type = typeof(Popup).Assembly.GetType(TypeName) ?? throw MissingMember.CreateException($"the type {TypeName}");

   public bool IsInstance(Visual visual) => _type.IsInstanceOfType(visual);
}
