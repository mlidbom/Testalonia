using System.Reflection;
using Testalonia._private.SystemBX.ReflectionBX;

namespace Testalonia._private.AvaloniaInternals;

///<summary>
/// PROTOTYPE. The clock of all transitions and animations of the application, which can be set forward. The time that is skipped is skipped for good, so the clock never goes back:<br/>
/// an animation that started after the clock was set forward would otherwise stand still until the real time had caught up.
///</summary>
///<remarks>A proxy for Avalonia's <c>IGlobalClock</c>, which is internal. Forwards all calls except <see cref="IObservable{T}.Subscribe"/>.</remarks>
#pragma warning disable CA1812 // Avoid uninstantiated internal classes: DispatchProxy instantiates a class that it derives from this one.
class SkippableClock : DispatchProxy
#pragma warning restore CA1812
{
   const string InterfaceName = "Avalonia.Animation.IGlobalClock";

   object _original = null!;
   TimeSpan _originalTime;
   TimeSpan _skippedTime;
   readonly List<Subscription> _subscriptions = [];

   ///<summary>Must be called on the UI thread, after Avalonia has registered the services of the application, and before it has started an animation.</summary>
   public static SkippableClock Install()
   {
      var clockType = typeof(Avalonia.AvaloniaObject).Assembly.GetType(InterfaceName) ?? throw MissingMember.CreateException($"the type {InterfaceName}");
      var services = new PlatformServices();
      var original = services.Get(clockType);
      var proxy = Create(clockType, typeof(SkippableClock));
      var clock = (SkippableClock)proxy;
      clock._original = original;
      services.Replace(clockType, proxy);
      return clock;
   }

   ///<summary>The transitions and animations that are running.</summary>
   public IReadOnlyList<object> Running => [.._subscriptions];

   ///<summary>Sets the clock forward by <paramref name="time"/>, which ends all transitions and animations that would have ended by then.</summary>
   public void Skip(TimeSpan time)
   {
      _skippedTime += time;
      foreach(var subscription in _subscriptions.ToArray()) subscription.OnNext(_originalTime);
   }

   protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
      targetMethod!.Name == nameof(IObservable<TimeSpan>.Subscribe) && args is [IObserver<TimeSpan> observer]
         ? new Subscription(this, observer)
         : targetMethod.InvokeWithoutWrappingExceptions(_original, args);

   sealed class Subscription : IObserver<TimeSpan>, IDisposable
   {
      readonly SkippableClock _clock;
      readonly IObserver<TimeSpan> _observer;
      readonly IDisposable _originalSubscription;
      bool _isDisposed;

      public Subscription(SkippableClock clock, IObserver<TimeSpan> observer)
      {
         (_clock, _observer) = (clock, observer);
         clock._subscriptions.Add(this);
         _originalSubscription = ((IObservable<TimeSpan>)clock._original).Subscribe(this);
      }

      public void OnNext(TimeSpan value)
      {
         _clock._originalTime = value;
         if(!_isDisposed) _observer.OnNext(value + _clock._skippedTime);
      }

      public void OnCompleted() => _observer.OnCompleted();
      public void OnError(Exception error) => _observer.OnError(error);

      public void Dispose()
      {
         _isDisposed = true;
         _clock._subscriptions.Remove(this);
         _originalSubscription.Dispose();
      }
   }
}
