using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Threading;

namespace Testalonia._private.Windows;

///<summary>A window that has been shown and isn't closed, with what Windows knows about it and Avalonia doesn't.</summary>
sealed class ManagedWindow
{
   ///<summary>Where Windows puts a minimized window.</summary>
   static readonly PixelPoint OffScreen = new(-32000, -32000);

   ///<summary>How far Windows moves the frame of a maximized window outside of the screen, so that only its content and title bar are seen.</summary>
   const int HiddenFrame = 8;

   ///<summary>The height of a maximized window's title bar.</summary>
   const int MaximizedTitleBar = 23;

   readonly UiThread _uiThread;
   readonly Action _raiseActivated;
   readonly Action _raiseDeactivated;
   readonly Func<WindowCloseReason, bool> _requestClose;

   PixelPoint _normalPosition;
   Size _normalSize;
   bool _hasNormalBounds;

   ///<summary>True while <see cref="ChangeState"/> changes the state: it has given the window its position and size already.</summary>
   bool _hasBoundsOfNewState;

   ///<summary>
   /// True once the application has restored a minimized window that was maximized before. Windows then maximizes it, and Avalonia doesn't pass it on when the application sets its state to normal after that.<br/>
   /// The window then stays as large as the screen, although its state is normal.
   ///</summary>
   bool _ignoresNormalState;

   public ManagedWindow(Window window, PlatformWindowMembers platformWindowMembers, UiThread uiThread, Action<ManagedWindow> onPlatformActivated)
   {
      Window = window;
      _uiThread = uiThread;
      var platformWindow = window.PlatformImpl!;
      _raiseActivated = platformWindowMembers.GetActivated(platformWindow)!;
      _raiseDeactivated = platformWindowMembers.GetDeactivated(platformWindow)!;
      _requestClose = platformWindowMembers.GetClosing(platformWindow);
      platformWindowMembers.SetActivated(platformWindow, () => onPlatformActivated(this));
      platformWindowMembers.SetDeactivated(platformWindow, Deactivate);
   }

   public Window Window { get; }

   public bool IsShown => Window.IsVisible;

   ///<summary>Windows takes the windows that a minimized window owns off the screen too.</summary>
   public bool IsOnScreen => IsShown && !GetSelfAndOwners(Window).Any(it => it is { IsVisible: true, WindowState: WindowState.Minimized });

   ///<summary>Whether the application is showing it for the second time or later, after hiding it.</summary>
   public bool IsShownAgain { get; set; }

   ///<summary>The state that a minimized window gets when it's restored.</summary>
   public WindowState RestoredState { get; private set; } = WindowState.Normal;

   ///<summary>The dialog that has to be closed before the window can be used again. The dialog's own dialog, if it has one.</summary>
   public Window? BlockingDialog
   {
      get
      {
         Window? blocking = null;
         var window = Window;
         while(window.OwnedWindows.FirstOrDefault(it => it is { IsDialog: true, IsVisible: true }) is {} dialog) blocking = window = dialog;
         return blocking;
      }
   }

   public void Activate()
   {
      if(!Window.IsActive) _raiseActivated();
   }

   public void Deactivate()
   {
      if(Window.IsActive) _raiseDeactivated();
   }

   ///<summary>Has the application close the window, which it can refuse.</summary>
   public void RequestClose() => _requestClose(WindowCloseReason.WindowClosing);

   ///<summary>Changes the state as Windows does, for the person or on its own: the position and the size first.</summary>
   public void ChangeState(WindowState state)
   {
      RememberBounds(Window.WindowState, state);
      ApplyBoundsOf(state);
      _hasBoundsOfNewState = true;
      try
      {
         Window.WindowState = state;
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
      var (restoredState, ignoresNormalState) = (RestoredState, _ignoresNormalState);
      RememberBounds(before, after);
      if(before == WindowState.Minimized && after == WindowState.Normal && restoredState == WindowState.Maximized)
      {
         ChangeState(WindowState.Maximized);
         _ignoresNormalState = true;
      }
      else if(!ignoresNormalState || after != WindowState.Normal) ApplyBoundsOf(after);
   }

   void RememberBounds(WindowState before, WindowState after)
   {
      if(before == WindowState.Normal && Window.Position != OffScreen) (_normalPosition, _normalSize, _hasNormalBounds) = (Window.Position, Window.ClientSize, true);
      if(after == WindowState.Minimized) RestoredState = before == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal;
      _ignoresNormalState = false;
   }

   void ApplyBoundsOf(WindowState state)
   {
      switch(state)
      {
         case WindowState.Minimized:
            MoveTo(OffScreen);
            break;
         case WindowState.Maximized:
            var workingArea = Screen.WorkingArea;
            MoveTo(workingArea.Position - new PixelPoint(HiddenFrame, HiddenFrame));
            Resize(new PixelSize(workingArea.Width, workingArea.Height - MaximizedTitleBar).ToSize(Window.RenderScaling));
            break;
         case WindowState.FullScreen:
            MoveTo(Screen.Bounds.Position);
            Resize(Screen.Bounds.Size.ToSize(Window.RenderScaling));
            break;
         case WindowState.Normal:
            if(!_hasNormalBounds) break;
            MoveTo(_normalPosition);
            Resize(_normalSize);
            break;
         default: throw new ArgumentOutOfRangeException(nameof(state), state, null);
      }
   }

   public void MoveTo(PixelPoint position)
   {
      if(Window.Position != position) Window.Position = position;
   }

   ///<summary>As when a person drags the edges: a dimension that changes no longer follows the content.</summary>
   public void Resize(Size clientSize)
   {
      if(clientSize == Window.ClientSize) return;
      if(clientSize.Width != Window.ClientSize.Width)
      {
         Window.SizeToContent &= ~SizeToContent.Width;
         Window.Width = clientSize.Width;
      }

      if(clientSize.Height != Window.ClientSize.Height)
      {
         Window.SizeToContent &= ~SizeToContent.Height;
         Window.Height = clientSize.Height;
      }

      _uiThread.Settle(); // Avalonia passes the size on to the window as it lays it out.
   }

   Screen Screen => Window.Screens.ScreenFromPoint(_hasNormalBounds ? _normalPosition : Window.Position) ?? Window.Screens.Primary!;

   static IEnumerable<Window> GetSelfAndOwners(Window window)
   {
      for(var current = window; current is not null; current = current.Owner as Window) yield return current;
   }
}
