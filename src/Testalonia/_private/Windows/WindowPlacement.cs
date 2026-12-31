using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>The state of a window with the position and the size that Windows gives it in that state, and what Windows remembers in order to restore it.</summary>
sealed class WindowPlacement(Window window, UiThread uiThread)
{
   ///<summary>Where Windows puts a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   ///<summary>How far Windows moves the frame of a maximized window outside of the screen, so that only its content and title bar are seen.</summary>
   const int HiddenFrame = 8;

   ///<summary>The height of a maximized window's title bar.</summary>
   const int MaximizedTitleBar = 23;

   ///<summary>Those that the window had when it was last in its normal state. Null when it hasn't left that state yet.</summary>
   WindowBounds? _normalBounds;

   ///<summary>The state that the window gets when it's restored after it has been minimized.</summary>
   WindowState _restoredState = WindowState.Normal;

   ///<summary>True while <see cref="ChangeState"/> changes the state: it has given the window its position and size already.</summary>
   bool _hasBoundsOfNewState;

   ///<summary>
   /// True once the application has restored a minimized window that was maximized before. Windows then maximizes it, and Avalonia doesn't pass it on when the application sets its state to normal after that.<br/>
   /// The window then stays as large as the screen, although its state is normal.
   ///</summary>
   bool _ignoresNormalState;

   Screen Screen => window.Screens.ScreenFromPoint(_normalBounds?.Position ?? window.Position) ?? window.Screens.Primary!;

   ///<summary>Gives a minimized window the state that it had before.</summary>
   public void Restore() => ChangeState(_restoredState);

   ///<summary>Changes the state as Windows does, for the person or on its own: the position and the size first.</summary>
   public void ChangeState(WindowState state)
   {
      RememberWhatToRestore(window.WindowState, state);
      _ignoresNormalState = false;
      ApplyBounds(state);
      _hasBoundsOfNewState = true;
      try
      {
         window.WindowState = state;
      }
      finally
      {
         _hasBoundsOfNewState = false;
      }
   }

   ///<summary>Called when the state has changed. If the application did it, the window gets the position and the size of the new state now.</summary>
   public void OnStateChanged(WindowState before, WindowState after)
   {
      if(_hasBoundsOfNewState) return;
      RememberWhatToRestore(before, after);
      var isIgnored = _ignoresNormalState && after == WindowState.Normal;
      _ignoresNormalState = false;
      if(before == WindowState.Minimized && after == WindowState.Normal && _restoredState == WindowState.Maximized)
      {
         ChangeState(WindowState.Maximized);
         _ignoresNormalState = true;
      }
      else if(!isIgnored) ApplyBounds(after);
   }

   public void MoveTo(PixelPoint position)
   {
      if(window.Position != position) window.Position = position;
   }

   ///<summary>As when a person drags the edges: a dimension that changes no longer follows the content.</summary>
   public void Resize(Size clientSize)
   {
      if(clientSize == window.ClientSize) return;
      if(clientSize.Width != window.ClientSize.Width)
      {
         window.SizeToContent &= ~SizeToContent.Width;
         window.Width = clientSize.Width;
      }

      if(clientSize.Height != window.ClientSize.Height)
      {
         window.SizeToContent &= ~SizeToContent.Height;
         window.Height = clientSize.Height;
      }

      uiThread.Settle(); // Avalonia passes the size on to the window as it lays it out.
   }

   void RememberWhatToRestore(WindowState before, WindowState after)
   {
      if(before == WindowState.Normal && window.Position != OffScreen) _normalBounds = new WindowBounds(window.Position, window.ClientSize);
      if(after == WindowState.Minimized) _restoredState = before == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal;
   }

   void ApplyBounds(WindowState state)
   {
      if(FindBounds(state) is not {} bounds) return;
      MoveTo(bounds.Position);
      Resize(bounds.ClientSize);
   }

   ///<summary>Null for the normal state of a window that hasn't left it yet.</summary>
   WindowBounds? FindBounds(WindowState state) => state switch
   {
      WindowState.Normal     => _normalBounds,
      WindowState.Minimized  => new WindowBounds(OffScreen, window.ClientSize),
      WindowState.Maximized  => GetMaximizedBounds(Screen.WorkingArea),
      WindowState.FullScreen => new WindowBounds(Screen.Bounds.Position, Screen.Bounds.Size.ToSize(window.RenderScaling)),
      _                      => throw new ArgumentOutOfRangeException(nameof(state), state, null)
   };

   WindowBounds GetMaximizedBounds(PixelRect workingArea) => new(workingArea.Position - new PixelPoint(HiddenFrame, HiddenFrame),
                                                                 new PixelSize(workingArea.Width, workingArea.Height - MaximizedTitleBar).ToSize(window.RenderScaling));
}
