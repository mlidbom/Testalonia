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

///<summary>Determines the target position of a mouse action on a control, or the obstacle that makes the action impossible.</summary>
sealed class MouseTargetFinder(WindowManager windows, OpenPopups popups, TopLevelStack topLevels, LightDismissLayer lightDismissLayer)
{
   ///<param name="control">The control on which the action is performed.</param>
   ///<param name="at">The target position in the control. The center of the visible part of the control when null.</param>
   ///<param name="action">The action.</param>
   ///<exception cref="ImpossibleUserActionException">The action is not possible.</exception>
   public MouseTarget Find(Control control, Point? at, MouseAction action)
   {
      if(TopLevel.GetTopLevel(control) is not { IsVisible: true } topLevel) throw Impossible("it is not in a window or popup that is shown.");
      var window = windows.Find(popups.FindWindow(topLevel));
      if((FindObstacleOfWindow(window) ?? FindObstacleOfState(control, action) ?? FindObstacleOfSight(control, at)) is {} obstacle) throw Impossible(obstacle);

      var target = new MouseTarget(topLevel, control.TranslatePoint(at ?? control.VisiblePart.Center, topLevel)!.Value);
      if((FindTopLevelInFront(window, target) ?? FindElementInFront(control, target)) is {} inFront) throw Impossible(inFront);
      return target;

      ImpossibleUserActionException Impossible(string reason) => new($"{control.Describe().Capitalize()} cannot be {action.Participle}: {reason}");
   }

   ///<summary>The position of <paramref name="control"/> on the screen, for a mouse move while a button is held down. The mouse pointer can then reach any position.</summary>
   public static PixelPoint GetPosition(Control control, Point? at) => TopLevel.GetTopLevel(control) is { IsVisible: true }
                                                                          ? control.PointToScreen(at ?? control.LocalBounds.Center)
                                                                          : throw new ImpossibleUserActionException($"The mouse pointer cannot be moved to {control.Describe()}: the control is not in a window or popup that is shown.");

   static string? FindObstacleOfWindow(ManagedWindow? window) => window switch
   {
      { IsOnScreen: false }         => $"{window.Window.Describe()} or its owner is minimized.",
      { BlockingDialog: {} dialog } => $"{dialog.Describe()} is modal and blocks input to {window.Window.Describe()}.",
      _                             => null
   };

   static string? FindObstacleOfState(Control control, MouseAction action)
   {
      if(!control.IsVisible) return "it is hidden.";
      if(!control.IsEffectivelyVisible) return $"{control.GetVisualAncestors().First(it => !it.IsVisible).Describe()}, which contains it, is hidden.";
      if(!action.NeedsEnabledControl || control.IsEffectivelyEnabled) return null;
      if(!control.IsEnabled) return "it is disabled.";
      if(control.GetVisualAncestors().OfType<InputElement>().FirstOrDefault(IsOutermostDisabled) is {} container) return $"{container.Describe()}, which contains it, is disabled.";
      return HasCommandThatCannotExecute() ? "it is disabled, because its Command cannot execute." : "it is disabled.";

      static bool IsOutermostDisabled(InputElement element) => !element.IsEffectivelyEnabled && element.GetVisualParent() is not InputElement { IsEffectivelyEnabled: false };
      bool HasCommandThatCannotExecute() => control is ICommandSource { Command: {} command } source && !command.CanExecute(source.CommandParameter);
   }

   static string? FindObstacleOfSight(Control control, Point? at)
   {
      if(control.Bounds is not { Width: > 0, Height: > 0 }) return "its width or height is 0.";
      if(at is {} wanted && !control.LocalBounds.Contains(wanted)) return $"the position {wanted} is outside its bounds. Its size is {control.Bounds.Size}.";
      var visiblePart = control.VisiblePart;
      var isInSight = visiblePart is { Width: > 0, Height: > 0 } && (at is not {} point || visiblePart.Contains(point));
      return isInSight ? null : "it is scrolled out of view or clipped at the target position.";
   }

   string? FindTopLevelInFront(ManagedWindow? window, MouseTarget target)
   {
      if(window is null) return null; // The stack contains only windows and the popups that are open over them.
      var inFront = topLevels.FindInFront(target.Position);
      if(inFront == target.TopLevel) return null;
      return inFront switch
      {
         null   => "no window or popup receives mouse input at the target position. The position is outside its window, or IsHitTestVisible of the window is false.",
         Window => $"{inFront.Describe()} covers it at the target position. Bring the window that contains it to the front first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.",
         _      => "an open popup, such as a menu or a drop-down list, covers it at the target position."
      };
   }

   string? FindElementInFront(Control control, MouseTarget target)
   {
      if(target.TopLevel.InputHitTest(target.Point, enabledElementsOnly: false) is not Visual reached) return "no control receives mouse input at the target position. The control has no background there, or its IsHitTestVisible is false.";
      if(lightDismissLayer.Is(reached) && control is not TopLevel) return "a menu or drop-down list is open, and a click outside the menu or list only closes it. Close it first, for example by pressing Escape.";
      return IsPartOf(reached, control) ? null : $"{reached.Describe()} receives the mouse input at the target position instead. It covers the control, or IsHitTestVisible of the control is false.";
   }

   ///<summary>Whether <paramref name="visual"/> is <paramref name="control"/> or its visual descendant, or belongs to its template in another branch of the visual tree, such as the content of a tab for its tab control.</summary>
   static bool IsPartOf(Visual visual, Control control) => visual == control || control.IsVisualAncestorOf(visual) || visual.GetSelfAndVisualAncestors().OfType<Control>().Any(it => it.TemplatedParent == control);
}
