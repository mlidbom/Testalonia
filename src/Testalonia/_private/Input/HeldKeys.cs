using Avalonia.Input;

namespace Testalonia._private.Input;

sealed class HeldKeys
{
   readonly List<PhysicalKey> _keys = [];

   public RawInputModifiers Modifiers => _keys.Aggregate(RawInputModifiers.None, (modifiers, key) => modifiers | UsKeyboard.GetModifier(key));

   public bool Contains(PhysicalKey key) => _keys.Contains(key);

   ///<summary>The keys that must also be pressed for all <paramref name="modifiers"/> to be held down. Contains no key for a modifier that is already held down.</summary>
   public IReadOnlyList<PhysicalKey> GetMissingKeys(KeyModifiers modifiers) => [..UsKeyboard.GetModifierKeys(modifiers).Where(it => !Modifiers.HasFlag(UsKeyboard.GetModifier(it)))];

   public void Add(PhysicalKey key)
   {
      if(!Contains(key)) _keys.Add(key);
   }

   public void Remove(PhysicalKey key) => _keys.Remove(key);

   public void Clear() => _keys.Clear();
}
