using Avalonia.Controls;

namespace Testalonia.DesktopScenarios.AvaloniaBX.ControlsBX;

static class WindowBX
{
   extension(Window @this)
   {
      ///<summary>The type of the focused control in the window, or "nothing".</summary>
      internal string DescribeFocus() => @this.FocusManager.GetFocusedElement()?.GetType().Name ?? "nothing";
   }
}
