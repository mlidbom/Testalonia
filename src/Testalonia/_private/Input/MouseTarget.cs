using Avalonia;
using Avalonia.Controls;

namespace Testalonia._private.Input;

///<summary>A point that the mouse can reach.</summary>
///<param name="TopLevel">The window or popup.</param>
///<param name="Point">Where in it.</param>
sealed record MouseTarget(TopLevel TopLevel, Point Point);
