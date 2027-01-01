using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class TextBlockBX
{
   extension(TextBlock @this)
   {
      ///<summary>The displayed text, including the text of <see cref="TextBlock.Inlines"/>, and without the underscore that marks an access key.</summary>
      public string DisplayedText => (@this switch
      {
         AccessText accessText             => accessText.Text?.RemoveAccessKeyMarker(),
         { Inlines: { Count: > 0 } inlines } => inlines.Text,
         _                                 => @this.Text
      } ?? "").Trim();
   }

   extension(IEnumerable<TextBlock> @this)
   {
      ///<summary>The displayed texts, without the empty ones.</summary>
      public IEnumerable<string> DisplayedTexts => @this.Select(it => it.DisplayedText).Where(it => it.Length > 0);

      ///<summary>Joins the displayed texts, separated by spaces.</summary>
      public string JoinDisplayedTexts() => string.Join(" ", @this.Select(it => it.DisplayedText));
   }
}
