using Avalonia;
using Avalonia.Controls;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class TopLevelBX
{
   extension(TopLevel @this)
   {
      ///<summary>The part of the screen that it takes up, without the frame that Windows draws around a window.</summary>
      public PixelRect ScreenBounds => new(@this.PointToScreen(default), PixelSize.FromSize(@this.ClientSize, @this.RenderScaling));
   }
}
