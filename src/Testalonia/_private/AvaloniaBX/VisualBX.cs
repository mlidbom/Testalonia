using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Testalonia._private.AvaloniaBX;

static class VisualBX
{
   extension(Visual @this)
   {
      ///<summary>The bounds in the visual's own coordinates.</summary>
      public Rect LocalBounds => new(@this.Bounds.Size);

      ///<summary>The part that no ancestor clips, such as a list in which the visual is partly scrolled out of view. In the visual's own coordinates.</summary>
      public Rect VisiblePart =>
         @this.GetVisualAncestors()
              .Where(it => it.ClipToBounds || it is TopLevel)
              .Aggregate(@this.LocalBounds, (visible, clipping) => clipping.TransformToVisual(@this) is {} transform ? visible.Intersect(clipping.LocalBounds.TransformToAABB(transform)) : visible);

      public IEnumerable<TextBlock> VisibleTextBlocks => @this.GetVisualDescendants().OfType<TextBlock>().Where(it => it.IsEffectivelyVisible);

      ///<summary>Returns a description that identifies the visual in an exception message, such as <c>the Button "Save"</c>.</summary>
      public string Describe() => VisualDescriber.Describe(@this);
   }
}
