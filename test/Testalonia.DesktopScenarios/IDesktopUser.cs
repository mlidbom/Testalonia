using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>Performs the user actions of a <see cref="DesktopScenario"/>, on real windows or on the desktop of Testalonia.</summary>
public interface IDesktopUser
{
   void ClickCloseButton(Window window);
   void ClickMinimizeButton(Window window);
   void ClickMaximizeButton(Window window);

   ///<summary>Restores a minimized window with its taskbar button, or a maximized window with the maximize button in its title bar.</summary>
   void Restore(Window window);

   ///<summary>Snaps <paramref name="window"/>, which must be the active window, to the right half of the screen, as Win+Right does.</summary>
   void SnapToRightHalf(Window window);

   ///<summary>Drags the lower right corner of <paramref name="window"/> until its client area has the size <paramref name="clientSize"/>, or until the mouse pointer is at the edge of the screen.</summary>
   void ResizeTo(Window window, Size clientSize);

   ///<summary>Activates <paramref name="window"/> and brings it to the front, as a click on its taskbar button does.</summary>
   void SwitchTo(Window window);

   void Click(Control control, MouseButton button = MouseButton.Left, KeyModifiers modifiers = KeyModifiers.None);

   void DoubleClick(Control control);

   ///<summary>Drags from <paramref name="control"/> to <paramref name="target"/> with the left button.</summary>
   void Drag(Control control, Control target);

   ///<summary>Clicks at the position of <paramref name="control"/>, even if another control or window covers it.</summary>
   void ClickControlPosition(Control control);

   ///<summary>Clicks the frontmost window or popup at <paramref name="position"/> on the screen.</summary>
   void ClickAt(PixelPoint position);

   void MoveMouseTo(Control control);

   ///<summary>Turns the mouse wheel by one notch over <paramref name="control"/>, or tilts it to scroll to the left or right.</summary>
   void Scroll(Control control, ScrollDirection direction, KeyModifiers modifiers = KeyModifiers.None);

   void Press(PhysicalKey key);

   ///<summary>Attempts a user action that Windows does not allow. On real windows, the action has no effect. On the desktop of Testalonia, it throws an exception.</summary>
   void AttemptImpossibleAction(Action action);

   ///<summary>Returns the color that the user sees at <paramref name="position"/> on the screen.</summary>
   Color GetColorAt(PixelPoint position);

   ///<summary>Waits for a short time, so that the application can process the previous action.</summary>
   void Wait();
}
