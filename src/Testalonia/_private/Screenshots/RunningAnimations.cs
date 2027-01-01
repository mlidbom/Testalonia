using Avalonia.Rendering.Composition;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Screenshots;

///<summary>PROTOTYPE. The transitions and animations of the application that are running.</summary>
sealed class RunningAnimations(SkippableClock clock, TopLevelStack topLevels, UiThread uiThread)
{
   static readonly TimeSpan SkippedTime = TimeSpan.FromSeconds(10.35); // Not a whole number of seconds: a progress ring would otherwise be where it began, where some themes draw nothing but a dot.

   readonly CompositorClock _compositorClock = new();

   ///<summary>
   /// Skips to the end of all animations that end within <see cref="SkippedTime"/>, including those that start when others end. Must be called on the UI thread, after <see cref="UiThread.RunUntilIdle"/>.<br/>
   /// Endless animations continue from another position.
   ///</summary>
   public void SkipToEnd()
   {
      const int maxRounds = 10; // An application can start a new animation each time one ends.
      for(var round = 0; round < maxRounds; round++)
      {
         var running = clock.Running;
         clock.Skip(SkippedTime);
         foreach(var compositor in topLevels.TopLevelsBackToFront.Select(it => ElementComposition.GetElementVisual(it)?.Compositor).OfType<Compositor>().Distinct()) _compositorClock.Skip(compositor, SkippedTime);
         uiThread.RunUntilIdle();
         if(clock.Running.All(running.Contains)) return; // Only endless and very long ones are left.
      }
   }
}
