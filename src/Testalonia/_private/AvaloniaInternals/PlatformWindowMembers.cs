using System.Reflection;
using Avalonia.Controls;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// Accesses members of Avalonia's platform windows that are private API and have no public equivalent. Any version of Avalonia can change them.<br/>
/// They are looked up when the desktop is created, so that a missing member throws an exception then, and not during a later call.
///</summary>
sealed class PlatformWindowMembers
{
   readonly PropertyInfo _activated = Find(typeof(IWindowBaseImpl), "Activated", typeof(Action));
   readonly PropertyInfo _deactivated = Find(typeof(IWindowBaseImpl), "Deactivated", typeof(Action));
   readonly PropertyInfo _closing = Find(typeof(IWindowImpl), "Closing", typeof(Func<WindowCloseReason, bool>));
   readonly PropertyInfo _windowState = Find(typeof(IWindowImpl), "WindowState", typeof(WindowState));

   ///<summary>The callback that the platform invokes when it has activated the window. The callback makes the window the active one in Avalonia.</summary>
   public Action? GetActivated(IWindowBaseImpl window) => (Action?)_activated.GetValue(window);

   public void SetActivated(IWindowBaseImpl window, Action? onActivated) => _activated.SetValue(window, onActivated);

   ///<summary>The callback that the platform invokes when it has deactivated the window.</summary>
   public Action? GetDeactivated(IWindowBaseImpl window) => (Action?)_deactivated.GetValue(window);

   public void SetDeactivated(IWindowBaseImpl window, Action? onDeactivated) => _deactivated.SetValue(window, onDeactivated);

   ///<summary>The callback that the platform invokes when the user has clicked the close button. Returns true when the application cancels the closing. Otherwise, Avalonia closes the window.</summary>
   public Func<WindowCloseReason, bool> GetClosing(IWindowImpl window) => (Func<WindowCloseReason, bool>)_closing.GetValue(window)!;

   ///<summary>The value that <see cref="Window.WindowState"/> was last set to, including a value that was set while the window was hidden, or that did not change the state.</summary>
   public WindowState GetLastSetState(IWindowImpl window) => (WindowState)_windowState.GetValue(window)!;

   public void SetLastSetState(IWindowImpl window, WindowState state) => _windowState.SetValue(window, state);

   static PropertyInfo Find(Type platformWindowType, string name, Type propertyType)
   {
      var property = platformWindowType.GetProperty(name);
      return property is not null && property.PropertyType == propertyType && property is { CanRead: true, CanWrite: true }
                ? property
                : throw MissingMember.CreateException($"the read-write property {platformWindowType.Name}.{name} of type {propertyType}");
   }
}
