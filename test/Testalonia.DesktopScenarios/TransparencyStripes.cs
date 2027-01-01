using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>Three horizontal stripes: a transparent one, a partly transparent one and an opaque one. Records the colors that the user sees there.</summary>
sealed class TransparencyStripes(ScenarioContext context)
{
   public const double Width = 300;
   const double StripeHeight = 30;

   static readonly IBrush PartlyTransparent = new SolidColorBrush(Color.FromArgb(0x33, 0, 0, 0)).ToImmutable(); // An opacity of exactly 20 %, so that the blended colors are not rounded.

   public Control Control { get; } = new StackPanel
   {
      Width = Width,
      HorizontalAlignment = HorizontalAlignment.Left,
      VerticalAlignment = VerticalAlignment.Top,
      Children = { CreateStripe(null), CreateStripe(PartlyTransparent), CreateStripe(Brushes.Lime) }
   };

   ///<summary>Records the color of each stripe at <paramref name="x"/>, the distance from the left edge.</summary>
   public void RecordColors(string place, double x) =>
      context.Record($"{place}, the transparent stripe is {GetColor(0, x)}, the partly transparent one {GetColor(1, x)}, the opaque one {GetColor(2, x)}");

   Color GetColor(int stripe, double x) => context.User.GetColorAt(Control.PointToScreen(new Point(x, (stripe + 0.5) * StripeHeight)));

   static Border CreateStripe(IBrush? background) => new() { Height = StripeHeight, Background = background };
}
