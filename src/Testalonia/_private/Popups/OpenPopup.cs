using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.Popups;

///<summary>An open popup, such as a menu, a drop-down list or a tooltip.</summary>
///<param name="Popup">The popup.</param>
///<param name="Root">The top level of the popup.</param>
///<param name="Parent">The top level over which the popup is open: a window, or the <see cref="Root"/> of another popup.</param>
sealed record OpenPopup(Popup Popup, PopupRoot Root, TopLevel? Parent);
