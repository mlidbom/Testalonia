using Avalonia;
using Avalonia.Controls;

namespace Testalonia.DesktopScenarios;

///<summary>A window whose events are recorded, in words that are the same whatever the size of the screen is.</summary>
sealed class RecordedWindow
{
   ///<summary>Where Windows puts a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   readonly PixelPoint _startPosition;
   readonly Size _startSize;
   PixelPoint _position;
   Size _size;
   bool _isActive;

   public RecordedWindow(Window window, PixelPoint startPosition, Size startSize, Action<string> record)
   {
      Window = window;
      _position = _startPosition = startPosition;
      _size = _startSize = startSize;
      window.Opened += (_, _) => Record("opened");
      window.Activated += (_, _) =>
      {
         if(!_isActive) Record("was activated"); // Avalonia raises it again for some windows that are active already.
         _isActive = true;
      };
      window.Deactivated += (_, _) =>
      {
         Record("was deactivated");
         _isActive = false;
      };
      window.PositionChanged += (_, moved) =>
      {
         if(moved.Point == _position) return;
         _position = moved.Point;
         Record($"moved {DescribePosition(moved.Point)}");
      };
      window.Resized += (_, resized) =>
      {
         if(IsAlmost(resized.ClientSize, _size)) return;
         _size = resized.ClientSize;
         Record($"became {DescribeSize(resized.ClientSize)}");
      };
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Window.WindowStateProperty) Record($"became {change.NewValue}");
      };
      window.Closing += (_, closing) => Record($"was asked to close: {closing.CloseReason}{(closing.IsProgrammatic ? ", by the application" : "")}");
      window.Closed += (_, _) => Record("closed");

      void Record(string what) => record($"{window.Title} {what}");
   }

   public Window Window { get; }

   public bool IsAsAtStart => Window is { WindowState: WindowState.Normal } && Window.Position == _startPosition && IsAlmost(Window.ClientSize, _startSize);

   public string Describe() => $"{Window.Title} is {Window.WindowState}, {DescribePosition(Window.Position)}, {DescribeSize(Window.ClientSize)}";

   string DescribePosition(PixelPoint position) =>
      position == _startPosition ? "where it started"
      : position == OffScreen ? "off the screen"
      : Window.Screens.Primary is {} screen && Math.Abs(position.X - screen.WorkingArea.X) < 20 && Math.Abs(position.Y - screen.WorkingArea.Y) < 20 ? "to the corner of the screen"
      : $"to {position}";

   string DescribeSize(Size size)
   {
      if(IsAlmost(size, _startSize)) return "as large as at the start";
      if(size is { Width: < 1 } or { Height: < 1 }) return "without a size";
      const double titleBar = 60;
      var screen = Window.Screens.Primary!;
      var workingArea = screen.WorkingArea.Size.ToSize(Window.RenderScaling);
      if(Window.WindowState == WindowState.FullScreen && IsAlmost(size, screen.Bounds.Size.ToSize(Window.RenderScaling))) return "as large as the whole screen";
      return Math.Abs(size.Width - workingArea.Width) < 20 && workingArea.Height - size.Height is > -20 and < titleBar ? "as large as the screen" : $"{Math.Round(size.Width)} x {Math.Round(size.Height)}";
   }

   static bool IsAlmost(Size size, Size other) => Math.Abs(size.Width - other.Width) < 2 && Math.Abs(size.Height - other.Height) < 2;
}
