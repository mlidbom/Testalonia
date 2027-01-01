using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;
using static Testalonia._private.Windows.FrameMetrics;

namespace Testalonia._private.Windows;

///<summary>The state of a window, the bounds that Windows gives the window in that state, and the state and bounds to which Windows restores it.</summary>
sealed class WindowPlacement(Window window, PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   ///<summary>The position of a minimized window.</summary>
   static readonly PixelPoint MinimizedPosition = new(-32000, -32000);

   ///<summary>The size of the frame: the client area is smaller than the window by this size.</summary>
   static readonly PixelSize FrameSize = new(2 * ResizeBorderThickness, TitleBarHeight + ResizeBorderThickness);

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
   bool _isNormalStateIgnored;

   WindowState _lastShownState;
   Size _lastShownSize;

   ///<summary>The state that the application has set last, regardless of later user actions.</summary>
   WindowState ApplicationRequestedState => _isNormalStateIgnored ? WindowState.Normal : platformWindowMembers.GetLastSetState(window.PlatformImpl!);

   WindowBounds CurrentBounds => new(window.Position, window.ClientSize);

   Screen Screen => window.Screens.ScreenFromPoint(_normalBounds?.Position ?? window.Position) ?? window.Screens.Primary!;

   ///<summary>Restores a minimized window to its previous state.</summary>
   public void Restore() => ChangeState(_restoredState);

   ///<summary>Snaps the window to half of the screen, and sets its state to normal.</summary>
   public void SnapTo(ScreenHalf half)
   {
      if(window.WindowState == WindowState.Normal) SaveNormalBounds();
      Apply(GetSnappedBounds(half));
      _snappedBounds = CurrentBounds; // The window may not allow the requested size.
      SetState(WindowState.Normal);
   }

   public void OnHidden() => (_lastShownState, _lastShownSize) = (window.WindowState, window.ClientSize);

   ///<summary>
   /// Called when a hidden window is shown again. Gives the window the state that the application has set last, before or after it hid the window. The window is no longer snapped.<br/>
   /// If the application resized the hidden window, the window has the new size in its normal state. If the application moved it, it has the new position in its normal state, but only if it was hidden in that state.
   ///</summary>
   public void OnShownAgain()
   {
      if(_lastShownState == WindowState.Normal) SaveNormalBounds();
      else if(window.ClientSize != _lastShownSize && _normalBounds is not null) _normalBounds = _normalBounds with { ClientSize = window.ClientSize };
      _snappedBounds = null;
      var state = ApplicationRequestedState;
      _isNormalStateIgnored = false;
      ApplyBounds(state);
      SetState(state);
   }

   ///<summary>Changes the state as Windows does, because of a user action or on its own: the bounds change before the state.</summary>
   public void ChangeState(WindowState state)
   {
      UpdateRestoredPlacement(window.WindowState, state);
      _isNormalStateIgnored = false;
      ApplyBounds(state);
      SetState(state);
   }

   ///<summary>Sets the state of a window that already has the bounds of that state. Does not change <see cref="ApplicationRequestedState"/>.</summary>
   void SetState(WindowState state)
   {
      var lastSetState = platformWindowMembers.GetLastSetState(window.PlatformImpl!);
      _hasBoundsOfNewState = true;
      try
      {
         window.WindowState = state;
      }
      finally
      {
         _hasBoundsOfNewState = false;
         if(window.PlatformImpl is {} platformWindow) platformWindowMembers.SetLastSetState(platformWindow, lastSetState);
      }
   }

   ///<summary>Called when the state has changed. If the application changed it, gives the window the bounds of the new state.</summary>
   public void OnStateChanged(WindowState oldState, WindowState newState)
   {
      if(_hasBoundsOfNewState) return;
      UpdateRestoredPlacement(oldState, newState);
      var isIgnored = _isNormalStateIgnored && newState == WindowState.Normal;
      _isNormalStateIgnored = false;
      if(oldState == WindowState.Minimized && newState == WindowState.Normal && _restoredState == WindowState.Maximized)
      {
         ChangeState(WindowState.Maximized);
         _isNormalStateIgnored = true;
      }
      else if(!isIgnored) ApplyBounds(newState);
   }

   public void MoveTo(PixelPoint position)
   {
      if(window.Position != position) window.Position = position;
   }

   ///<summary>
   /// Resizes the window as when the user drags its lower right corner. The corner stops at the edge of the screen, as the mouse pointer does, and when the window has the maximum size that Windows allows.<br/>
   /// The application can have made the window larger than that. The user can then make it smaller, but not larger.<br/>
   /// If the window is partly above the screen, Windows also moves it down to the upper edge, so that its title bar is on the screen.
   ///</summary>
   public void DragLowerRightCornerTo(Size clientSize)
   {
      var maxClientSize = MaxDraggedClientSize;
      var draggedSize = new Size(Math.Min(clientSize.Width, Math.Max(maxClientSize.Width, window.ClientSize.Width)),
                                 Math.Min(clientSize.Height, Math.Max(maxClientSize.Height, window.ClientSize.Height)));
      if(draggedSize == window.ClientSize) return;
      if(window.WindowState == WindowState.Normal && window.Position.Y < Screen.WorkingArea.Y) MoveTo(window.Position.WithY(Screen.WorkingArea.Y));
      Resize(draggedSize);
   }

   Size MaxDraggedClientSize
   {
      get
      {
         const int maxExcess = 20; // Windows allows a window to be larger than the screen by this number of pixels, including its frame.
         var screen = Screen.Bounds;
         var clientPosition = window.Position + new PixelPoint(ResizeBorderThickness, TitleBarHeight);
         return new PixelSize(Math.Min(screen.Right - clientPosition.X, screen.Width + maxExcess - FrameSize.Width),
                              Math.Min(screen.Bottom - clientPosition.Y, screen.Height + maxExcess - FrameSize.Height)).ToSize(window.RenderScaling);
      }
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

   void UpdateRestoredPlacement(WindowState oldState, WindowState newState)
   {
      if(oldState == WindowState.Normal && window.Position != MinimizedPosition) SaveNormalBounds();
      if(newState is WindowState.Maximized or WindowState.FullScreen) _snappedBounds = null; // When the window is restored, it has the bounds from before it was snapped.
      if(newState == WindowState.Minimized) _restoredState = oldState == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal;
   }

   void SaveNormalBounds()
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
      WindowState.Minimized  => new WindowBounds(MinimizedPosition, window.ClientSize),
      WindowState.Maximized  => GetMaximizedBounds(Screen.WorkingArea),
      WindowState.FullScreen => new WindowBounds(Screen.Bounds.Position, Screen.Bounds.Size.ToSize(window.RenderScaling)),
      _                      => throw new ArgumentOutOfRangeException(nameof(state), state, null)
   };

   ///<summary>The borders, which are invisible, extend beyond the half of the screen at its sides.</summary>
   WindowBounds GetSnappedBounds(ScreenHalf half)
   {
      var workingArea = Screen.WorkingArea;
      var left = half == ScreenHalf.Left ? workingArea.X : workingArea.Center.X;
      return new WindowBounds(new PixelPoint(left - ResizeBorderThickness, workingArea.Y), new PixelSize(workingArea.Width / 2, workingArea.Height - TitleBarHeight).ToSize(window.RenderScaling));
   }

   WindowBounds GetMaximizedBounds(PixelRect workingArea) => new(workingArea.Position - new PixelPoint(ResizeBorderThickness, ResizeBorderThickness),
                                                                 new PixelSize(workingArea.Width, workingArea.Height - MaximizedTitleBarHeight).ToSize(window.RenderScaling));
}
