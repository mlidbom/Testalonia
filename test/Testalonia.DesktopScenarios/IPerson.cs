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

   ///<summary>Brings <paramref name="window"/> to the front, as by its button in the taskbar.</summary>
   void SwitchTo(Window window);

   void Click(Control control, MouseButton button = MouseButton.Left);
   void MoveMouseTo(Control control);
   void Press(PhysicalKey key);

   ///<summary>Lets the application do what it has to do, for as long as a person would hardly notice.</summary>
   void Wait();
}
