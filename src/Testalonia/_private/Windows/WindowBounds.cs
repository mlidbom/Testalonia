using Avalonia;

namespace Testalonia._private.Windows;

///<summary>Where a window is on the screen, and the size of the area inside its frame.</summary>
sealed record WindowBounds(PixelPoint Position, Size ClientSize);
