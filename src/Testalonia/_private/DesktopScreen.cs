using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;

namespace Testalonia._private;

///<summary>
/// The screen of the desktop. Its working area is the entire screen, because the desktop displays no taskbar.<br/>
/// Avalonia's headless platform has no option for the size of the screen, and creates a separate <see cref="Screen"/> for each <see cref="TopLevel"/>.
///</summary>
sealed class DesktopScreen(PixelSize size)
{
   readonly ScreenMembers _screenMembers = new();
   readonly PixelRect _bounds = new(size);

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
