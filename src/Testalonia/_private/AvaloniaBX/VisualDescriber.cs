using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.SystemBX;

namespace Testalonia._private.AvaloniaBX;

///<summary>Names a visual for a message, by what a person sees of it.</summary>
static class VisualDescriber
{
   public static string Describe(Visual visual) => visual switch
   {
      Window window   => DescribeWindow(window),
      Control control => DescribeControl(control),
      _               => $"a {visual.GetType().Name}"
   };

   static string DescribeWindow(Window window) =>
      string.IsNullOrEmpty(window.Title)
         ? $"the {window.GetType().Name} without a title"
         : $"the {(window.IsDialog ? "dialog" : "window")} \"{window.Title}\"";

   static string DescribeControl(Control control)
   {
      var type = control.GetType().Name;
      if(GetText(control) is { Length: > 0 } text) return $"the {type} \"{text.Shorten()}\"";
      return string.IsNullOrEmpty(control.Name) ? $"a {type}" : $"the {type} named {control.Name}";
   }

   ///<summary>The text that a person sees on the control, or else its automation name. Null when there is none.</summary>
   static string? GetText(Control control) => GetOwnText(control) ?? AutomationProperties.GetName(control) ?? GetTextOfContent(control);

   static string? GetOwnText(Control control) => control switch
   {
      TextBlock textBlock                              => textBlock.ShownText,
      HeaderedItemsControl { Header: string header }   => header.WithoutAccessKeyMarker(),
      HeaderedContentControl { Header: string header } => header.WithoutAccessKeyMarker(),
      ContentControl { Content: string content }       => content.WithoutAccessKeyMarker(),
      _                                                => null
   };

   static string? GetTextOfContent(Control control) => control is ContentControl or MenuItem ? control.VisibleTextBlocks.JoinShownTexts() : null;
}
