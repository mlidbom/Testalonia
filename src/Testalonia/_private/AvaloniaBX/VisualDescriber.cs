using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.SystemBX;

namespace Testalonia._private.AvaloniaBX;

///<summary>Describes a visual in an exception message by its type and its displayed text.</summary>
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
      if(GetText(control) is { Length: > 0 } text) return $"the {type} \"{text.Truncate()}\"";
      return string.IsNullOrEmpty(control.Name) ? $"a {type}" : $"the {type} named {control.Name}";
   }

   static string? GetText(Control control) => GetOwnText(control) ?? AutomationProperties.GetName(control) ?? GetContentText(control);

   static string? GetOwnText(Control control) => control switch
   {
      TextBlock textBlock                              => textBlock.DisplayedText,
      HeaderedItemsControl { Header: string header }   => header.RemoveAccessKeyMarker(),
      HeaderedContentControl { Header: string header } => header.RemoveAccessKeyMarker(),
      ContentControl { Content: string content }       => content.RemoveAccessKeyMarker(),
      _                                                => null
   };

   static string? GetContentText(Control control) => control is ContentControl or MenuItem ? control.VisibleTextBlocks.JoinDisplayedTexts() : null;
}
