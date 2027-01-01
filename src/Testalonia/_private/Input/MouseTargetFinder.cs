using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Popups;
using Testalonia._private.TopLevels;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

///<summary>Determines the target position of a mouse action on a control, or the obstacle that makes the action impossible.</summary>
sealed class MouseTargetFinder(DesktopScreen screen, WindowManager windows, OpenPopups popups, TopLevelStack topLevels, LightDismissLayerType lightDismissLayerType)
{
   ///<param name="control">The control on which the action is performed.</param>
   ///<param name="position">The target position in the control. The center of the part of the control that is visible and on the screen when null.</param>
   ///<param name="action">The action.</param>
   ///<exception cref="ImpossibleUserActionException">The action is not possible.</exception>
   public MouseTarget Find(Control control, Point? position, MouseAction action)
   {
      ThrowIfNotShown(control, action);
      if(FindBoundsObstacle(control, position) is {} boundsObstacle) throw action.CreateImpossibleException(control, boundsObstacle);
      var topLevel = TopLevel.GetTopLevel(control)!;
      var window = windows.Find(popups.FindWindow(topLevel));

      var target = new MouseTarget(topLevel, control.TranslatePoint(position ?? GetReachablePart(control, topLevel).Center, topLevel)!.Value);
      if((FindScreenObstacle(target) ?? FindTopLevelObstacle(window, target) ?? FindElementObstacle(control, target, action)) is {} targetObstacle) throw action.CreateImpossibleException(control, targetObstacle);
      return target;
   }

   ///<exception cref="ImpossibleUserActionException">The action is not possible wherever <paramref name="control"/> is in its window: it is hidden or disabled, or its window is not shown, is minimized or is blocked by a modal dialog.</exception>
   public void ThrowIfNotShown(Control control, MouseAction action)
   {
      if(FindObstacle() is {} obstacle) throw action.CreateImpossibleException(control, obstacle);

      string? FindObstacle()
      {
         if(TopLevel.GetTopLevel(control) is not { IsVisible: true } topLevel) return "it is not in a window or popup that is shown.";
         return FindWindowObstacle(windows.Find(popups.FindWindow(topLevel))) ?? FindStateObstacle(control, action) ?? FindSizeObstacle(control);
      }
   }

   ///<summary>The position at which the mouse pointer stops when it is moved to <paramref name="control"/> while a button is held down. It can then reach any position on the screen, such as a covered control.</summary>
   ///<param name="control">The control to which the mouse pointer is moved.</param>
   ///<param name="position">The target position in the control, or outside it. The center of the control when null.</param>
   ///<exception cref="ImpossibleUserActionException">The control is not shown. Or <paramref name="position"/> is null, and the entire control is outside the screen.</exception>
   public PixelPoint GetDragPosition(Control control, Point? position)
   {
      if(TopLevel.GetTopLevel(control) is not { IsVisible: true } topLevel) throw CreateImpossibleUserActionException("it is not in a window or popup that is shown.");
      if(position is null && !GetMouseArea(control, topLevel).Intersects(control.LocalBounds)) throw CreateImpossibleUserActionException(screen.OutsideReason);
      return screen.StopAtEdge(control.PointToScreen(position ?? control.LocalBounds.Center));

      ImpossibleUserActionException CreateImpossibleUserActionException(string reason) => new($"The mouse pointer cannot be moved to {control.Describe()}: {reason}");
   }

   ///<summary>The part of <paramref name="control"/> that is visible and on the screen, in the control's own coordinates. The entire visible part when none of it is on the screen.</summary>
   public Rect GetReachablePart(Control control, TopLevel topLevel)
   {
      var reachablePart = control.VisibleBounds.Intersect(GetMouseArea(control, topLevel));
      return reachablePart is { Width: > 0, Height: > 0 } ? reachablePart : control.VisibleBounds;
   }

   ///<summary>The positions that the mouse pointer can reach, in the coordinates of <paramref name="control"/>.</summary>
   Rect GetMouseArea(Control control, TopLevel topLevel)
   {
      var mouseArea = new Rect(topLevel.PointToClient(screen.MouseArea.TopLeft), topLevel.PointToClient(screen.MouseArea.BottomRight));
      return topLevel.TransformToVisual(control) is {} transform ? mouseArea.TransformToAABB(transform) : control.LocalBounds;
   }

   string? FindScreenObstacle(MouseTarget target) => screen.MouseArea.ContainsExclusive(target.Position) ? null : screen.OutsideReason;

   static string? FindWindowObstacle(ManagedWindow? window) => window switch
   {
      { IsOnScreen: false }         => $"{window.Window.Describe()} or its owner is minimized.",
      { BlockingDialog: {} dialog } => $"{dialog.Describe()} is modal and blocks input to {window.Window.Describe()}.",
      _                             => null
   };

   static string? FindStateObstacle(Control control, MouseAction action)
   {
      if(!control.IsVisible) return "it is hidden.";
      if(!control.IsEffectivelyVisible) return $"{control.GetVisualAncestors().First(it => !it.IsVisible).Describe()}, which contains it, is hidden.";
      if(!action.RequiresEnabledControl || control.IsEffectivelyEnabled) return null;
      if(!control.IsEnabled) return "it is disabled.";
      if(control.GetVisualAncestors().OfType<InputElement>().FirstOrDefault(IsOutermostDisabled) is {} container) return $"{container.Describe()}, which contains it, is disabled.";
      return HasNonExecutableCommand() ? "it is disabled, because its Command cannot execute." : "it is disabled.";

      static bool IsOutermostDisabled(InputElement element) => !element.IsEffectivelyEnabled && element.GetVisualParent() is not InputElement { IsEffectivelyEnabled: false };
      bool HasNonExecutableCommand() => control is ICommandSource { Command: {} command } source && !command.CanExecute(source.CommandParameter);
   }

   static string? FindSizeObstacle(Control control) => control.Bounds is { Width: > 0, Height: > 0 } ? null : "its width or height is 0.";

   static string? FindBoundsObstacle(Control control, Point? position)
   {
      if(position is {} requestedPosition && !control.LocalBounds.Contains(requestedPosition)) return $"the position {requestedPosition} is outside its bounds. Its size is {control.Bounds.Size}.";
      var visibleBounds = control.VisibleBounds;
      var isInView = visibleBounds is { Width: > 0, Height: > 0 } && (position is not {} point || visibleBounds.Contains(point));
      return isInView ? null : "it is scrolled out of view or clipped at the target position.";
   }

   string? FindTopLevelObstacle(ManagedWindow? window, MouseTarget target)
   {
      if(window is null) return null; // The stack contains only windows and the popups that are open over them.
      var frontmostTopLevel = topLevels.HitTest(target.Position);
      if(frontmostTopLevel == target.TopLevel) return null;
      return frontmostTopLevel switch
      {
         null   => "no window or popup receives mouse input at the target position. The position is outside its window, or IsHitTestVisible of the window is false.",
         Window => $"{frontmostTopLevel.Describe()} covers it at the target position. Bring the window that contains it to the front first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}.",
         _      => "an open popup, such as a menu or a drop-down list, covers it at the target position."
      };
   }

   string? FindElementObstacle(Control control, MouseTarget target, MouseAction action)
   {
      var hitVisual = target.TopLevel.InputHitTest(target.Point, enabledElementsOnly: false) as Visual;
      if(hitVisual is null || control is TopLevel || !lightDismissLayerType.IsInstance(hitVisual)) return FindCoveringObstacle(control, hitVisual);
      var layer = new LightDismissLayer(hitVisual, target.TopLevel);
      return FindLightDismissObstacle(layer, action) ?? FindCoveringObstacle(control, layer.HitTestBelow(target.Point));
   }

   static string? FindLightDismissObstacle(LightDismissLayer layer, MouseAction action)
   {
      const string advice = "Close the popup first. Escape closes a menu or a drop-down list.";
      if(!action.IsPress) return $"a popup, such as a menu or a drop-down list, is open, and the other controls in its window receive no mouse moves and no mouse wheel input until the popup is closed. {advice}";
      return layer.PassesPressOn ? null : $"a popup, such as a menu or a drop-down list, is open, and a click outside the popup only closes it. {advice}";
   }

   ///<param name="control">The control on which the action is performed.</param>
   ///<param name="hitVisual">The visual that receives the mouse input at the target position. Null when there is none.</param>
   static string? FindCoveringObstacle(Control control, Visual? hitVisual)
   {
      if(hitVisual is null) return "no control receives mouse input at the target position. The control has no background there, or its IsHitTestVisible is false.";
      return IsPartOf(hitVisual, control) ? null : $"{hitVisual.Describe()} receives the mouse input at the target position instead. It covers the control, or IsHitTestVisible of the control is false.";
   }

   ///<summary>Whether <paramref name="visual"/> is <paramref name="control"/> or its visual descendant, or belongs to its template in another branch of the visual tree, such as the content of a tab for its tab control.</summary>
   static bool IsPartOf(Visual visual, Control control) => visual == control || control.IsVisualAncestorOf(visual) || visual.GetSelfAndVisualAncestors().OfType<Control>().Any(it => it.TemplatedParent == control);
}
