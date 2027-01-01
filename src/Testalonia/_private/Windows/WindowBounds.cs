using Avalonia;

namespace Testalonia._private.Windows;

///<summary>The position of a window on the screen, and the size of its client area.</summary>
sealed record WindowBounds(PixelPoint Position, Size ClientSize);
