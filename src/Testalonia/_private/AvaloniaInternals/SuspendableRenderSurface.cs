using System.Reflection;
using Avalonia.Controls;
using Avalonia.Platform.Surfaces;
using Testalonia._private.SystemBX.ReflectionBX;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// The surface to which Avalonia's compositor renders a window or popup. While the rendering is suspended, the surface is not ready. The compositor then renders nothing to it, and collects the changes until the surface is ready again.<br/>
/// The compositor updates the layout, the hit testing and the animations regardless of that.
///</summary>
///<remarks>A proxy for the surface of Avalonia's headless platform, to which it forwards all other calls.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy instantiates a class that it derives from this one.
class SuspendableRenderSurface : DispatchProxy
#pragma warning restore CA1812
{
   IFramebufferPlatformSurface _original = null!;
   RenderSurfaceMembers _members = null!;
   Func<bool> _isSuspended = null!;

   ///<summary>Makes the surface of <paramref name="window"/> suspendable, unless it already is. Must be called before the compositor renders the window for the first time.</summary>
   public static void Install(WindowBase window, RenderSurfaceMembers members, Func<bool> isSuspended)
   {
      var surfaces = members.GetSurfaces(window.PlatformImpl!);
      for(var index = 0; index < surfaces.Length; index++)
      {
         object surface = surfaces[index];
         if(surface is not SuspendableRenderSurface && surface is IFramebufferPlatformSurface original) surfaces[index] = Create(original, members, isSuspended);
      }
   }

   static IFramebufferPlatformSurface Create(IFramebufferPlatformSurface original, RenderSurfaceMembers members, Func<bool> isSuspended)
   {
      object proxy = Create<IFramebufferPlatformSurface, SuspendableRenderSurface>();
      var surface = (SuspendableRenderSurface)proxy;
      (surface._original, surface._members, surface._isSuspended) = (original, members, isSuspended);
      return (IFramebufferPlatformSurface)proxy;
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
   {
      if(targetMethod == _members.IsSurfaceReadyGetter && _isSuspended()) return false;
      var result = targetMethod!.InvokeWithoutWrappingExceptions(_original, args);
      return targetMethod == _members.CreateRenderTargetMethod ? SuspendableRenderTarget.Create((IFramebufferRenderTarget)result!, _members, _isSuspended) : result;
   }
}
