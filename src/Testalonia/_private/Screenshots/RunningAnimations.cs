using Avalonia.Rendering.Composition;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Screenshots;

///<summary>The transitions and animations of the application that are running. They can skip to their end, so that a screenshot shows the windows as they are after them.</summary>
sealed class RunningAnimations(UiThread uiThread, TopLevelStack topLevels)
{
   ///<summary>Longer than animations that end usually take. Not a whole number of seconds, because a progress ring could then be where its turn began, where it is hardly visible.</summary>
   static readonly TimeSpan SkippedTime = TimeSpan.FromSeconds(10.35);

   readonly AnimationClock _clock = AnimationClock.Create();
   readonly CompositorClock _compositorClock = new();

   ///<summary>Must be called on the UI thread, after <see cref="Avalonia.Application.RegisterServices"/>, and before the application starts an animation.</summary>
   public void InstallClock() => _clock.Install();

   ///<summary>
   /// Ends all animations that take less than <see cref="SkippedTime"/>, and those that the application starts when they end. Endless animations continue from another position.<br/>
   /// Must be called on the UI thread, after <see cref="UiThread.RunUntilIdle"/>.
   ///</summary>
   public void SkipToEnd()
   {
      const int maxSkips = 10; // An application can start an animation again each time it ends.
      for(var skip = 0; skip < maxSkips; skip++)
      {
         var runningBefore = _clock.RunningAnimations;
         Skip();
         if(_clock.RunningAnimations.SequenceEqual(runningBefore)) return; // No animation has ended, which could have started another one.
      }
   }

   void Skip()
   {
      _clock.Skip(SkippedTime);
      foreach(var compositor in Compositors) _compositorClock.Skip(compositor, SkippedTime);
      uiThread.RunUntilIdle();
   }

   IEnumerable<Compositor> Compositors => topLevels.TopLevelsBackToFront.Select(it => ElementComposition.GetElementVisual(it)?.Compositor).OfType<Compositor>().Distinct();
}
