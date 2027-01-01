using Avalonia;
using Avalonia.Controls;
using Avalonia.Rendering;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class TopLevelBX
{
   extension(TopLevel @this)
   {
      ///<summary>The bounds on the screen, without the frame that Windows draws around a window.</summary>
      public PixelRect ScreenBounds => new(@this.PointToScreen(default), PixelSize.FromSize(@this.ClientSize, @this.RenderScaling));

      ///<summary>
      /// Makes Avalonia draw the entire window or popup in the next frame, instead of only the part that has changed.<br/>
      /// Avalonia has no method for that, but does it after any change of <see cref="RendererDiagnostics.DebugOverlays"/>. They have their previous value again before that frame, which therefore shows no additional overlay.
      ///</summary>
      public void RequestFullRedraw()
      {
         var diagnostics = @this.RendererDiagnostics;
         var overlays = diagnostics.DebugOverlays;
         diagnostics.DebugOverlays = overlays ^ RendererDebugOverlays.Fps;
         diagnostics.DebugOverlays = overlays;
      }
   }
}
