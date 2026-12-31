using Avalonia.Input;
using Testalonia._private.Threading;

namespace Testalonia._private.Input;

sealed class Keyboard(UiThread uiThread, KeyboardInput input) : IKeyboard
{
   public void Type(string text) => uiThread.RunUserAction(() =>
   {
      foreach(var character in text.ReplaceLineEndings("\n"))
      {
         if(UsKeyboard.FindKey(character) is var (key, shift)) PressAndRelease(key, shift ? KeyModifiers.Shift : KeyModifiers.None);
         else input.EnterText(character.ToString());
      }
   });

   public void Press(PhysicalKey key, KeyModifiers modifiers = KeyModifiers.None) => uiThread.RunUserAction(() => PressAndRelease(key, modifiers));

   public void HoldDown(PhysicalKey key) => uiThread.RunUserAction(() => input.Press(key));

   public void Release(PhysicalKey key) => uiThread.RunUserAction(() =>
   {
      if(!input.IsHeldDown(key)) throw new InvalidOperationException($"The key {key} isn't held down.");
      input.Release(key);
   });

   ///<summary>Holds down the keys for <paramref name="modifiers"/> meanwhile, except those that are held down already.</summary>
   void PressAndRelease(PhysicalKey key, KeyModifiers modifiers)
   {
      var modifierKeys = UsKeyboard.GetModifierKeys(modifiers).Where(it => !input.HeldModifiers.HasFlag(UsKeyboard.GetModifier(it))).ToList();
      modifierKeys.ForEach(input.Press);
      input.Press(key);
      input.Release(key);
      modifierKeys.Reverse();
      modifierKeys.ForEach(input.Release);
   }
}
