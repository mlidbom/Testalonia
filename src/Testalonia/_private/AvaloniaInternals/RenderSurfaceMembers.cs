using System.Reflection;
using Avalonia.Platform;
using Avalonia.Platform.Surfaces;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// The members through which Avalonia's compositor finds the surface of a window or popup, and determines whether it can render to it. They are private API and have no public equivalent. Any version of Avalonia can change them.<br/>
/// They are looked up when the desktop is created, so that a missing member throws an exception then, and not during a later call.
///</summary>
sealed class RenderSurfaceMembers
{
   readonly MethodInfo _getSurfaces = FindGetter(typeof(ITopLevelImpl), "Surfaces", typeof(IPlatformRenderSurface[]));

   ///<summary>The compositor calls it before it has created the render target of the surface.</summary>
   public MethodInfo IsSurfaceReadyGetter { get; } = FindGetter(typeof(IPlatformRenderSurface), "IsReady", typeof(bool));

   ///<summary>The compositor calls it once for a surface, and then renders all frames to that render target.</summary>
   public MethodInfo CreateRenderTargetMethod { get; } = FindCreateRenderTargetMethod();

   ///<summary>The compositor calls it before it renders a frame. The default value of <see cref="PlatformRenderTargetState"/> means that the render target is not ready.</summary>
   public MethodInfo RenderTargetStateGetter { get; } = FindGetter(typeof(IPlatformRenderSurfaceRenderTarget), "State", typeof(PlatformRenderTargetState));

   ///<summary>The array from which the compositor reads the surfaces. A surface that replaces another in it is the one that the compositor uses.</summary>
   public IPlatformRenderSurface[] GetSurfaces(ITopLevelImpl topLevel) => (IPlatformRenderSurface[])_getSurfaces.Invoke(topLevel, null)!;

   static MethodInfo FindGetter(Type type, string propertyName, Type propertyType)
   {
      var property = type.GetProperty(propertyName);
      return property?.PropertyType == propertyType && property.GetMethod is {} getter
                ? getter
                : throw MissingMember.CreateException($"the property {type.Name}.{propertyName} of type {propertyType}");
   }

   static MethodInfo FindCreateRenderTargetMethod()
   {
      const string name = "CreateFramebufferRenderTarget";
      var method = typeof(IFramebufferPlatformSurface).GetMethod(name, []);
      return method?.ReturnType == typeof(IFramebufferRenderTarget)
                ? method
                : throw MissingMember.CreateException($"the method {nameof(IFramebufferPlatformSurface)}.{name} that returns {typeof(IFramebufferRenderTarget)}");
   }
}
