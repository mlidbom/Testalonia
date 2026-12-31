using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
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
      public string Describe() => @this switch
      {
         Window window   => DescribeWindow(window),
         Control control => DescribeControl(control),
         _               => $"a {@this.GetType().Name}"
      };
   }

   static string DescribeWindow(Window window) =>
      string.IsNullOrEmpty(window.Title)
         ? $"the {window.GetType().Name} without a title"
         : $"the {(window.IsDialog ? "dialog" : "window")} \"{window.Title}\"";

   static string DescribeControl(Control control)
   {
      var type = control.GetType().Name;
      if(GetText(control) is { Length: > 0 } text) return $"the {type} \"{Shorten(text)}\"";
      return string.IsNullOrEmpty(control.Name) ? $"a {type}" : $"the {type} named {control.Name}";
   }

   ///<summary>The text that a person sees on the control, or else its automation name. Null when there is none.</summary>
   static string? GetText(Control control) => GetOwnText(control) ?? AutomationProperties.GetName(control) ?? GetTextOfContent(control);

   //bug: "_Save" is described with the underscore that marks an access key, and that a person doesn't see. MenuItemSnapshot.WithoutAccessKey removes it from the text of a menu item.
   static string? GetOwnText(Control control) => control switch
   {
      TextBlock textBlock                              => textBlock.Text,
      HeaderedItemsControl { Header: string header }   => header,
      HeaderedContentControl { Header: string header } => header,
      ContentControl { Content: string content }       => content,
      _                                                => null
   };

   static string? GetTextOfContent(Control control) => control is ContentControl or MenuItem ? string.Join(" ", control.VisibleTextBlocks.Select(it => it.Text)) : null;

   static string Shorten(string text)
   {
      const int maxLength = 60;
      return text.Length > maxLength ? $"{text[..maxLength]}…" : text;
   }
}
