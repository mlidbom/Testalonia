using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Popups;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

///<summary>Finds where a person would put the mouse to point at a control, or tells why they couldn't.</summary>
sealed class MouseTargetFinder(WindowManager windows, OpenPopups popups, LightDismissLayer lightDismissLayer)
{
   ///<summary>The windows and popups that are on the screen, from the one in front.</summary>
   IEnumerable<TopLevel> TopLevelsFromFront => windows.ShownFromFront.Where(it => it.IsOnScreen).SelectMany(it => popups.Over(it.Window).Reverse().Select(popup => popup.Root).Append<TopLevel>(it.Window));

   ///<summary>The window or popup that the mouse is over at <paramref name="position"/>. Null when nothing is there.</summary>
   public TopLevel? FindInFront(PixelPoint position) => TopLevelsFromFront.FirstOrDefault(it => TakesMouse(it) && GetBounds(it).Contains(position));

   ///<param name="control">The control to point at.</param>
   ///<param name="at">The point in it. Null for the middle of what is seen of it.</param>
   ///<param name="action">What the person wants to do there, for the message, such as "clicked".</param>
   ///<param name="mustBeEnabled">Whether that takes an enabled control.</param>
   ///<exception cref="ImpossibleUserActionException">A person couldn't.</exception>
   public MouseTarget Find(Control control, Point? at, string action, bool mustBeEnabled)
   {
      if(TopLevel.GetTopLevel(control) is not {} topLevel || !topLevel.IsVisible) throw Impossible("it isn't in a window that is shown.");
      var window = topLevel is PopupRoot && popups.Find(topLevel) is {} popup ? popups.WindowOf(popup) : topLevel;
      if(windows.Find(window) is {} managed)
      {
         if(!managed.IsOnScreen) throw Impossible($"{ControlDescription.Describe(managed.Window)} is minimized.");
         if(managed.BlockingDialog is {} dialog) throw Impossible($"{ControlDescription.Describe(dialog)} is open and blocks {ControlDescription.Describe(managed.Window)}.");
      }

      if(!control.IsEffectivelyVisible) throw Impossible(control.IsVisible ? $"{ControlDescription.Describe(control.GetVisualAncestors().First(it => !it.IsVisible))}, which it is in, is hidden." : "it's hidden.");
      if(mustBeEnabled && !control.IsEffectivelyEnabled) throw Impossible(control.IsEnabled ? $"{ControlDescription.Describe(control.GetVisualAncestors().OfType<InputElement>().First(it => !it.IsEffectivelyEnabled && (it.GetVisualParent() as InputElement)?.IsEffectivelyEnabled != false))}, which it is in, is disabled." : "it's disabled.");

      if(control.Bounds.Width <= 0 || control.Bounds.Height <= 0) throw Impossible("it has no size.");
      var visiblePart = GetVisiblePart(control);
      if(at is {} wanted && !new Rect(control.Bounds.Size).Contains(wanted)) throw Impossible($"the point {wanted} is outside of it. Its size is {control.Bounds.Size}.");
      if(visiblePart is not { Width: > 0, Height: > 0 } || at is {} point && !visiblePart.Contains(point)) throw Impossible("it's scrolled or cut off out of sight there.");

      var target = new MouseTarget(topLevel, control.TranslatePoint(at ?? visiblePart.Center, topLevel)!.Value);
      if(windows.Find(window) is not null && FindInFront(topLevel.PointToScreen(target.Point)) is var inFront && inFront != topLevel)
         throw Impossible(inFront is null ? "it's outside of the window." : $"{DescribeTopLevel(inFront)} is in front of it.{(inFront is Window ? $" Bring its window to the front first, with {nameof(IDesktop)}.{nameof(IDesktop.SwitchTo)}." : "")}");
      if(topLevel.InputHitTest(target.Point, enabledElementsOnly: false) is not Visual reached) throw Impossible("the mouse goes through it: it has no background there, or IsHitTestVisible is false.");
      if(lightDismissLayer.Is(reached) && control is not TopLevel) throw Impossible("a menu or a list is open, and a click beside it only closes it. Close it first, such as with Escape.");
      if(reached != control && !control.IsVisualAncestorOf(reached) && !IsPartOf(reached, control)) throw Impossible($"{ControlDescription.Describe(reached)} is in front of it.");
      return target;

      ImpossibleUserActionException Impossible(string reason) => new($"{Capitalize(ControlDescription.Describe(control))} can't be {action}: {reason}");
   }

   ///<summary>Where <paramref name="control"/> is, for a mouse that already has a button held down, and can be moved anywhere.</summary>
   public static PixelPoint FindPosition(Control control, Point? at) => TopLevel.GetTopLevel(control) is { IsVisible: true }
                                                                           ? control.PointToScreen(at ?? new Rect(control.Bounds.Size).Center)
                                                                           : throw new ImpossibleUserActionException($"The mouse can't be moved to {ControlDescription.Describe(control)}: it isn't in a window that is shown.");

   static bool TakesMouse(TopLevel topLevel) => topLevel is not PopupRoot { Parent: Popup { IsHitTestVisible: false } } && topLevel.IsHitTestVisible;

   ///<summary>Whether what is hit is drawn for the control in another branch of the tree, such as the content of a tab for its tab control.</summary>
   static bool IsPartOf(Visual reached, Control control) => reached.GetSelfAndVisualAncestors().OfType<Control>().Any(it => it.TemplatedParent == control);

   static PixelRect GetBounds(TopLevel topLevel) => new(topLevel.PointToScreen(default), PixelSize.FromSize(topLevel.ClientSize, topLevel.RenderScaling));

   ///<summary>The part of the control that nothing cuts off, such as the edge of a list that it's scrolled partly out of. In the control's own coordinates.</summary>
   static Rect GetVisiblePart(Control control) =>
      control.GetVisualAncestors()
             .Where(it => it.ClipToBounds || it is TopLevel)
             .Aggregate(new Rect(control.Bounds.Size), (visible, clipping) => clipping.TransformToVisual(control) is {} transform ? visible.Intersect(new Rect(clipping.Bounds.Size).TransformToAABB(transform)) : visible);

   static string DescribeTopLevel(TopLevel topLevel) => topLevel is Window ? ControlDescription.Describe(topLevel) : "an open menu, list or other popup";

   static string Capitalize(string text) => $"{char.ToUpperInvariant(text[0])}{text[1..]}";
}
