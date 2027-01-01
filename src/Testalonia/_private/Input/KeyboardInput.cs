using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private.Input;

///<summary>Tracks the keys that are held down, and sends keyboard input to the active window.</summary>
sealed class KeyboardInput(UiThread uiThread, WindowManager windows)
{
   readonly HeldKeys _heldKeys = new();

   ///<summary>Null except while <see cref="SendKeyPress"/> sends a key press, because the event of a key press refers to a control, which would otherwise stay in memory after the application has removed it.</summary>
   SentKeyPress? _sentKeyPress;

   public RawInputModifiers HeldModifiers => _heldKeys.Modifiers;

   public bool IsHeldDown(PhysicalKey key) => _heldKeys.Contains(key);

   ///<summary>Presses <paramref name="key"/> and holds it down. As on Windows, the text that the key produces is sent after the key press, unless the application has handled the key press.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   public void Press(PhysicalKey key) => PressIn(GetActiveWindow(), key);

   ///<summary>Presses and releases <paramref name="key"/>.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active. The key is then neither pressed nor released.</exception>
   public void PressAndRelease(PhysicalKey key)
   {
      var window = GetActiveWindow();
      GuaranteedRelease.Run(press: () => PressIn(window, key), release: () => ReleaseIfHeldDown(key));
   }

   void PressIn(Window window, PhysicalKey key)
   {
      _heldKeys.Add(key);
      var modifiers = HeldModifiers;
      var isHandled = SendKeyPress(window, key, modifiers);
      if(!isHandled && window.IsVisible && UsKeyboard.FindText(key, modifiers) is {} text) window.KeyTextInput(text);
      uiThread.RunUntilIdle();
   }

   ///<summary>Returns whether the application has handled the key press.</summary>
   bool SendKeyPress(Window window, PhysicalKey key, RawInputModifiers modifiers)
   {
      var keyPress = _sentKeyPress = new SentKeyPress();
      try
      {
         window.KeyPress(key.ToQwertyKey(), modifiers, key, GetKeySymbol(key, modifiers));
         return keyPress.IsHandled;
      }
      finally
      {
         _sentKeyPress = null;
      }
   }

   public void Release(PhysicalKey key)
   {
      _heldKeys.Remove(key);
      windows.ActiveWindow?.Window.KeyRelease(key.ToQwertyKey(), HeldModifiers, key, GetKeySymbol(key, HeldModifiers)); // No window is active when the key press has closed the last one.
      uiThread.RunUntilIdle();
   }

   ///<summary>
   /// Executes <paramref name="action"/> while the keys for <paramref name="modifiers"/> are held down, and releases them also when it throws an exception. Keys that were already held down remain held down.<br/>
   /// Does not require an active window. When no window is active, no window receives the key presses.
   ///</summary>
   public void RunWithKeysHeldDown(KeyModifiers modifiers, Action action)
   {
      HoldDownAndRunAction([.._heldKeys.GetMissingKeys(modifiers)]);

      void HoldDownAndRunAction(PhysicalKey[] keys)
      {
         if(keys is [var key, ..var otherKeys]) RunWithKeyHeldDown(key, () => HoldDownAndRunAction(otherKeys));
         else action();
      }
   }

   void RunWithKeyHeldDown(PhysicalKey key, Action action)
   {
      GuaranteedRelease.Run(press: () =>
      {
         HoldDown();
         action();
      }, release: () => ReleaseIfHeldDown(key));

      void HoldDown()
      {
         if(windows.ActiveWindow is null) _heldKeys.Add(key);
         else Press(key);
      }
   }

   ///<summary>A handler of the application can have released the key already, for example by closing all windows of the desktop.</summary>
   void ReleaseIfHeldDown(PhysicalKey key)
   {
      if(IsHeldDown(key)) Release(key);
   }

   ///<summary>Enters <paramref name="text"/> without a key press, as an input method does.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   public void EnterText(string text)
   {
      GetActiveWindow().KeyTextInput(text);
      uiThread.RunUntilIdle();
   }

   ///<summary>Called for each key press, before the handlers of the application. Ignores those that <see cref="Press"/> does not send, such as one that a specification sends directly through <c>Avalonia.Headless</c>.</summary>
   public void OnKeyDown(KeyEventArgs keyDown) => _sentKeyPress?.OnKeyDown(keyDown);

   ///<summary>Clears the held keys, without sending key releases to a window.</summary>
   public void Reset() => _heldKeys.Clear();

   Window GetActiveWindow() => windows.ActiveWindow?.Window ?? throw new ImpossibleUserActionException("Keyboard input is not possible: no window is active.");

   static string? GetKeySymbol(PhysicalKey key, RawInputModifiers modifiers) => key.ToQwertyKeySymbol(modifiers.HasFlag(RawInputModifiers.Shift));

   sealed class SentKeyPress
   {
      ///<summary>Null when no control received the key press.</summary>
      KeyEventArgs? _keyDown;

      public bool IsHandled => _keyDown is { Handled: true };

      ///<summary>Only the first event is that of the key press. A key handler of the application can raise others, for example to forward the key press to another control.</summary>
      public void OnKeyDown(KeyEventArgs keyDown) => _keyDown ??= keyDown;
   }
}
