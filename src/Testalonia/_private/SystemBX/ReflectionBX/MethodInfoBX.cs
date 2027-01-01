using System.Reflection;

namespace Testalonia._private.SystemBX.ReflectionBX;

static class MethodInfoBX
{
   extension(MethodInfo @this)
   {
      ///<summary>Invokes the method, and throws an exception of the method unchanged, without a <see cref="TargetInvocationException"/> around it.</summary>
      public object? InvokeWithoutWrappingExceptions(object target, object?[]? arguments) => @this.Invoke(target, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);
   }
}
