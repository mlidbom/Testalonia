using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios in which popups and windows have transparent parts, through which the user sees what is behind them.</summary>
static class TransparencyScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Opening a popup with transparent parts", context =>
      {
         ShowWindow(context, "Blue", Brushes.Blue);
         var redWindow = ShowWindow(context, "Red", Brushes.Red, PositionBesideBlue);
         var stripes = new TransparencyStripes(context);
         var popup = new Popup
         {
            Child = stripes.Control,
            PlacementTarget = (Control)redWindow.Content!,
            Placement = PlacementMode.AnchorAndGravity,
            PlacementAnchor = PopupAnchor.TopLeft,
            PlacementGravity = PopupGravity.BottomRight,
            HorizontalOffset = -TransparencyStripes.Width / 2,
            VerticalOffset = 20
         };
         context.RunStep("A popup opens, half of it in front of Red, the other half beside Red and in front of Blue", popup.Open);
         stripes.RecordColors("in front of Red", TransparencyStripes.Width * 3 / 4);
         stripes.RecordColors("in front of Blue", TransparencyStripes.Width / 4);
         popup.Close();
      }),
      new("Showing a transparent window", context =>
      {
         ShowWindow(context, "Blue", Brushes.Blue);
         var stripes = new TransparencyStripes(context);
         var window = context.CreateWindow("Transparent", stripes.Control);
         window.Position = PositionBesideBlue;
         window.TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
         window.Background = Brushes.Transparent;
         context.RunStep("Transparent is shown in front of Blue", window.Show);
         stripes.RecordColors("in front of Blue", TransparencyStripes.Width / 4);
      })
   ];

   ///<summary>The position of a window that covers only the right half of Blue.</summary>
   static PixelPoint PositionBesideBlue => new(300, 120);

   static Window ShowWindow(ScenarioContext context, string name, IBrush color, PixelPoint? position = null)
   {
      var window = context.CreateWindow(name, new Border { Background = color });
      if(position is {} newPosition) window.Position = newPosition;
      window.Show();
      context.User.Wait();
      return window;
   }
}
