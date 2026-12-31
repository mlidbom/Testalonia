using Avalonia.Input;

namespace Testalonia._private.AvaloniaBX.InputBX;

static class MouseButtonBX
{
   extension(MouseButton @this)
   {
      ///<summary>As it's told with the input that comes while the button is held down.</summary>
      public RawInputModifiers ToRawInputModifiers() => @this switch
      {
         MouseButton.Left     => RawInputModifiers.LeftMouseButton,
         MouseButton.Right    => RawInputModifiers.RightMouseButton,
         MouseButton.Middle   => RawInputModifiers.MiddleMouseButton,
         MouseButton.XButton1 => RawInputModifiers.XButton1MouseButton,
         MouseButton.XButton2 => RawInputModifiers.XButton2MouseButton,
         _                    => RawInputModifiers.None
      };
   }
}
