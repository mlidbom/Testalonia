using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class ControlBX
{
   extension(Control @this)
   {
      ///<summary>The text of the control's <see cref="ToolTip"/>, whether or not the tooltip is open. Null when there is no tooltip, or when its content is neither a string nor a visual.</summary>
      public string? ToolTipText => ToolTip.GetTip(@this) switch
      {
         string text   => text,
         Visual visual => visual.GetSelfAndVisualDescendants().OfType<TextBlock>().JoinDisplayedTexts(),
         _             => null
      };
   }
}
