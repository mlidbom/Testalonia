using Avalonia.Input;

namespace Testalonia;

///<summary>
/// The keyboard of an <see cref="IDesktop"/>, with the US keyboard layout.<br/>
/// Sends its input to <see cref="IDesktop.ActiveWindow"/>, in which the focused control receives it.
///</summary>
public interface IKeyboard
{
   ///<summary>
   /// Types <paramref name="text"/>, one character at a time. Types a line break with the Enter key.<br/>
   /// Enters a character that has no key in the US layout as text input without a key press, as an input method does.<br/>
   /// The keys are released also when the call throws an exception.
   ///</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void Type(string text);

   ///<summary>
   /// Presses and releases <paramref name="key"/> while the keys for <paramref name="modifiers"/> are held down. All of them are released also when the call throws an exception.<br/>
   /// If the key produces a character, the character is entered, unless the application handles the key press.
   ///</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void Press(PhysicalKey key, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Presses <paramref name="key"/> and holds it down until <see cref="Release"/> is called, for example to hold down Ctrl during several clicks.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void HoldDown(PhysicalKey key);

   ///<summary>Releases <paramref name="key"/>, which <see cref="HoldDown"/> has pressed.</summary>
   ///<exception cref="InvalidOperationException"><paramref name="key"/> is not held down.</exception>
   void Release(PhysicalKey key);
}
