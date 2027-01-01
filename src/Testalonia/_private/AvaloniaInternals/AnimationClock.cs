using System.Reflection;
using Avalonia;
using Testalonia._private.SystemBX.ReflectionBX;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// The clock of all transitions and animations of the application, except those that run in Avalonia's compositor: see <see cref="CompositorClock"/>. It can skip time.<br/>
/// The clock never goes back to the real time. Otherwise, an animation that starts after the skip would stand still until the real time had caught up.
///</summary>
///<remarks>A proxy for Avalonia's global clock, whose interface is private API, and to which it forwards all calls except <see cref="IObservable{T}.Subscribe"/>.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy instantiates a class that it derives from this one.
class AnimationClock : DispatchProxy
#pragma warning restore CA1812
{
   const string InterfaceName = "Avalonia.Animation.IGlobalClock";

   readonly List<Subscription> _subscriptions = [];
   Type _interface = null!;
   object _original = null!;
   TimeSpan _originalTime;
   TimeSpan _skippedTime;

   ///<summary>Creates the clock, which Avalonia uses only after <see cref="Install"/>.</summary>
   public static AnimationClock Create()
   {
      var clockInterface = typeof(AvaloniaObject).Assembly.GetType(InterfaceName) ?? throw MissingMember.CreateException($"the type {InterfaceName}");
      var clock = (AnimationClock)Create(clockInterface, typeof(AnimationClock));
      clock._interface = clockInterface;
      return clock;
   }

   ///<summary>Must be called on the UI thread, after <see cref="Application.RegisterServices"/> has registered Avalonia's global clock, and before the application starts an animation.</summary>
   public void Install()
   {
      var services = new PlatformServices();
      _original = services.Get(_interface);
      services.Replace(_interface, this);
   }

   ///<summary>The transitions and animations that are running.</summary>
   public IReadOnlyList<object> RunningAnimations => [.._subscriptions];

   ///<summary>Skips <paramref name="time"/>, which ends all transitions and animations that would have ended by then.</summary>
   public void Skip(TimeSpan time)
   {
      _skippedTime += time;
      foreach(var subscription in _subscriptions.ToArray()) subscription.OnNext(_originalTime);
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
      targetMethod!.Name == nameof(IObservable<>.Subscribe) && args is [IObserver<TimeSpan> observer]
         ? new Subscription(this, observer)
         : targetMethod.InvokeWithoutWrappingExceptions(_original, args);

   ///<summary>The subscription of a transition or animation, which receives the time of Avalonia's global clock plus the skipped time.</summary>
   sealed class Subscription : IObserver<TimeSpan>, IDisposable
   {
      readonly AnimationClock _clock;
      readonly IObserver<TimeSpan> _animation;
      readonly IDisposable _originalSubscription;
      bool _isDisposed;

      public Subscription(AnimationClock clock, IObserver<TimeSpan> animation)
      {
         (_clock, _animation) = (clock, animation);
         clock._subscriptions.Add(this);
         _originalSubscription = ((IObservable<TimeSpan>)clock._original).Subscribe(this);
      }

      public void OnNext(TimeSpan value)
      {
         _clock._originalTime = value;
         if(!_isDisposed) _animation.OnNext(value + _clock._skippedTime); // The end of another animation can have ended this one.
      }

      public void OnCompleted() => _animation.OnCompleted();

      public void OnError(Exception error) => _animation.OnError(error);

      public void Dispose()
      {
         _isDisposed = true;
         _clock._subscriptions.Remove(this);
         _originalSubscription.Dispose();
      }
   }
}
