using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Testalonia._private.AvaloniaBX.ControlsBX;

static class ControlBX
{
   extension(Control @this)
   {
      ///<summary>The text of its <see cref="ToolTip"/>, whether that is open or not. Null when it has none, or one that isn't a text or a visual.</summary>
      public string? ToolTipText => ToolTip.GetTip(@this) switch
      {
         string text   => text,
         Visual visual => visual.GetSelfAndVisualDescendants().OfType<TextBlock>().JoinShownTexts(),
         _             => null
      };
   }
}
