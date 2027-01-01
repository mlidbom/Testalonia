using System.Diagnostics;
using System.Reflection;
using Avalonia.Rendering.Composition;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// The clock of the animations that run in Avalonia's compositor, such as those of an <see cref="ElementComposition"/> visual. It can skip time. The clock is private API.<br/>
/// It is a <see cref="Stopwatch"/>, which has no public member that changes its time. Therefore, this class also uses a private field of .NET.
///</summary>
sealed class CompositorClock
{
   const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

   readonly PropertyInfo _server;
   readonly PropertyInfo _clock;
   readonly FieldInfo _elapsed;

   public CompositorClock()
   {
      _server = typeof(Compositor).GetProperty("Server", InstanceMembers) ?? throw MissingMember.CreateException($"the property {nameof(Compositor)}.Server");
      var clock = _server.PropertyType.GetProperty("Clock", InstanceMembers);
      _clock = clock?.PropertyType == typeof(Stopwatch) ? clock : throw MissingMember.CreateException($"the property {_server.PropertyType.Name}.Clock of type {typeof(Stopwatch)}");
      var elapsed = typeof(Stopwatch).GetField("_elapsed", InstanceMembers);
      _elapsed = elapsed?.FieldType == typeof(long) ? elapsed : throw MissingMember.CreateDotNetException($"the field {nameof(Stopwatch)}._elapsed of type {typeof(long)}");
   }

   ///<summary>Skips <paramref name="time"/>, which ends all animations in <paramref name="compositor"/> that would have ended by then, with the next frame.</summary>
   public void Skip(Compositor compositor, TimeSpan time)
   {
      var clock = _clock.GetValue(_server.GetValue(compositor));
      _elapsed.SetValue(clock, (long)_elapsed.GetValue(clock)! + (long)(time.TotalSeconds * Stopwatch.Frequency));
   }
}
