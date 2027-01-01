using Avalonia.Controls;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Rendering;

///<summary>
/// Suspends the rendering of the windows and popups while nothing reads their images, because rendering takes most of the time of a user action in a large window.<br/>
/// Meanwhile, Avalonia lays out the windows and runs animations as usual, and collects the changes. The first frame after the suspension renders all of them.
///</summary>
///<param name="isSuspendedByDefault">Whether the rendering is suspended outside <see cref="RunSuspended"/> and <see cref="RunResumed{TResult}"/>.</param>
sealed class WindowRendering(bool isSuspendedByDefault)
{
   readonly RenderSurfaceMembers _renderSurfaceMembers = new();
   bool _isSuspended = isSuspendedByDefault;

   ///<summary>Must be called for each new window and popup, before its first frame. Further calls for the same window or popup have no effect.</summary>
   public void ApplyTo(TopLevel topLevel)
   {
      if(topLevel is WindowBase window) SuspendableRenderSurface.Install(window, _renderSurfaceMembers, () => _isSuspended);
   }

   ///<summary>Executes <paramref name="action"/>, in which Testalonia runs frames that nothing reads.</summary>
   public void RunSuspended(Action action) => Run(isSuspended: true, action.ToFunc());

   ///<summary>Executes <paramref name="function"/>, which can read the image of a window. The windows are rendered only if <paramref name="function"/> runs a frame.</summary>
   public TResult RunResumed<TResult>(Func<TResult> function) => Run(isSuspended: false, function);

   ///<summary>Executes <paramref name="action"/>, in which the windows are rendered if it runs a frame.</summary>
   public void RunResumed(Action action) => RunResumed(action.ToFunc());

   ///<summary>Calls can be nested. For example, a handler of a click can capture a screenshot.</summary>
   TResult Run<TResult>(bool isSuspended, Func<TResult> function)
   {
      var previous = _isSuspended;
      _isSuspended = isSuspended;
      try
      {
         return function();
      }
      finally
      {
         _isSuspended = previous;
      }
   }
}
