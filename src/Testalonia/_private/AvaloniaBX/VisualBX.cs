using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Testalonia._private.AvaloniaBX;

static class VisualBX
{
   extension(Visual @this)
   {
      ///<summary>In the visual's own coordinates.</summary>
      public Rect LocalBounds => new(@this.Bounds.Size);

      ///<summary>The part that nothing cuts off, such as the edge of a list that the visual is scrolled partly out of. In the visual's own coordinates.</summary>
      public Rect VisiblePart =>
         @this.GetVisualAncestors()
              .Where(it => it.ClipToBounds || it is TopLevel)
              .Aggregate(@this.LocalBounds, (visible, clipping) => clipping.TransformToVisual(@this) is {} transform ? visible.Intersect(clipping.LocalBounds.TransformToAABB(transform)) : visible);

      ///<summary>The text blocks in it that aren't hidden.</summary>
      public IEnumerable<TextBlock> VisibleTextBlocks => @this.GetVisualDescendants().OfType<TextBlock>().Where(it => it.IsEffectivelyVisible);

      ///<summary>Names it for a message, such as <c>the Button "Save"</c>, so that whoever reads the message knows which control is meant.</summary>
      public string Describe() => VisualDescriber.Describe(@this);
   }
}
