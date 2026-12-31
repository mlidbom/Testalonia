using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>The state of a window with the position and the size that Windows gives it in that state, and what Windows remembers in order to restore it.</summary>
sealed class WindowPlacement(Window window, PlatformWindowMembers platformWindowMembers, UiThread uiThread)
{
   ///<summary>Where Windows puts a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   ///<summary>How far Windows moves the frame of a maximized window outside of the screen, so that only its content and title bar are seen.</summary>
   const int HiddenFrame = 8;

   ///<summary>The height of a maximized window's title bar.</summary>
   const int MaximizedTitleBar = 23;

   ///<summary>The height of a snapped window's title bar. It's higher than that of a maximized one, because its upper edge is on the screen.</summary>
   const int SnappedTitleBar = 31;

   ///<summary>Those that the window had when it was last in its normal state and not snapped. Null when it hasn't left that state yet.</summary>
   WindowBounds? _normalBounds;

   ///<summary>Those that the window got when it was snapped to half of the screen. It's no longer snapped once it has others in its normal state. Null when it isn't snapped.</summary>
   WindowBounds? _snappedBounds;

   ///<summary>The state that the window gets when it's restored after it has been minimized.</summary>
   WindowState _restoredState = WindowState.Normal;

   ///<summary>True while <see cref="ChangeState"/> changes the state: it has given the window its position and size already.</summary>
   bool _hasBoundsOfNewState;

   ///<summary>
   /// True once the application has restored a minimized window that was maximized before. Windows then maximizes it, and Avalonia doesn't pass it on when the application sets its state to normal after that.<br/>
   /// The window then stays as large as the screen, although its state is normal.
   ///</summary>
   bool _ignoresNormalState;

   WindowState _stateWhenHidden;
   Size _sizeWhenHidden;

   ///<summary>The state that the application has set last, whatever the person has done to the window since.</summary>
   WindowState StateSetByApplication => _ignoresNormalState ? WindowState.Normal : platformWindowMembers.GetLastSetState(window.PlatformImpl!);

   WindowBounds CurrentBounds => new(window.Position, window.ClientSize);

   Screen Screen => window.Screens.ScreenFromPoint(_normalBounds?.Position ?? window.Position) ?? window.Screens.Primary!;

   ///<summary>Gives a minimized window the state that it had before.</summary>
   public void Restore() => ChangeState(_restoredState);

   ///<summary>Snaps the window to half of the screen. Its state is normal then.</summary>
   public void SnapTo(ScreenHalf half)
   {
      if(window.WindowState == WindowState.Normal) RememberNormalBounds();
      Apply(GetSnappedBounds(half));
      _snappedBounds = CurrentBounds; // The window may allow no such size.
      SetState(WindowState.Normal);
   }

   public void OnHidden() => (_stateWhenHidden, _sizeWhenHidden) = (window.WindowState, window.ClientSize);

   ///<summary>
   /// Shows a window that was hidden in the state that the application has set last, before or after hiding it. It's no longer snapped. If the application has resized it meanwhile, it has the new size in its<br/>
   /// normal state. If the application has moved it, it's there in its normal state, but only when it was hidden in that state.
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

   ///<summary>Changes the state as Windows does, for the person or on its own: the position and the size first.</summary>
   public void ChangeState(WindowState state)
   {
      RememberWhatToRestore(window.WindowState, state);
      _ignoresNormalState = false;
      ApplyBounds(state);
      SetState(state);
   }

   ///<summary>For a window that has its new position and size already. Doesn't count as set by the application.</summary>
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

      window.UpdateLayout(); // This is when Avalonia passes the size on to its platform.
      uiThread.FinishResizing();
   }

   void RememberWhatToRestore(WindowState before, WindowState after)
   {
      if(before == WindowState.Normal && window.Position != OffScreen) RememberNormalBounds();
      if(after is WindowState.Maximized or WindowState.FullScreen) _snappedBounds = null; // When it's restored, it's where it was before it was snapped.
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

   ///<summary>Null for the normal state of a window that hasn't left it yet.</summary>
   WindowBounds? FindBounds(WindowState state) => state switch
   {
      WindowState.Normal     => _snappedBounds ?? _normalBounds,
      WindowState.Minimized  => new WindowBounds(OffScreen, window.ClientSize),
      WindowState.Maximized  => GetMaximizedBounds(Screen.WorkingArea),
      WindowState.FullScreen => new WindowBounds(Screen.Bounds.Position, Screen.Bounds.Size.ToSize(window.RenderScaling)),
      _                      => throw new ArgumentOutOfRangeException(nameof(state), state, null)
   };

   ///<summary>The frame, which can't be seen, reaches out of the half at its sides.</summary>
   WindowBounds GetSnappedBounds(ScreenHalf half)
   {
      var workingArea = Screen.WorkingArea;
      var left = half == ScreenHalf.Left ? workingArea.X : workingArea.Center.X;
      return new WindowBounds(new PixelPoint(left - HiddenFrame, workingArea.Y), new PixelSize(workingArea.Width / 2, workingArea.Height - SnappedTitleBar).ToSize(window.RenderScaling));
   }

   WindowBounds GetMaximizedBounds(PixelRect workingArea) => new(workingArea.Position - new PixelPoint(HiddenFrame, HiddenFrame),
                                                                 new PixelSize(workingArea.Width, workingArea.Height - MaximizedTitleBar).ToSize(window.RenderScaling));
}
