using Avalonia;
using Avalonia.Controls;

namespace Testalonia.DesktopScenarios;

///<summary>A window whose events are recorded.</summary>
sealed class RecordedWindow
{
   readonly WindowBoundsDescriber _bounds;
   readonly Action<string> _record;
   PixelPoint _position;
   Size _size;
   bool _isActive;

   public RecordedWindow(Window window, PixelPoint startPosition, Size startSize, Action<string> record)
   {
      Window = window;
      _bounds = new WindowBoundsDescriber(window, startPosition, startSize);
      _record = record;
      (_position, _size) = (startPosition, startSize);
      window.Opened += (_, _) => Record("opened");
      window.Activated += (_, _) => OnActivated();
      window.Deactivated += (_, _) => OnDeactivated();
      window.PositionChanged += (_, moved) => OnMoved(moved.Point);
      window.Resized += (_, resized) => OnResized(resized.ClientSize);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == Window.WindowStateProperty) Record($"became {change.NewValue}");
      };
      window.Closing += (_, closing) => Record($"was asked to close: {closing.CloseReason}{(closing.IsProgrammatic ? ", by the application" : "")}");
      window.Closed += (_, _) => Record("closed");
   }

   public Window Window { get; }

   public bool IsAsAtStart => Window.WindowState == WindowState.Normal && _bounds.IsAsAtStart;

   public string Describe() => $"{Window.Title} is {Window.WindowState}, {_bounds.Describe()}";

   void OnActivated()
   {
      if(!_isActive) Record("was activated"); // Avalonia raises it again for some windows that are active already.
      _isActive = true;
   }

   void OnDeactivated()
   {
      Record("was deactivated");
      _isActive = false;
   }

   void OnMoved(PixelPoint position)
   {
      if(position == _position) return;
      _position = position;
      Record($"moved {_bounds.DescribePosition(position)}");
   }

   void OnResized(Size size)
   {
      if(WindowBoundsDescriber.IsAlmost(size, _size)) return;
      _size = size;
      Record($"became {_bounds.DescribeSize(size)}");
   }

   void Record(string what) => _record($"{Window.Title} {what}");
}
