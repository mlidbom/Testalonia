using System.Runtime.InteropServices;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>INPUT: a mouse or keyboard event.</summary>
[StructLayout(LayoutKind.Sequential)]
struct Input
{
   const uint MouseType = 0;
   const uint KeyboardType = 1;

   uint _type;
   InputData _data;

   public static Input FromMouse(MouseInputFlags flags) => new() { _type = MouseType, _data = new InputData { Mouse = new MouseInput { Flags = flags } } };

   ///<param name="flags"><see cref="MouseInputFlags.Wheel"/> or <see cref="MouseInputFlags.HorizontalWheel"/>.</param>
   ///<param name="notches">Positive values scroll up or to the right.</param>
   public static Input FromMouseWheel(MouseInputFlags flags, int notches)
   {
      const int wheelDelta = 120; // WHEEL_DELTA: one notch.
      return new Input { _type = MouseType, _data = new InputData { Mouse = new MouseInput { Flags = flags, Data = unchecked((uint)(notches * wheelDelta)) } } };
   }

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
