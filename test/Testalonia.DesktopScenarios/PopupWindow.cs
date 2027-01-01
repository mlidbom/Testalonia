using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>A window with a box, another box below it, and popups beside them that close when the user clicks outside them. Records the mouse input that the box receives, and which popups close.</summary>
sealed class PopupWindow
{
   readonly ScenarioContext _context;
   readonly Popup[] _popups;
   Point _pressPosition;
   bool _isDragRecorded;

   ///<param name="context">The context of the scenario.</param>
   ///<param name="popups">The popups, whose <see cref="StyledElement.Name"/> is recorded.</param>
   public PopupWindow(ScenarioContext context, params Popup[] popups)
   {
      (_context, _popups) = (context, popups);
      for(var index = 0; index < popups.Length; index++) Initialize(popups[index], index);
      RecordMouseInput();
      context.ShowWindow([Box, OtherBox, ..popups]);
   }

   public Border Box { get; } = new() { Width = 100, Height = 40, Background = Brushes.LightBlue };

   public Border OtherBox { get; } = new() { Width = 100, Height = 40, Background = Brushes.LightGreen };

   ///<summary>Opens the popups, in the order in which they were passed to the constructor.</summary>
   public void OpenPopups()
   {
      foreach(var popup in _popups) popup.IsOpen = true;
      _context.User.Wait();
   }

   ///<summary>Records which popups are open, and whether the mouse pointer is over the box.</summary>
   public void RecordState() =>
      _context.Record($"{string.Join(", ", _popups.Select(it => $"{it.Name} is {(it.IsOpen ? "open" : "closed")}"))}, the mouse pointer is {(Box.IsPointerOver ? "over" : "not over")} the box");

   void Initialize(Popup popup, int index)
   {
      popup.IsLightDismissEnabled = true;
      (popup.PlacementTarget, popup.Placement, popup.HorizontalOffset) = (Box, PlacementMode.Right, 20 + 80 * index);
      popup.Child ??= new Border { Width = 60, Height = 40, Background = Brushes.LightGray };
      popup.Closed += (_, _) => _context.Record($"{popup.Name} closed");
   }

   void RecordMouseInput()
   {
      Box.PointerPressed += (_, pressed) =>
      {
         (_pressPosition, _isDragRecorded) = (pressed.GetPosition(Box), false);
         _context.Record($"the box received {pressed.Properties.PointerUpdateKind}, with the click count {pressed.ClickCount}");
      };
      Box.PointerMoved += (_, moved) =>
      {
         if(!moved.Properties.IsLeftButtonPressed || _isDragRecorded || moved.GetPosition(Box) == _pressPosition) return; // Windows also sends a move without a change of position, when a popup closes during the press.
         _isDragRecorded = true;
         _context.Record("the box was dragged");
      };
      Box.PointerReleased += (_, released) => _context.Record($"the box received {released.Properties.PointerUpdateKind} at {released.GetPosition(Box)}");
      Box.PointerWheelChanged += (_, wheel) => _context.Record($"the box received the mouse wheel delta {wheel.Delta}");
      Box.Tapped += (_, _) => _context.Record("the box was tapped");
      Box.DoubleTapped += (_, _) => _context.Record("the box was double-tapped");
   }
}
