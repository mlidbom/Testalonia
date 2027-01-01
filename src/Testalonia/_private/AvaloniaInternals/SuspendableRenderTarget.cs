using System.Reflection;
using Avalonia.Platform;
using Avalonia.Platform.Surfaces;
using Testalonia._private.SystemBX.ReflectionBX;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The render target of a <see cref="SuspendableRenderSurface"/>. While the rendering is suspended, it is not ready.</summary>
///<remarks>A proxy for the render target of Avalonia's headless platform, to which it forwards all other calls.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy instantiates a class that it derives from this one.
class SuspendableRenderTarget : DispatchProxy
#pragma warning restore CA1812
{
   static readonly PlatformRenderTargetState NotReady = default;

   IFramebufferRenderTarget _original = null!;
   RenderSurfaceMembers _members = null!;
   Func<bool> _isSuspended = null!;

   public static IFramebufferRenderTarget Create(IFramebufferRenderTarget original, RenderSurfaceMembers members, Func<bool> isSuspended)
   {
      object proxy = Create<IFramebufferRenderTarget, SuspendableRenderTarget>();
      var renderTarget = (SuspendableRenderTarget)proxy;
      (renderTarget._original, renderTarget._members, renderTarget._isSuspended) = (original, members, isSuspended);
      return (IFramebufferRenderTarget)proxy;
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
      targetMethod == _members.RenderTargetStateGetter && _isSuspended() ? NotReady : targetMethod!.InvokeWithoutWrappingExceptions(_original, args);
}
