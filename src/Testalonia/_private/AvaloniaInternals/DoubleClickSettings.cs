using System.Reflection;
using System.Runtime.ExceptionServices;
using Avalonia.Input;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// Decides whether a press of the mouse belongs to a double-click. Avalonia decides it by the time since the press before, which here says nothing: a specification clicks faster than a person,<br/>
/// a slow machine takes longer than a person, and each window of the headless platform has a clock of its own.
///</summary>
///<remarks>For that, it takes the place of Avalonia's <see cref="IPlatformSettings"/>, and passes on everything but the time that Avalonia asks for during such a press.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy derives a class from it, and creates that.
class DoubleClickSettings : DispatchProxy
#pragma warning restore CA1812
{
   static readonly TimeSpan Never = TimeSpan.FromMilliseconds(-1);
   static readonly TimeSpan Always = TimeSpan.FromDays(1);

   IPlatformSettings _original = null!;

   ///<summary>The longest time between the two presses of a double-click, while the mouse is pressed. Null at all other times.</summary>
   TimeSpan? _doubleTapTime;

   ///<summary>Called on the UI thread, once Avalonia has set up its platform.</summary>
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

   ///<summary>Runs <paramref name="press"/>, which presses a button of the mouse.</summary>
   public void RunPress(bool isSecondOfDoubleClick, Action press)
   {
      _doubleTapTime = isSecondOfDoubleClick ? Always : Never;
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
      catch(TargetInvocationException thrown) when(thrown.InnerException is {} original)
      {
         ExceptionDispatchInfo.Throw(original);
         throw;
      }
   }
}
