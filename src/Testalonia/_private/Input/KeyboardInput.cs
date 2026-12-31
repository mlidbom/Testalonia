using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

///<summary>Which keys are held down. Sends what the keyboard does to the active window.</summary>
sealed class KeyboardInput(UiThread uiThread, WindowManager windows)
{
   readonly List<PhysicalKey> _heldKeys = [];

   ///<summary>The last press of a key that a control of the application got.</summary>
   KeyEventArgs? _lastKeyDown;

   public RawInputModifiers HeldModifiers => _heldKeys.Aggregate(RawInputModifiers.None, (modifiers, key) => modifiers | UsKeyboard.GetModifier(key));

   public bool IsHeldDown(PhysicalKey key) => _heldKeys.Contains(key);

   ///<summary>Presses <paramref name="key"/>, and holds it down. As Windows does, sends the text that the key types after the press, unless the application has handled the press.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   public void Press(PhysicalKey key)
   {
      var window = GetActiveWindow();
      if(!IsHeldDown(key)) _heldKeys.Add(key);
      var modifiers = HeldModifiers;
      _lastKeyDown = null;
      window.KeyPress(key.ToQwertyKey(), modifiers, key, GetKeySymbol(key, modifiers));
      if(_lastKeyDown is not { Handled: true } && window.IsVisible && UsKeyboard.FindText(key, modifiers) is {} text) window.KeyTextInput(text);
      uiThread.Settle();
   }

   public void Release(PhysicalKey key)
   {
      _heldKeys.Remove(key);
      windows.Active?.Window.KeyRelease(key.ToQwertyKey(), HeldModifiers, key, GetKeySymbol(key, HeldModifiers)); // The press may have closed the last window.
      uiThread.Settle();
   }

   ///<summary>
   /// Runs <paramref name="action"/> while the keys for <paramref name="modifiers"/> are held down, and releases them also when it throws. Those that were held down before remain so.<br/>
   /// A person can do it also when no window is active: then, no window is told of the press.
   ///</summary>
   public void RunWithKeysHeldDown(KeyModifiers modifiers, Action action)
   {
      var keys = UsKeyboard.GetModifierKeys(modifiers).Where(it => !HeldModifiers.HasFlag(UsKeyboard.GetModifier(it))).ToList();
      try
      {
         keys.ForEach(HoldDown);
         action();
      }
      finally
      {
         foreach(var key in keys.Where(IsHeldDown).Reverse().ToList()) Release(key);
      }

      void HoldDown(PhysicalKey key)
      {
         if(windows.Active is null) _heldKeys.Add(key);
         else Press(key);
      }
   }

   ///<summary>Enters <paramref name="text"/> without a key, as an input method does.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   public void EnterText(string text)
   {
      GetActiveWindow().KeyTextInput(text);
      uiThread.Settle();
   }

   ///<summary>Called for each press of a key, before the application's own handlers.</summary>
   public void OnKeyDown(KeyEventArgs keyDown) => _lastKeyDown = keyDown;

   ///<summary>Forgets what is held down, for the next specification.</summary>
   public void Reset() => _heldKeys.Clear();

   Window GetActiveWindow() => windows.Active?.Window ?? throw new ImpossibleUserActionException("Nothing gets what the keyboard types: no window is active.");

   static string? GetKeySymbol(PhysicalKey key, RawInputModifiers modifiers) => key.ToQwertyKeySymbol(modifiers.HasFlag(RawInputModifiers.Shift));
}
