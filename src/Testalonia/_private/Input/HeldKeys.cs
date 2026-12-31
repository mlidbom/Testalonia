using Avalonia.Input;

namespace Testalonia._private.Input;

///<summary>The keys of the keyboard that are held down.</summary>
sealed class HeldKeys
{
   readonly List<PhysicalKey> _keys = [];

   public RawInputModifiers Modifiers => _keys.Aggregate(RawInputModifiers.None, (modifiers, key) => modifiers | UsKeyboard.GetModifier(key));

   public bool Contains(PhysicalKey key) => _keys.Contains(key);

   ///<summary>The keys that a person has to press as well to hold down <paramref name="modifiers"/>: none for a modifier that a key is held down for already.</summary>
   public IReadOnlyList<PhysicalKey> GetMissingKeys(KeyModifiers modifiers) => [..UsKeyboard.GetModifierKeys(modifiers).Where(it => !Modifiers.HasFlag(UsKeyboard.GetModifier(it)))];

   public void Add(PhysicalKey key)
   {
      if(!Contains(key)) _keys.Add(key);
   }

   public void Remove(PhysicalKey key) => _keys.Remove(key);

   public void Clear() => _keys.Clear();
}
