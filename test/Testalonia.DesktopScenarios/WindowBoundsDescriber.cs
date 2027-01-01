using Avalonia;
using Avalonia.Controls;

namespace Testalonia.DesktopScenarios;

///<summary>Describes the position and size of a window in terms that do not depend on the size of the screen.</summary>
sealed class WindowBoundsDescriber(Window window, PixelPoint startPosition, Size startSize)
{
   ///<summary>The maximum difference at which a position or size is still considered equal to that of a part of the screen. The frame of a window causes the difference.</summary>
   const double ScreenTolerance = 20;

   ///<summary>The position of a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   public bool IsAsAtStart => window.Position == startPosition && IsAlmost(window.ClientSize, startSize);

   public string Describe() => $"{DescribePosition(window.Position)}, {DescribeSize(window.ClientSize)}";

   public string DescribePosition(PixelPoint position)
   {
      if(position == startPosition) return "where it started";
      if(position == OffScreen) return "off the screen";
      if(IsRightHalfOfScreen(position)) return "to the right half of the screen";
      return IsCornerOfScreen(position) ? "to the corner of the screen" : $"to {position}";
   }

   public string DescribeSize(Size size)
   {
      if(IsAlmost(size, startSize)) return "as large as at the start";
      if(size is { Width: < 1 } or { Height: < 1 }) return "without a size";
      if(window.WindowState == WindowState.FullScreen && IsAlmost(size, window.Screens.Primary!.Bounds.Size.ToSize(window.RenderScaling))) return "as large as the whole screen";
      if(FillsWorkingArea(size, columns: 2)) return "as large as half of the screen";
      return FillsWorkingArea(size) ? "as large as the screen" : $"{Math.Round(size.Width)} x {Math.Round(size.Height)}";
   }

   public static bool IsAlmost(Size size, Size other) => Math.Abs(size.Width - other.Width) < 2 && Math.Abs(size.Height - other.Height) < 2;

   bool IsCornerOfScreen(PixelPoint position) => window.Screens.Primary is {} screen
                                              && Math.Abs(position.X - screen.WorkingArea.X) < ScreenTolerance
                                              && Math.Abs(position.Y - screen.WorkingArea.Y) < ScreenTolerance;

   bool IsRightHalfOfScreen(PixelPoint position) => window.Screens.Primary is {} screen
                                                 && Math.Abs(position.X - screen.WorkingArea.Center.X) < ScreenTolerance
                                                 && Math.Abs(position.Y - screen.WorkingArea.Y) < ScreenTolerance;

   ///<summary>Whether <paramref name="size"/> is the size of a maximized window, or of a window that is snapped to one of <paramref name="columns"/> columns. The title bar occupies a part of the height.</summary>
   bool FillsWorkingArea(Size size, int columns = 1)
   {
      const double maxTitleBar = 60;
      var workingArea = window.Screens.Primary!.WorkingArea.Size.ToSize(window.RenderScaling);
      return Math.Abs(size.Width - workingArea.Width / columns) < ScreenTolerance && workingArea.Height - size.Height is > -ScreenTolerance and < maxTitleBar;
   }
}
