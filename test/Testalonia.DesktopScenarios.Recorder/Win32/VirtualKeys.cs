using Avalonia.Input;

namespace Testalonia.DesktopScenarios.Recorder.Win32;

///<summary>VK: the codes that Windows has for the keys.</summary>
static class VirtualKeys
{
   public const ushort ArrowRight = 0x27;
   public const ushort Windows = 0x5B;

   const ushort Shift = 0x10;
   const ushort Control = 0x11;

   public static ushort Get(PhysicalKey key) => key switch
   {
      PhysicalKey.ArrowDown => 0x28,
      PhysicalKey.Enter     => 0x0D,
      PhysicalKey.Escape    => 0x1B,
      PhysicalKey.A         => 0x41,
      _                     => throw new ArgumentOutOfRangeException(nameof(key), key, "No scenario has needed it until now.")
   };

   ///<summary>The keys for <paramref name="modifiers"/>, in the order in which a person presses them.</summary>
   public static IEnumerable<ushort> GetAll(KeyModifiers modifiers)
   {
      if((modifiers & ~(KeyModifiers.Control | KeyModifiers.Shift)) != KeyModifiers.None) throw new ArgumentOutOfRangeException(nameof(modifiers), modifiers, "No scenario has needed it until now.");
      if(modifiers.HasFlag(KeyModifiers.Control)) yield return Control;
      if(modifiers.HasFlag(KeyModifiers.Shift)) yield return Shift;
   }
}
