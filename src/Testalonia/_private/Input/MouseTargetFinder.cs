using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Popups;
using Testalonia._private.SystemBX;
using Testalonia._private.TopLevels;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

///<summary>Finds where a person would put the mouse to point at a control, or the obstacle that keeps them from it.</summary>
sealed class MouseTargetFinder(WindowManager windows, OpenPopups popups, TopLevelStack topLevels, LightDismissLayer lightDismissLayer)
{
   ///<param name="control">The control to point at.</param>
   ///<param name="at">The point in it. Null for the middle of what is seen of it.</param>
   ///<param name="action">What the person wants to do there.</param>
   ///<exception cref="ImpossibleUserActionException">A person couldn't.</exception>
   public MouseTarget Find(Control control, Point? at, MouseAction action)
   {
      if(TopLevel.GetTopLevel(control) is not { IsVisible: true } topLevel) throw Impossible("it isn't in a window that is shown.");
      var window = windows.Find(popups.FindWindow(topLevel));
      if((FindObstacleOfWindow(window) ?? FindObstacleOfState(control, action) ?? FindObstacleOfSight(control, at)) is {} obstacle) throw Impossible(obstacle);

      var target = new MouseTarget(topLevel, control.TranslatePoint(at ?? control.VisiblePart.Center, topLevel)!.Value);
      if((FindTopLevelInFront(window, target) ?? FindElementInFront(control, target)) is {} inFront) throw Impossible(inFront);
      return target;

      ImpossibleUserActionException Impossible(string reason) => new($"{control.Describe().Capitalize()} can't be {action.Participle}: {reason}");
   }

   ///<summary>Where <paramref name="control"/> is, for a mouse that already has a button held down, and can be moved anywhere.</summary>
   public static PixelPoint GetPosition(Control control, Point? at) => TopLevel.GetTopLevel(control) is { IsVisible: true }
                                                                          ? control.PointToScreen(at ?? control.LocalBounds.Center)
                                                                          : throw new ImpossibleUserActionException($"The mouse can't be moved to {control.Describe()}: it isn't in a window that is shown.");

   static string? FindObstacleOfWindow(ManagedWindow? window) => window switch
   {
      { IsOnScreen: false }         => $"{window.Window.Describe()} is minimized.",
      { BlockingDialog: {} dialog } => $"{dialog.Describe()} is open and blocks {window.Window.Describe()}.",
      _                             => null
   };

   static string? FindObstacleOfState(Control control, MouseAction action)
   {
      if(!control.IsVisible) return "it's hidden.";
      if(!control.IsEffectivelyVisible) return $"{control.GetVisualAncestors().First(it => !it.IsVisible).Describe()}, which it is in, is hidden.";
      if(!action.NeedsEnabledControl || control.IsEffectivelyEnabled) return null;
      return control.IsEnabled ? $"{control.GetVisualAncestors().OfType<InputElement>().First(IsOutermostDisabled).Describe()}, which it is in, is disabled." : "it's disabled.";

      static bool IsOutermostDisabled(InputElement element) => !element.IsEffectivelyEnabled && element.GetVisualParent() is not InputElement { IsEffectivelyEnabled: false };
   }

   static string? FindObstacleOfSight(Control control, Point? at)
   {
      if(control.Bounds is not { Width: > 0, Height: > 0 }) return "it has no size.";
      if(at is {} wanted && !control.LocalBounds.Contains(wanted)) return $"the point {wanted} is outside of it. Its size is {control.Bounds.Size}.";
      var visiblePart = control.VisiblePart;
      var isInSight = visiblePart is { Width: > 0, Height: > 0 } && (at is not {} point || visiblePart.Contains(point));
      return isInSight ? null : "it's scrolled or cut off out of sight there.";
   }

   string? FindTopLevelInFront(ManagedWindow? window, MouseTarget target)
   {
      if(window is null) return null; // The stack has only the application's windows, and the popups over them.
      var inFront = topLevels.FindInFront(target.Position);
      if(inFront == target.TopLevel) return null;
      return inFront switch
      {
         null   => "it's outside of the window.",
         Window => $"{inFront.Describe()} is in front of it. Bring its window to the front first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.",
         _      => "an open menu, list or other popup is in front of it."
      };
   }

   string? FindElementInFront(Control control, MouseTarget target)
   {
      if(target.TopLevel.InputHitTest(target.Point, enabledElementsOnly: false) is not Visual reached) return "the mouse goes through it: it has no background there, or IsHitTestVisible is false.";
      if(lightDismissLayer.Is(reached) && control is not TopLevel) return "a menu or a list is open, and a click beside it only closes it. Close it first, such as with Escape.";
      return IsPartOf(reached, control) ? null : $"{reached.Describe()} is in front of it.";
   }

   ///<summary>Whether <paramref name="visual"/> is in <paramref name="control"/>, or is drawn for it in another branch of the tree, such as the content of a tab for its tab control.</summary>
   static bool IsPartOf(Visual visual, Control control) => visual == control || control.IsVisualAncestorOf(visual) || visual.GetSelfAndVisualAncestors().OfType<Control>().Any(it => it.TemplatedParent == control);
}
