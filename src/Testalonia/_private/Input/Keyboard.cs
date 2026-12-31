using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

sealed class Keyboard(UiThread uiThread, WindowManager windows) : IKeyboard
{
   readonly List<PhysicalKey> _heldKeys = [];

   ///<summary>The last press of a key that a control of the application got.</summary>
   KeyEventArgs? _lastKeyDown;

   public RawInputModifiers HeldModifiers => _heldKeys.Aggregate(RawInputModifiers.None, (modifiers, key) => modifiers | UsKeyboard.GetModifier(key));

   public void Type(string text) => Do(() =>
   {
      foreach(var character in text.ReplaceLineEndings("\n"))
      {
         if(UsKeyboard.FindKey(character) is var (key, shift)) PressWith(shift ? KeyModifiers.Shift : KeyModifiers.None, key);
         else GetActiveWindow().KeyTextInput(character.ToString());
         uiThread.Settle();
      }
   });

   public void Press(PhysicalKey key, KeyModifiers modifiers = KeyModifiers.None) => Do(() => PressWith(modifiers, key));

   public void HoldDown(PhysicalKey key) => Do(() => PressDown(key));

   public void Release(PhysicalKey key) => Do(() =>
   {
      if(!_heldKeys.Contains(key)) throw new InvalidOperationException($"The key {key} isn't held down.");
      ReleaseHeld(key);
   });

   ///<summary>Called for each press of a key, before the application's own handlers.</summary>
   public void OnKeyDown(KeyEventArgs keyDown) => _lastKeyDown = keyDown;

   ///<summary>Forgets what is held down, for the next specification.</summary>
   public void Reset() => _heldKeys.Clear();

   void Do(Action action) => uiThread.Run(() =>
   {
      uiThread.Settle();
      action();
      uiThread.Settle();
      return true;
   });

   void PressWith(KeyModifiers modifiers, PhysicalKey key)
   {
      var modifierKeys = UsKeyboard.GetKeys(modifiers).Where(it => !HeldModifiers.HasFlag(UsKeyboard.GetModifier(it))).ToList();
      modifierKeys.ForEach(PressDown);
      PressDown(key);
      ReleaseHeld(key);
      modifierKeys.Reverse();
      modifierKeys.ForEach(ReleaseHeld);
   }

   ///<summary>As Windows does, sends the text that the key types after the press, unless the application has handled the press.</summary>
   void PressDown(PhysicalKey key)
   {
      var window = GetActiveWindow();
      if(!_heldKeys.Contains(key)) _heldKeys.Add(key);
      var modifiers = HeldModifiers;
      var shift = modifiers.HasFlag(RawInputModifiers.Shift);
      _lastKeyDown = null;
      window.KeyPress(key.ToQwertyKey(), modifiers, key, key.ToQwertyKeySymbol(shift));
      var typesText = !modifiers.HasFlag(RawInputModifiers.Control) && !modifiers.HasFlag(RawInputModifiers.Alt) && !modifiers.HasFlag(RawInputModifiers.Meta);
      if(typesText && _lastKeyDown is not { Handled: true } && window.IsVisible && UsKeyboard.GetText(key, shift) is {} text) window.KeyTextInput(text);
      uiThread.Settle();
   }

   void ReleaseHeld(PhysicalKey key)
   {
      _heldKeys.Remove(key);
      windows.Active?.Window.KeyRelease(key.ToQwertyKey(), HeldModifiers, key, key.ToQwertyKeySymbol(HeldModifiers.HasFlag(RawInputModifiers.Shift))); // The press may have closed the last window.
      uiThread.Settle();
   }

   Window GetActiveWindow() => windows.Active?.Window ?? throw new ImpossibleUserActionException("Nothing gets what the keyboard types: no window is active.");
}
