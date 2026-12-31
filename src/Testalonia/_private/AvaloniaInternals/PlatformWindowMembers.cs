using System.Reflection;
using Avalonia.Controls;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// The members of Avalonia's platform windows that it hides from other assemblies, and that nothing public replaces. Avalonia can change them in any version,<br/>
/// so they are looked up when the desktop is created: a missing one fails there, and not in the middle of a specification.
///</summary>
sealed class PlatformWindowMembers
{
   readonly PropertyInfo _activated = Find(typeof(IWindowBaseImpl), "Activated", typeof(Action));
   readonly PropertyInfo _deactivated = Find(typeof(IWindowBaseImpl), "Deactivated", typeof(Action));
   readonly PropertyInfo _closing = Find(typeof(IWindowImpl), "Closing", typeof(Func<WindowCloseReason, bool>));
   readonly PropertyInfo _windowState = Find(typeof(IWindowImpl), "WindowState", typeof(WindowState));

   ///<summary>What the platform calls when it has activated the window. Avalonia then has the window become active.</summary>
   public Action? GetActivated(IWindowBaseImpl window) => (Action?)_activated.GetValue(window);

   public void SetActivated(IWindowBaseImpl window, Action? activated) => _activated.SetValue(window, activated);

   ///<summary>What the platform calls when it has deactivated the window.</summary>
   public Action? GetDeactivated(IWindowBaseImpl window) => (Action?)_deactivated.GetValue(window);

   public void SetDeactivated(IWindowBaseImpl window, Action? deactivated) => _deactivated.SetValue(window, deactivated);

   ///<summary>What the platform calls when a person has clicked the close button. Returns whether the application refuses. If it doesn't, Avalonia closes the window.</summary>
   public Func<WindowCloseReason, bool> GetClosing(IWindowImpl window) => (Func<WindowCloseReason, bool>)_closing.GetValue(window)!;

   ///<summary>The state that <see cref="Window.WindowState"/> was last set to, also while the window was hidden, and also when it had that state already.</summary>
   public WindowState GetLastSetState(IWindowImpl window) => (WindowState)_windowState.GetValue(window)!;

   public void SetLastSetState(IWindowImpl window, WindowState state) => _windowState.SetValue(window, state);

   static PropertyInfo Find(Type platformWindow, string name, Type type)
   {
      var property = platformWindow.GetProperty(name);
      return property is not null && property.PropertyType == type && property is { CanRead: true, CanWrite: true }
                ? property
                : throw MissingMember.CreateException($"{platformWindow.Name}.{name}, of the type {type},");
   }
}
