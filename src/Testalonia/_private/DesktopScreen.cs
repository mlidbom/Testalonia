using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Windows;

namespace Testalonia._private;

///<summary>
/// The screen of the desktop. Its working area is the entire screen, because the desktop displays no taskbar.<br/>
/// Avalonia's headless platform has no option for the size of the screen, and creates a separate <see cref="Screen"/> for each <see cref="TopLevel"/>.
///</summary>
sealed class DesktopScreen(PixelSize size)
{
   readonly ScreenMembers _screenMembers = new();
   readonly PixelRect _bounds = new(size);

   ///<summary>
   /// The positions that the mouse pointer can reach: the screen, and the thickness of a border to the left of it and above it.<br/>
   /// The client area of a maximized window begins there, because the headless platform places it where the frame of the window begins. On Windows, all of it is on the screen.
   ///</summary>
   public PixelRect MouseArea { get; } = new(new PixelPoint(-FrameMetrics.ResizeBorderThickness, -FrameMetrics.ResizeBorderThickness), new PixelPoint(size.Width, size.Height));

   ///<summary>The reason why a mouse action at a position outside <see cref="MouseArea"/> is impossible, for an exception message.</summary>
   public string OutsideReason => $"it is outside the screen at the target position. The mouse pointer stops at the edge of the screen, whose size is {_bounds.Size}. Move the window first, or specify another size with {nameof(DesktopOptions)}.{nameof(DesktopOptions.ScreenSize)}.";

   ///<summary>The position at which the mouse pointer stops when the user moves it to <paramref name="position"/>.</summary>
   public PixelPoint StopAtEdge(PixelPoint position) => new(Math.Clamp(position.X, MouseArea.X, MouseArea.Right - 1), Math.Clamp(position.Y, MouseArea.Y, MouseArea.Bottom - 1));

   ///<summary>Gives the <see cref="Screen"/> of <paramref name="topLevel"/> the size of this screen.</summary>
   public void ApplyTo(TopLevel topLevel)
   {
      foreach(var screen in topLevel.Screens?.All ?? [])
      {
         _screenMembers.SetBounds(screen, _bounds);
         _screenMembers.SetWorkingArea(screen, _bounds);
      }
   }
}
