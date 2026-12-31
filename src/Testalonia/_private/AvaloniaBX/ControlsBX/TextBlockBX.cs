using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class TextBlockBX
{
   extension(TextBlock @this)
   {
      ///<summary>The text as a person reads it: also when it consists of <see cref="TextBlock.Inlines"/>, and without the underscore that marks an access key.</summary>
      public string ShownText => (@this switch
      {
         AccessText accessText             => accessText.Text?.WithoutAccessKeyMarker(),
         { Inlines: { Count: > 0 } inlines } => inlines.Text,
         _                                 => @this.Text
      } ?? "").Trim();
   }

   extension(IEnumerable<TextBlock> @this)
   {
      ///<summary>What they show, as a person reads it: one after the other, with a space between them.</summary>
      public string JoinShownTexts() => string.Join(" ", @this.Select(it => it.ShownText));
   }
}
