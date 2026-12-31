using System.Reflection;
using Avalonia;

namespace Testalonia._private.AvaloniaInternals;

///<summary>The services that Avalonia gets from its platform. Avalonia hides their locator from other assemblies.</summary>
sealed class PlatformServices
{
   const string LocatorName = "Avalonia.AvaloniaLocator";

   readonly object _locator;
   readonly MethodInfo _getService;
   readonly MethodInfo _bindToSelf;

   public PlatformServices()
   {
      var locatorType = typeof(AvaloniaObject).Assembly.GetType(LocatorName) ?? throw MissingMember.CreateException(LocatorName);
      _locator = locatorType.GetProperty("CurrentMutable", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) ?? throw MissingMember.CreateException($"{LocatorName}.CurrentMutable");
      _getService = locatorType.GetMethod("GetService", [typeof(Type)]) ?? throw MissingMember.CreateException($"{LocatorName}.GetService");
      _bindToSelf = locatorType.GetMethod("BindToSelf") ?? throw MissingMember.CreateException($"{LocatorName}.BindToSelf");
   }

   public TService Get<TService>() where TService : class => (TService?)_getService.Invoke(_locator, [typeof(TService)]) ?? throw MissingMember.CreateException(typeof(TService).Name);

   ///<summary>Has Avalonia use <paramref name="service"/> from now on.</summary>
   public void Replace<TService>(TService service) where TService : class => _bindToSelf.MakeGenericMethod(typeof(TService)).Invoke(_locator, [service]);
}
