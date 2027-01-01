using Avalonia.Input;

namespace Testalonia._private.Input;

///<summary>Maps between the characters and the keys of the US keyboard layout.</summary>
static class UsKeyboard
{
   static readonly Dictionary<char, (PhysicalKey Key, bool Shift)> KeysByCharacter = MapKeys();

   static readonly (KeyModifiers Modifier, PhysicalKey Key)[] ModifierKeys =
   [
      (KeyModifiers.Control, PhysicalKey.ControlLeft),
      (KeyModifiers.Alt, PhysicalKey.AltLeft),
      (KeyModifiers.Shift, PhysicalKey.ShiftLeft),
      (KeyModifiers.Meta, PhysicalKey.MetaLeft)
   ];

   ///<summary>Null when the layout has no key for <paramref name="character"/>.</summary>
   public static (PhysicalKey Key, bool Shift)? FindKey(char character) => character switch
   {
      '\n' => (PhysicalKey.Enter, false),
      '\t' => (PhysicalKey.Tab, false),
      _    => KeysByCharacter.TryGetValue(character, out var key) ? key : null
   };

   ///<summary>The text that <paramref name="key"/> produces while <paramref name="modifiers"/> are held down. Null when it produces none, as Enter does, and as every key does while Ctrl is held down.</summary>
   public static string? FindText(PhysicalKey key, RawInputModifiers modifiers)
   {
      const RawInputModifiers shortcutModifiers = RawInputModifiers.Control | RawInputModifiers.Alt | RawInputModifiers.Meta;
      return (modifiers & shortcutModifiers) == RawInputModifiers.None ? FindText(key, modifiers.HasFlag(RawInputModifiers.Shift)) : null;
   }

   public static IEnumerable<PhysicalKey> GetModifierKeys(KeyModifiers modifiers) => ModifierKeys.Where(it => modifiers.HasFlag(it.Modifier)).Select(it => it.Key);

   public static RawInputModifiers GetModifier(PhysicalKey key) => key switch
   {
      PhysicalKey.ControlLeft or PhysicalKey.ControlRight => RawInputModifiers.Control,
      PhysicalKey.AltLeft or PhysicalKey.AltRight         => RawInputModifiers.Alt,
      PhysicalKey.ShiftLeft or PhysicalKey.ShiftRight     => RawInputModifiers.Shift,
      PhysicalKey.MetaLeft or PhysicalKey.MetaRight       => RawInputModifiers.Meta,
      _                                                   => RawInputModifiers.None
   };

   static string? FindText(PhysicalKey key, bool shift) => key.ToQwertyKeySymbol(shift) is { Length: > 0 } symbol && !symbol.Any(char.IsControl) ? symbol : null;

   static Dictionary<char, (PhysicalKey Key, bool Shift)> MapKeys()
   {
      var keys = new Dictionary<char, (PhysicalKey Key, bool Shift)>();
      foreach(var shift in new[] { false, true })
         foreach(var key in Enum.GetValues<PhysicalKey>().Where(it => !it.ToString().StartsWith("NumPad", StringComparison.Ordinal)))
            if(FindText(key, shift) is { Length: 1 } text) keys.TryAdd(text[0], (key, shift));
      return keys;
   }
}
