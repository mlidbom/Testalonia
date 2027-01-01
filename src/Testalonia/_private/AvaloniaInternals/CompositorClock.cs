using System.Diagnostics;
using System.Reflection;
using Avalonia.Rendering.Composition;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// PROTOTYPE. The clock of the animations that run in Avalonia's compositor, such as the selection indicator of a navigation pane. They do not use the <see cref="SkippableClock"/>.<br/>
/// It is a <see cref="Stopwatch"/>, which has no public member that sets it forward.
///</summary>
sealed class CompositorClock
{
   const BindingFlags AllInstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

   readonly PropertyInfo _server = typeof(Compositor).GetProperty("Server", AllInstanceMembers) ?? throw MissingMember.CreateException("the property Compositor.Server");
   readonly FieldInfo _elapsed = typeof(Stopwatch).GetField("_elapsed", AllInstanceMembers) ?? throw new NotSupportedException("The field Stopwatch._elapsed of .NET is missing.");

   public void Skip(Compositor compositor, TimeSpan time)
   {
      var server = _server.GetValue(compositor)!;
      var clock = (Stopwatch)(server.GetType().GetProperty("Clock", AllInstanceMembers) ?? throw MissingMember.CreateException("the property ServerCompositor.Clock")).GetValue(server)!;
      _elapsed.SetValue(clock, (long)_elapsed.GetValue(clock)! + (long)(time.TotalSeconds * Stopwatch.Frequency));
   }
}
