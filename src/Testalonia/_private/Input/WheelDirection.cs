using Avalonia;

namespace Testalonia._private.Input;

///<summary>The delta of one notch of the mouse wheel, named after the direction of the content that comes into view.</summary>
static class WheelDirection
{
   public static readonly Vector Up = new(0, 1);
   public static readonly Vector Down = new(0, -1);
   public static readonly Vector Left = new(1, 0);
   public static readonly Vector Right = new(-1, 0);
}
