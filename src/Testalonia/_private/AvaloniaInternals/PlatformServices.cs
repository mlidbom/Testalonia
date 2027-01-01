using System.Reflection;
using Avalonia;

namespace Testalonia._private.AvaloniaInternals;

///<summary>Accesses the platform services of Avalonia through its service locator, which is private API.</summary>
sealed class PlatformServices
{
   const string LocatorName = "Avalonia.AvaloniaLocator";

   readonly object _locator;
   readonly MethodInfo _getService;
   readonly MethodInfo _bindToSelf;

   public PlatformServices()
   {
      var locatorType = typeof(AvaloniaObject).Assembly.GetType(LocatorName) ?? throw MissingMember.CreateException($"the type {LocatorName}");
      _locator = locatorType.GetProperty("CurrentMutable", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) ?? throw MissingMember.CreateException($"the property {LocatorName}.CurrentMutable");
      _getService = locatorType.GetMethod("GetService", [typeof(Type)]) ?? throw MissingMember.CreateException($"the method {LocatorName}.GetService");
      _bindToSelf = locatorType.GetMethod("BindToSelf") ?? throw MissingMember.CreateException($"the method {LocatorName}.BindToSelf");
   }

   public TService Get<TService>() where TService : class => (TService)Get(typeof(TService));

   public object Get(Type serviceType) => _getService.Invoke(_locator, [serviceType]) ?? throw MissingMember.CreateException($"the service {serviceType.Name}");

   public void Replace<TService>(TService service) where TService : class => Replace(typeof(TService), service);

   public void Replace(Type serviceType, object service) => _bindToSelf.MakeGenericMethod(serviceType).Invoke(_locator, [service]);
}
