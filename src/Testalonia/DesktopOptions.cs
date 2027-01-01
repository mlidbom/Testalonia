using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;

namespace Testalonia;

///<summary>The options of an <see cref="IDesktop"/>.</summary>
public sealed record DesktopOptions
{
   ///<summary>The folder in which screenshots are saved. The default is the folder <c>DesktopScreenshots</c> in <see cref="AppContext.BaseDirectory"/>.</summary>
   public string ScreenshotsFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "DesktopScreenshots");

   ///<summary>PROTOTYPE. Whether the running transitions and animations skip to their end before a screenshot is captured, so that it shows the state after them. The default is false.</summary>
   public bool SkipAnimationsBeforeScreenshots { get; init; }

   ///<summary>
   /// The size of the screen in pixels. The default is 1920 x 1280.<br/>
   /// <c>new DesktopOptions { ScreenSize = new PixelSize(3840, 2160) }</c>
   ///</summary>
   ///<remarks>
   /// The application reads this size from <see cref="TopLevel.Screens"/>. <see cref="Screen.WorkingArea"/> is the entire screen, and <see cref="Screen.Scaling"/> is 1.<br/>
   /// The size determines the size of maximized, full-screen and snapped windows, and the position of the windows and popups that Avalonia places on the screen.<br/>
   /// The mouse pointer stops at the edge of the screen.<br/>
   /// A window or popup that is sized to its content has at most 1920 x 1080 pixels, regardless of this size. On a small screen, such a window can therefore be larger than the screen.
   ///</remarks>
   ///<exception cref="ArgumentOutOfRangeException">The width or the height is not positive.</exception>
   public PixelSize ScreenSize
   {
      get;
      init => field = value is { Width: > 0, Height: > 0 } ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "The width and the height of the screen must be positive.");
   } = new(1920, 1280);
}
