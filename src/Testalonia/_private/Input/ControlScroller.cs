using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaBX;

namespace Testalonia._private.Input;

///<summary>Scrolls a control into view with the mouse wheel, one notch at a time.</summary>
sealed class ControlScroller(MouseInput input, MouseTargetFinder targets)
{
   ///<exception cref="ImpossibleUserActionException">The control is not shown, or the mouse wheel cannot bring it into view.</exception>
   public void ScrollIntoView(Control control)
   {
      targets.ThrowIfNotShown(control, MouseAction.ScrollIntoView);
      var finished = new HashSet<(Control Ancestor, Orientation Orientation)>();
      while(FindNextClipping() is {} clipping)
         if(!TurnWheel(control, clipping) || IsOvershot(control, clipping)) finished.Add((clipping.Ancestor, clipping.Orientation));

      targets.ThrowIfNotShown(control, MouseAction.ScrollIntoView); // The application may have removed the control while it was scrolled, such as a row of a list.
      if(control.VisibleBounds is { Width: > 0, Height: > 0 }) return;
      var obstacle = Clipping.FindAll(control).First();
      throw MouseAction.ScrollIntoView.CreateImpossibleException(control, $"it is outside the visible part of {obstacle.Ancestor.Describe()}, and the mouse wheel does not scroll it into that part.");

      // An ancestor that is itself out of view cannot receive the mouse wheel. An outer one has to bring it into view first.
      Clipping? FindNextClipping() => Clipping.FindAll(control).FirstOrDefault(it => it.Ancestor.VisibleBounds is { Width: > 0, Height: > 0 } && !finished.Contains((it.Ancestor, it.Orientation)));
   }

   ///<summary>Whether one notch was more than the control needed, and it is now clipped at the opposite side. Scrolling back would only repeat that.</summary>
   static bool IsOvershot(Control control, Clipping previous) => Clipping.FindAll(control).Any(it => it.Ancestor == previous.Ancestor && it.Direction == -previous.Direction);

   ///<summary>Turns the mouse wheel by one notch over the ancestor that clips <paramref name="control"/>.</summary>
   ///<returns>Whether that scrolled anything: the control, or another control under the mouse pointer, which scrolls first until it reaches its end.</returns>
   bool TurnWheel(Control control, Clipping clipping)
   {
      var receiver = clipping.Ancestor.TemplatedParent as Control ?? clipping.Ancestor; // The presenter in the template of a ScrollViewer clips the content.
      var target = targets.Find(receiver, FindPosition(receiver, clipping.Orientation), MouseAction.Scroll);
      var scrollViewers = FindScrollViewers(target).ToList();
      var before = GetState();
      input.MoveTo(target);
      input.Scroll(target, clipping.Direction);
      return !GetState().SequenceEqual(before);

      IEnumerable<Point?> GetState() => [control.TranslatePoint(default, clipping.Ancestor), ..scrollViewers.Select(it => (Point?)new Point(it.Offset.X, it.Offset.Y))];
   }

   ///<summary>A position in <paramref name="receiver"/> at which no other control scrolls instead, such as a list in a page. Null, which means the center, when there is none.</summary>
   Point? FindPosition(Control receiver, Orientation orientation)
   {
      if(TopLevel.GetTopLevel(receiver) is not {} topLevel) return null;
      var area = targets.GetReachablePart(receiver, topLevel);
      return new[] { (0.5, 0.5), (0.5, 0.1), (0.5, 0.9), (0.1, 0.5), (0.9, 0.5) }.Select(it => (Point?)new Point(area.X + area.Width * it.Item1, area.Y + area.Height * it.Item2)).FirstOrDefault(IsFree);

      bool IsFree(Point? position) =>
         receiver.TranslatePoint(position!.Value, topLevel) is {} point
      && topLevel.InputHitTest(point, enabledElementsOnly: false) is Visual hitVisual
      && hitVisual.GetSelfAndVisualAncestors().Contains(receiver)
      && !hitVisual.GetSelfAndVisualAncestors().TakeWhile(it => it != receiver).OfType<ScrollViewer>().Any(CanScroll);

      bool CanScroll(ScrollViewer viewer) => orientation == Orientation.Vertical ? viewer.Extent.Height > viewer.Viewport.Height : viewer.Extent.Width > viewer.Viewport.Width;
   }

   static IEnumerable<ScrollViewer> FindScrollViewers(MouseTarget target) =>
      target.TopLevel.InputHitTest(target.Point, enabledElementsOnly: false) is Visual hitVisual ? hitVisual.GetSelfAndVisualAncestors().OfType<ScrollViewer>() : [];
}
