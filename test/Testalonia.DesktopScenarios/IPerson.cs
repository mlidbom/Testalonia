using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Testalonia.DesktopScenarios;

///<summary>What a person does at a desktop. A <see cref="DesktopScenario"/> is played by one, on real windows or on an imitated desktop.</summary>
public interface IPerson
{
   void ClickCloseButton(Window window);
   void ClickMinimizeButton(Window window);
   void ClickMaximizeButton(Window window);

   ///<summary>Restores a minimized or maximized window, as by its button in the taskbar or in its title bar.</summary>
   void Restore(Window window);

   ///<summary>Snaps the active window to the right half of the screen, as with Win+Right.</summary>
   void SnapToRightHalf(Window window);

   ///<summary>Brings <paramref name="window"/> to the front, as by its button in the taskbar.</summary>
   void SwitchTo(Window window);

   ///<summary>Clicks while the keys for <paramref name="modifiers"/> are held down.</summary>
   void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None);

   ///<summary>Clicks where <paramref name="control"/> is, whatever is in front of it.</summary>
   void ClickWhereItIs(Control control);

   ///<summary>Clicks what is in front at <paramref name="position"/> on the screen.</summary>
   void ClickAt(PixelPoint position);

   void MoveMouseTo(Control control);
   void Press(PhysicalKey key);

   ///<summary>Tries what Windows doesn't let a person do. On real windows, nothing happens. An imitated desktop refuses it.</summary>
   void TryTo(Action action);

   ///<summary>Lets the application do what it has to do, for as long as a person would hardly notice.</summary>
   void Wait();
}
