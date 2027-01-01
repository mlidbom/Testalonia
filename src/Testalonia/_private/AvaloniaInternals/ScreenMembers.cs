using System.Reflection;
using Avalonia;
using Avalonia.Platform;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// Accesses the setters of Avalonia's <see cref="Screen"/> that are not public. Any version of Avalonia can change them.<br/>
/// They are looked up when the desktop is created, so that a missing member throws an exception then, and not during a later call.
///</summary>
sealed class ScreenMembers
{
   readonly PropertyInfo _bounds = Find(nameof(Screen.Bounds));
   readonly PropertyInfo _workingArea = Find(nameof(Screen.WorkingArea));

   public void SetBounds(Screen screen, PixelRect bounds) => _bounds.SetValue(screen, bounds);

   public void SetWorkingArea(Screen screen, PixelRect workingArea) => _workingArea.SetValue(screen, workingArea);

   static PropertyInfo Find(string name)
   {
      var property = typeof(Screen).GetProperty(name);
      return property is { CanWrite: true } && property.PropertyType == typeof(PixelRect)
                ? property
                : throw MissingMember.CreateException($"the setter of the property {nameof(Screen)}.{name} of type {typeof(PixelRect)}");
   }
}
