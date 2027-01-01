using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>The taskbar of Windows, which has a button for each window that is shown.</summary>
sealed class Taskbar(WindowManager windows, UiThread uiThread)
{
   ///<summary>Clicks the taskbar button of <paramref name="window"/>.</summary>
   public void SwitchTo(Window window) => uiThread.RunUserAction(() =>
   {
      if(windows.Find(window) is not { IsShown: true } managed) throw new ImpossibleUserActionException($"The user cannot switch to {window.Describe()}: the window is not shown.");
      windows.Activate(managed);
      if(window.WindowState == WindowState.Minimized) managed.Placement.Restore();
   });
}
