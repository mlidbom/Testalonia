using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.Popups;

///<summary>A menu, a list, a tooltip or another popup that is open.</summary>
///<param name="Popup">The popup.</param>
///<param name="Root">The window of its own that it's shown in.</param>
///<param name="Parent">What it's shown over: a window, or the <see cref="Root"/> of another popup.</param>
sealed record OpenPopup(Popup Popup, PopupRoot Root, TopLevel? Parent);
