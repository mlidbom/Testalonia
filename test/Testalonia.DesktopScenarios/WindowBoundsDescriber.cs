using Avalonia;
using Avalonia.Controls;

namespace Testalonia.DesktopScenarios;

///<summary>Describes the position and size of a window in terms that do not depend on the size of the screen.</summary>
sealed class WindowBoundsDescriber(Window window, PixelPoint initialPosition, Size initialSize)
{
   ///<summary>The maximum difference at which a position or size is still considered equal to that of a part of the screen. The frame of a window causes the difference.</summary>
   const double ScreenTolerance = 20;

   const double MaxTitleBarHeight = 60;

   ///<summary>The position of a minimized window.</summary>
   static readonly PixelPoint MinimizedPosition = new(-32000, -32000);

   public bool HasInitialBounds => window.Position == initialPosition && IsNearlyEqual(window.ClientSize, initialSize);

   public string Describe() => $"{DescribePosition(window.Position)}, {DescribeSize(window.ClientSize)}";

   public string DescribePosition(PixelPoint position)
   {
      if(position == initialPosition) return "where it started";
      if(position == MinimizedPosition) return "off the screen";
      if(IsRightHalfOfScreen(position)) return "to the right half of the screen";
      return IsCornerOfScreen(position) ? "to the corner of the screen" : $"to {position}";
   }

   public string DescribeSize(Size size)
   {
      if(IsNearlyEqual(size, initialSize)) return "as large as at the start";
      if(size is { Width: < 1 } or { Height: < 1 }) return "without a size";
      if(window.WindowState == WindowState.FullScreen && IsNearlyEqual(size, window.Screens.Primary!.Bounds.Size.ToSize(window.RenderScaling))) return "as large as the whole screen";
      if(IsWorkingAreaSize(size, columns: 2)) return "as large as half of the screen";
      if(IsWorkingAreaSize(size)) return "as large as the screen";
      if(ReachesCornerOfScreen(size)) return "so large that it reaches the lower right corner of the screen";
      var screenSize = window.Screens.Primary!.Bounds.Size.ToSize(window.RenderScaling);
      return $"{(IsNearlyAsWide() ? "as wide as the screen" : Math.Round(size.Width))} x {(IsNearlyAsHigh() ? "as high as the screen" : Math.Round(size.Height))}";

      bool IsNearlyAsWide() => Math.Abs(size.Width - screenSize.Width) < ScreenTolerance;
      bool IsNearlyAsHigh() => screenSize.Height - size.Height is > -ScreenTolerance and < MaxTitleBarHeight;
   }

   public static bool IsNearlyEqual(Size size, Size other) => Math.Abs(size.Width - other.Width) < 2 && Math.Abs(size.Height - other.Height) < 2;

   bool IsCornerOfScreen(PixelPoint position) => window.Screens.Primary is {} screen
                                              && Math.Abs(position.X - screen.WorkingArea.X) < ScreenTolerance
                                              && Math.Abs(position.Y - screen.WorkingArea.Y) < ScreenTolerance;

   bool IsRightHalfOfScreen(PixelPoint position) => window.Screens.Primary is {} screen
                                                 && Math.Abs(position.X - screen.WorkingArea.Center.X) < ScreenTolerance
                                                 && Math.Abs(position.Y - screen.WorkingArea.Y) < ScreenTolerance;

   ///<summary>Whether the client area ends at the lower right corner of the screen. The title bar can occupy a part of the height.</summary>
   bool ReachesCornerOfScreen(Size size)
   {
      var distance = window.Screens.Primary!.WorkingArea.BottomRight - window.PointToScreen(new Point(size.Width, size.Height));
      return Math.Abs(distance.X) < ScreenTolerance && distance.Y is > -(int)ScreenTolerance and < (int)MaxTitleBarHeight;
   }

   ///<summary>Whether <paramref name="size"/> is the size of a maximized window, or of a window that is snapped to one of <paramref name="columns"/> columns. The title bar occupies a part of the height.</summary>
   bool IsWorkingAreaSize(Size size, int columns = 1)
   {
      var workingArea = window.Screens.Primary!.WorkingArea.Size.ToSize(window.RenderScaling);
      return Math.Abs(size.Width - workingArea.Width / columns) < ScreenTolerance && workingArea.Height - size.Height is > -ScreenTolerance and < MaxTitleBarHeight;
   }
}
