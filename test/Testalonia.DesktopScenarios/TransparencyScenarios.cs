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
         ShowBlueWindow(context);
         var stripes = new TransparencyStripes(context);
         var popup = new Popup
         {
            Child = stripes.Control,
            Placement = PlacementMode.AnchorAndGravity,
            PlacementAnchor = PopupAnchor.TopLeft,
            PlacementGravity = PopupGravity.BottomRight,
            HorizontalOffset = -TransparencyStripes.Width / 2,
            VerticalOffset = 20
         };
         var redWindow = context.CreateWindow("Red", new Panel { Background = Brushes.Red, Children = { popup } });
         redWindow.Position = PositionBesideBlue;
         redWindow.Show();
         context.User.Wait();
         context.RunStep("A popup opens, half of it in front of Red, the other half beside Red and in front of Blue", popup.Open);
         stripes.RecordColors("in front of Red", TransparencyStripes.Width * 3 / 4);
         stripes.RecordColors("in front of Blue", TransparencyStripes.Width / 4);
      }),
      new("Showing a transparent window", context =>
      {
         ShowBlueWindow(context);
         var stripes = new TransparencyStripes(context);
         var window = context.CreateWindow("Transparent", stripes.Control);
         window.Position = PositionBesideBlue;
         window.TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
         window.Background = Brushes.Transparent;
         context.RunStep("Transparent is shown in front of Blue", window.Show);
         stripes.RecordColors("in front of Blue", TransparencyStripes.Width / 4);
      })
      //todo: Record a window with a transparent background but without a TransparencyLevelHint, for which Windows and Testalonia may differ.
      //   The following is what the source of Avalonia 12.1.5 indicates. None of it has been observed.
      //   On Windows, it depends on how Avalonia renders: without a redirection bitmap, the user sees what is behind the window, otherwise white. See UseRedirectionBitmap in Avalonia.Win32.WindowImpl.
      //   On Testalonia, the window is white, because HeadlessWindowImpl.SetTransparencyLevelHint sets WindowTransparencyLevel.None when the hint is empty.
   ];

   ///<summary>The position of a window that covers only the right half of Blue.</summary>
   static PixelPoint PositionBesideBlue => new(300, 120);

   static void ShowBlueWindow(ScenarioContext context)
   {
      context.CreateWindow("Blue", new Panel { Background = Brushes.Blue }).Show();
      context.User.Wait();
   }
}
