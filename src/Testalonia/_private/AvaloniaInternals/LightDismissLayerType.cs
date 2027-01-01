using Avalonia;
using Avalonia.Controls.Primitives;
using Testalonia._private.Popups;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The type of the visual in a <see cref="LightDismissLayer"/>. The type is private API of Avalonia.</summary>
sealed class LightDismissLayerType
{
   const string TypeName = "Avalonia.Controls.Primitives.LightDismissOverlayLayer";

   readonly Type _type = typeof(Popup).Assembly.GetType(TypeName) ?? throw MissingMember.CreateException($"the type {TypeName}");

   public bool IsInstance(Visual visual) => _type.IsInstanceOfType(visual);
}
