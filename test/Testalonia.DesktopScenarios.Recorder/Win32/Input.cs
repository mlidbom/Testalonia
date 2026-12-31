using System.Runtime.InteropServices;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>INPUT: something that the mouse or the keyboard does.</summary>
[StructLayout(LayoutKind.Sequential)]
struct Input
{
   const uint MouseType = 0;
   const uint KeyboardType = 1;

   uint _type;
   InputData _data;

   public static Input FromMouse(MouseInputFlags flags) => new() { _type = MouseType, _data = new InputData { Mouse = new MouseInput { Flags = flags } } };

   public static Input FromKey(ushort virtualKey, KeyboardInputFlags flags) => new() { _type = KeyboardType, _data = new InputData { Keyboard = new KeyboardInput { VirtualKey = virtualKey, Flags = flags } } };

   [StructLayout(LayoutKind.Explicit)]
   struct InputData
   {
      [FieldOffset(0)] public MouseInput Mouse;
      [FieldOffset(0)] public KeyboardInput Keyboard;
   }

   [StructLayout(LayoutKind.Sequential)]
   struct MouseInput
   {
      public int X, Y;
      public uint Data;
      public MouseInputFlags Flags;
      public uint Time;
      public nint ExtraInformation;
   }

   [StructLayout(LayoutKind.Sequential)]
   struct KeyboardInput
   {
      public ushort VirtualKey, ScanCode;
      public KeyboardInputFlags Flags;
      public uint Time;
      public nint ExtraInformation;
   }
}
