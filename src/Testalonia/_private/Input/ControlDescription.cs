using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace Testalonia._private.Input;

///<summary>Names controls in messages, so that whoever reads one knows which control is meant.</summary>
static class ControlDescription
{
   ///<summary>Such as <c>the Button "Save"</c>.</summary>
   public static string Describe(Visual visual)
   {
      var type = visual.GetType().Name;
      if(visual is Window window) return string.IsNullOrEmpty(window.Title) ? $"the {type} without a title" : $"the {(window.IsDialog ? "dialog" : "window")} \"{window.Title}\"";
      if(visual is not Control control) return $"a {type}";
      var text = GetText(control);
      if(!string.IsNullOrEmpty(text)) return $"the {type} \"{text}\"";
      return string.IsNullOrEmpty(control.Name) ? $"a {type}" : $"the {type} named {control.Name}";
   }

   ///<summary>The text that a person sees on the control, or else its automation name. Null when there is none.</summary>
   public static string? GetText(Control control)
   {
      const int longestText = 60;
      var text = control switch
      {
         TextBlock textBlock                         => textBlock.Text,
         HeaderedItemsControl { Header: string header } => header,
         HeaderedContentControl { Header: string header } => header,
         ContentControl { Content: string content }  => content,
         TextBox or TopLevel                         => null,
         _                                           => null
      };
      text ??= AutomationProperties.GetName(control);
      if(text is null && control is ContentControl or MenuItem) text = string.Join(" ", control.GetVisualDescendants().OfType<TextBlock>().Where(it => it.IsEffectivelyVisible).Select(it => it.Text));
      return text is { Length: > longestText } ? $"{text[..longestText]}…" : text;
   }
}
