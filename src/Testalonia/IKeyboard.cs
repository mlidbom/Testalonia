using Avalonia.Input;

namespace Testalonia;

///<summary>The keyboard of an <see cref="IDesktop"/>, with the keys where they are on a US keyboard. What is typed goes where a person's typing would: to <see cref="IDesktop.ActiveWindow"/>, and there to what has the focus.</summary>
public interface IKeyboard
{
   ///<summary>Types <paramref name="text"/>, one character after the other. A line break is typed with Enter. A character that a US keyboard doesn't have is entered without a key, as an input method does.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void Type(string text);

   ///<summary>Presses <paramref name="key"/> and releases it, while the keys for <paramref name="modifiers"/> are held down. A key that types a character types it.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void Press(PhysicalKey key, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Presses <paramref name="key"/>, and holds it down until <see cref="Release"/>: such as Ctrl, during some clicks.</summary>
   ///<exception cref="ImpossibleUserActionException">No window is active.</exception>
   void HoldDown(PhysicalKey key);

   ///<summary>Releases a key that is held down.</summary>
   ///<exception cref="InvalidOperationException">The key isn't held down.</exception>
   void Release(PhysicalKey key);
}
