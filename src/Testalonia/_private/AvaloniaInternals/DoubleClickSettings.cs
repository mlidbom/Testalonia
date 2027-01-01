using System.Reflection;
using System.Runtime.ExceptionServices;
using Avalonia.Input;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// Determines whether a mouse press is the second press of a double-click. Avalonia determines it by the time since the previous press, which is not reliable here: code clicks faster than a user,<br/>
/// a slow machine clicks slower than a user, and each window of the headless platform has its own clock.
///</summary>
///<remarks>Replaces Avalonia's <see cref="IPlatformSettings"/> with a proxy that returns its own double-click time during a mouse press, and forwards all other calls.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy instantiates a class that it derives from this one.
class DoubleClickSettings : DispatchProxy
#pragma warning restore CA1812
{
   static readonly TimeSpan AlwaysExceededDoubleTapTime = TimeSpan.FromMilliseconds(-1);
   static readonly TimeSpan NeverExceededDoubleTapTime = TimeSpan.FromDays(1);

   IPlatformSettings _original = null!;

   ///<summary>The maximum time between the two presses of a double-click, during <see cref="RunPress"/>. Null at all other times.</summary>
   TimeSpan? _doubleTapTime;

   ///<summary>Must be called on the UI thread, after Avalonia has set up its platform services.</summary>
   public static DoubleClickSettings Install()
   {
      var services = new PlatformServices();
      var original = services.Get<IPlatformSettings>();
      object proxy = Create<IPlatformSettings, DoubleClickSettings>();
      var settings = (DoubleClickSettings)proxy;
      settings._original = original;
      services.Replace((IPlatformSettings)proxy);
      return settings;
   }

   ///<summary>Executes <paramref name="press"/>, which presses a mouse button.</summary>
   public void RunPress(bool isSecondOfDoubleClick, Action press)
   {
      _doubleTapTime = isSecondOfDoubleClick ? NeverExceededDoubleTapTime : AlwaysExceededDoubleTapTime;
      try
      {
         press();
      }
      finally
      {
         _doubleTapTime = null;
      }
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
   {
      if(_doubleTapTime is {} time && targetMethod!.Name == nameof(IPlatformSettings.GetDoubleTapTime) && args is [PointerType.Mouse]) return time;
      try
      {
         return targetMethod!.Invoke(_original, args);
      }
      catch(TargetInvocationException exception) when(exception.InnerException is {} original)
      {
         ExceptionDispatchInfo.Throw(original);
         throw;
      }
   }
}
