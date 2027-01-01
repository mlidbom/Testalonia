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
      if(!input.IsHeldDown(key)) throw new InvalidOperationException($"The key {key} is not held down.");
      input.Release(key);
   });

   void PressAndRelease(PhysicalKey key, KeyModifiers modifiers) => input.RunWithKeysHeldDown(modifiers, () =>
   {
      //bug: When a key handler of the application throws an exception in Press, the key is never released. A modifier such as Ctrl then affects all later input. Mouse.Click has the same problem with the mouse button.
      input.Press(key);
      input.Release(key);
   });
}
