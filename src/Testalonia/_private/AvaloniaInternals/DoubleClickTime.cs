using System.Reflection;
using System.Runtime.ExceptionServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// Decides whether a press of the mouse belongs to a double-click. Avalonia decides it by the time since the press before, which here says nothing: a specification clicks faster than a person,<br/>
/// a slow machine takes longer than a person, and each window of the headless platform has a clock of its own.
///</summary>
///<remarks>For that, it takes the place of Avalonia's <see cref="IPlatformSettings"/>, and passes on everything but the time that Avalonia asks for during such a press.</remarks>
#pragma warning disable CA1812, CA1852 // DispatchProxy derives a class from it, and creates that.
class DoubleClickTime : DispatchProxy
#pragma warning restore CA1812, CA1852
{
   static readonly TimeSpan Never = TimeSpan.FromMilliseconds(-1);
   static readonly TimeSpan Always = TimeSpan.FromDays(1);

   IPlatformSettings _original = null!;
   TimeSpan? _current;

   ///<summary>Called on the UI thread, once Avalonia has set up its platform.</summary>
   public static DoubleClickTime Install()
   {
      const string locatorName = "Avalonia.AvaloniaLocator";
      var locatorType = typeof(AvaloniaObject).Assembly.GetType(locatorName) ?? throw Missing(locatorName);
      var locator = locatorType.GetProperty("CurrentMutable", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) ?? throw Missing($"{locatorName}.CurrentMutable");
      var getService = locatorType.GetMethod("GetService", [typeof(Type)]) ?? throw Missing($"{locatorName}.GetService");
      var bindToSelf = locatorType.GetMethod("BindToSelf") ?? throw Missing($"{locatorName}.BindToSelf");

      var settings = Create<IPlatformSettings, DoubleClickTime>();
      var installed = (DoubleClickTime)(object)settings;
      installed._original = (IPlatformSettings?)getService.Invoke(locator, [typeof(IPlatformSettings)]) ?? throw Missing(nameof(IPlatformSettings));
      bindToSelf.MakeGenericMethod(typeof(IPlatformSettings)).Invoke(locator, [settings]);
      return installed;

      static NotSupportedException Missing(string member) =>
         new($"This version of Testalonia doesn't work with Avalonia {typeof(Window).Assembly.GetName().Version}: {member} is missing. Look for a newer version of Testalonia.");
   }

   ///<summary>Runs <paramref name="press"/>, which presses a button of the mouse.</summary>
   public void Decide(bool isSecondOfDoubleClick, Action press)
   {
      _current = isSecondOfDoubleClick ? Always : Never;
      try
      {
         press();
      }
      finally
      {
         _current = null;
      }
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
   {
      if(_current is {} time && targetMethod!.Name == nameof(IPlatformSettings.GetDoubleTapTime) && args is [PointerType.Mouse]) return time;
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
