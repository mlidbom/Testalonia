using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>The state of a window, the bounds that Windows gives the window in that state, and the state and bounds to which Windows restores it.</summary>
sealed class WindowPlacement(Window window, PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   ///<summary>The position of a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   ///<summary>The distance by which the borders of a maximized window extend beyond the screen, so that only its client area and title bar are visible.</summary>
   const int HiddenFrame = 8;

   ///<summary>The height of a maximized window's title bar.</summary>
   const int MaximizedTitleBar = 23;

   ///<summary>The height of a snapped window's title bar. Greater than that of a maximized window, because the upper border of a snapped window is on the screen.</summary>
   const int SnappedTitleBar = 31;

   ///<summary>The last bounds of the window in its normal state while it was not snapped. Null until the window leaves that state for the first time.</summary>
   WindowBounds? _normalBounds;

   ///<summary>The bounds that the window received when it was snapped. The window is no longer snapped when it has other bounds in its normal state. Null when it is not snapped.</summary>
   WindowBounds? _snappedBounds;

   ///<summary>The state that the window receives when it is restored after it was minimized.</summary>
   WindowState _restoredState = WindowState.Normal;

   ///<summary>True while <see cref="SetState"/> sets the state of a window that already has the bounds of that state.</summary>
   bool _hasBoundsOfNewState;

   ///<summary>
   /// True after the application has restored a minimized window that was maximized before. Windows then maximizes the window, and Avalonia does not forward the next change of the state to normal by the application.<br/>
   /// The window then remains as large as the screen, although its state is normal.
   ///</summary>
   bool _ignoresNormalState;

   WindowState _stateWhenHidden;
   Size _sizeWhenHidden;

   ///<summary>The state that the application has set last, regardless of later user actions.</summary>
   WindowState StateSetByApplication => _ignoresNormalState ? WindowState.Normal : platformWindowMembers.GetLastSetState(window.PlatformImpl!);

   WindowBounds CurrentBounds => new(window.Position, window.ClientSize);

   Screen Screen => window.Screens.ScreenFromPoint(_normalBounds?.Position ?? window.Position) ?? window.Screens.Primary!;

   ///<summary>Restores a minimized window to its previous state.</summary>
   public void Restore() => ChangeState(_restoredState);

   ///<summary>Snaps the window to half of the screen, and sets its state to normal.</summary>
   public void SnapTo(ScreenHalf half)
   {
      if(window.WindowState == WindowState.Normal) RememberNormalBounds();
      Apply(GetSnappedBounds(half));
      _snappedBounds = CurrentBounds; // The window may not allow the requested size.
      SetState(WindowState.Normal);
   }

   public void OnHidden() => (_stateWhenHidden, _sizeWhenHidden) = (window.WindowState, window.ClientSize);

   ///<summary>
   /// Called when a hidden window is shown again. Gives the window the state that the application has set last, before or after it hid the window. The window is no longer snapped.<br/>
   /// If the application resized the hidden window, the window has the new size in its normal state. If the application moved it, it has the new position in its normal state, but only if it was hidden in that state.
   ///</summary>
   public void OnShownAgain()
   {
      if(_stateWhenHidden == WindowState.Normal) RememberNormalBounds();
      else if(window.ClientSize != _sizeWhenHidden && _normalBounds is not null) _normalBounds = _normalBounds with { ClientSize = window.ClientSize };
      _snappedBounds = null;
      var state = StateSetByApplication;
      _ignoresNormalState = false;
      ApplyBounds(state);
      SetState(state);
   }

   ///<summary>Changes the state as Windows does, because of a user action or on its own: the bounds change before the state.</summary>
   public void ChangeState(WindowState state)
   {
      RememberWhatToRestore(window.WindowState, state);
      _ignoresNormalState = false;
      ApplyBounds(state);
      SetState(state);
   }

   ///<summary>Sets the state of a window that already has the bounds of that state. Does not change <see cref="StateSetByApplication"/>.</summary>
   void SetState(WindowState state)
   {
      var stateSetByApplication = platformWindowMembers.GetLastSetState(window.PlatformImpl!);
      _hasBoundsOfNewState = true;
      try
      {
         window.WindowState = state;
      }
      finally
      {
         _hasBoundsOfNewState = false;
         if(window.PlatformImpl is {} platformWindow) platformWindowMembers.SetLastSetState(platformWindow, stateSetByApplication);
      }
   }

   ///<summary>Called when the state has changed. If the application changed it, gives the window the bounds of the new state.</summary>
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

   ///<summary>Resizes the window as when the user drags its borders: a dimension that changes is no longer sized to the content.</summary>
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

      window.UpdateLayout(); // Avalonia forwards the size to its platform during layout.
      uiThread.FinishResizing();
   }

   void RememberWhatToRestore(WindowState before, WindowState after)
   {
      if(before == WindowState.Normal && window.Position != OffScreen) RememberNormalBounds();
      if(after is WindowState.Maximized or WindowState.FullScreen) _snappedBounds = null; // When the window is restored, it has the bounds from before it was snapped.
      if(after == WindowState.Minimized) _restoredState = before == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal;
   }

   void RememberNormalBounds()
   {
      if(CurrentBounds == _snappedBounds) return;
      _snappedBounds = null;
      _normalBounds = CurrentBounds;
   }

   void ApplyBounds(WindowState state)
   {
      if(FindBounds(state) is {} bounds) Apply(bounds);
   }

   void Apply(WindowBounds bounds)
   {
      MoveTo(bounds.Position);
      Resize(bounds.ClientSize);
   }

   ///<summary>Null for the normal state of a window that has not left that state yet.</summary>
   WindowBounds? FindBounds(WindowState state) => state switch
   {
      WindowState.Normal     => _snappedBounds ?? _normalBounds,
      WindowState.Minimized  => new WindowBounds(OffScreen, window.ClientSize),
      WindowState.Maximized  => GetMaximizedBounds(Screen.WorkingArea),
      WindowState.FullScreen => new WindowBounds(Screen.Bounds.Position, Screen.Bounds.Size.ToSize(window.RenderScaling)),
      _                      => throw new ArgumentOutOfRangeException(nameof(state), state, null)
   };

   ///<summary>The borders, which are invisible, extend beyond the half of the screen at its sides.</summary>
   WindowBounds GetSnappedBounds(ScreenHalf half)
   {
      var workingArea = Screen.WorkingArea;
      var left = half == ScreenHalf.Left ? workingArea.X : workingArea.Center.X;
      return new WindowBounds(new PixelPoint(left - HiddenFrame, workingArea.Y), new PixelSize(workingArea.Width / 2, workingArea.Height - SnappedTitleBar).ToSize(window.RenderScaling));
   }

   WindowBounds GetMaximizedBounds(PixelRect workingArea) => new(workingArea.Position - new PixelPoint(HiddenFrame, HiddenFrame),
                                                                 new PixelSize(workingArea.Width, workingArea.Height - MaximizedTitleBar).ToSize(window.RenderScaling));
}
