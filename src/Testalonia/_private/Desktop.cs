using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Input;
using Testalonia._private.Menus;
using Testalonia._private.Pictures;
using Testalonia._private.Popups;
using Testalonia._private.Threading;
using Testalonia._private.Windows;

namespace Testalonia._private;

sealed class Desktop : IDesktop
{
   static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
   static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(5);

   static Desktop? _current;

   static bool _forwardsEvents;

   readonly DesktopOptions _options;
   readonly bool _draws;
   readonly UiThread _uiThread;
   readonly WindowManager _windows;
   readonly OpenPopups _popups;
   readonly Mouse _mouse;
   readonly Keyboard _keyboard;
   readonly Painter _painter;

   Desktop(DesktopOptions options, bool draws, UiThread uiThread)
   {
      (_options, _draws, _uiThread) = (options, draws, uiThread);
      var platformWindowMembers = new PlatformWindowMembers();
      _windows = new WindowManager(platformWindowMembers, uiThread);
      _popups = new OpenPopups(platformWindowMembers);
      _keyboard = new Keyboard(uiThread, _windows);
      _mouse = new Mouse(uiThread, new MouseTargetFinder(_windows, _popups, new LightDismissLayer()), _windows, _keyboard, DoubleClickTime.Install());
      _painter = new Painter(_windows, _popups);
   }

   public static Desktop Current => _current ?? throw new InvalidOperationException($"No application runs on a desktop of Testalonia. Start one with {nameof(IDesktop)}.{nameof(IDesktop.Start)}, or call {nameof(AppBuilderExtensions.UseTestalonia)} where the application is configured.");

   ///<param name="builder">Configures the application.</param>
   ///<param name="options">The options.</param>
   ///<param name="uiThread">Collects what the application throws on the UI thread, when that is run by <see cref="DesktopThread"/>. Null when something else runs it.</param>
   public static AppBuilder Configure(AppBuilder builder, DesktopOptions options, Func<ApplicationFailures>? uiThread)
   {
      var draws = builder.RenderingSubsystemInitializer is not null;
      return builder.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = !draws, OverlayPopups = false, UseSharedMouseDevice = true, Fps = options.FramesPerSecond })
                    .AfterPlatformServicesSetup(_ =>
                     {
                        ForwardEventsOnce();
                        _current = new Desktop(options, draws, new UiThread(Dispatcher.UIThread, uiThread?.Invoke()));
                     });
   }

   ///<summary>Avalonia raises these events for the windows and popups of every application that the process runs. They go to the desktop of the one that runs then.</summary>
   static void ForwardEventsOnce()
   {
      if(_forwardsEvents) return;
      _forwardsEvents = true;
      Window.WindowOpenedEvent.AddClassHandler<Window>((window, _) => _current?._windows.OnShowing(window));
      Window.WindowClosedEvent.AddClassHandler<Window>((window, _) => _current?._windows.OnClosed(window));
      Popup.IsOpenProperty.Changed.AddClassHandler<Popup, bool>((popup, change) =>
      {
         if(change.NewValue.Value) _current?._popups.OnOpened(popup);
         else _current?._popups.OnClosed(popup);
      });
      InputElement.KeyDownEvent.AddClassHandler<InputElement>((_, keyDown) => _current?._keyboard.OnKeyDown(keyDown), RoutingStrategies.Tunnel, handledEventsToo: true);
   }

   public IMouse Mouse => _mouse;

   public IKeyboard Keyboard => _keyboard;

   public IReadOnlyList<Window> Windows => Run<IReadOnlyList<Window>>(() => [.._windows.ShownFromFront.Select(it => it.Window)]);

   public Window? ActiveWindow => Run(() => _windows.Active?.Window);

   public IWindowFrame GetFrame(Window window) => new WindowFrame(window, _windows, _uiThread);

   public void SwitchTo(Window window) => Run(() =>
   {
      _uiThread.Settle();
      if(_windows.Find(window) is not { IsShown: true } managed) throw new ImpossibleUserActionException($"A person can't switch to {ControlDescription.Describe(window)}: it isn't shown.");
      _windows.Activate(managed);
      if(window.WindowState == WindowState.Minimized) managed.ChangeState(managed.RestoredState);
      _uiThread.Settle();
   });

   public IMenu OpenMenu => Run(() =>
   {
      _uiThread.Settle();
      return _popups.All.Select(it => it.Root.GetVisualDescendants().OfType<MenuBase>().FirstOrDefault()).LastOrDefault(it => it is not null) is {} menu
                ? new ShownMenu(this, "the open menu", menu)
                : throw new ImpossibleUserActionException("No menu is open.");
   });

   public IMenu GetMenu(Menu menu) => new ShownMenu(this, "the menu", menu);

   ///<summary>What the items of the open submenu of <paramref name="item"/> are in. Null while it isn't open.</summary>
   public Control? FindSubmenu(MenuItem item) => _popups.All.FirstOrDefault(it => it.Popup.TemplatedParent == item)?.Root is {} root && root.GetVisualDescendants().OfType<MenuItem>().Any(it => it.Bounds.Height > 0) ? root : null;

   public void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout = null, Func<string>? getDetails = null) => Run(() =>
   {
      var waited = Stopwatch.StartNew();
      while(true)
      {
         _uiThread.Settle();
         if(condition()) return;
         if(waited.Elapsed > (timeout ?? DefaultTimeout)) throw new TimeoutException(DescribeTimeout(description, timeout ?? DefaultTimeout, getDetails));
         _uiThread.Pump(PollingInterval);
      }
   });

   string DescribeTimeout(string description, TimeSpan timeout, Func<string>? getDetails)
   {
      var windows = _windows.ShownFromFront.Select(it => $"{ControlDescription.Describe(it.Window)}{(it.Window.IsActive ? ", active" : "")}{(it.IsOnScreen ? "" : ", minimized")}").ToList();
      return string.Join(Environment.NewLine,
      [
         $"Waited in vain until {description}, for {timeout.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)} seconds.",
         ..getDetails is null ? Array.Empty<string>() : [getDetails()],
         windows.Count == 0 ? "No window is shown." : $"Shown, from the front: {string.Join("; ", windows)}.",
         .._draws && windows.Count > 0 ? [$"A picture of the desktop: {SavePicture($"Waited in vain until {description}")}"] : Array.Empty<string>()
      ]);
   }

   public TResult Run<TResult>(Func<TResult> function) => _uiThread.Run(function);

   public void Run(Action action) => Run(() =>
   {
      action();
      return true;
   });

   public Bitmap CapturePicture() => Capture(_painter.PaintDesktop);

   public Bitmap CapturePicture(Window window) => Capture(() => _painter.PaintWindow(window));

   Bitmap Capture(Func<Bitmap> paint) => Run(() =>
   {
      if(!_draws) throw new InvalidOperationException("There are no pictures, because the application draws nothing. Configure a rendering subsystem before the desktop: AppBuilder.Configure<App>().UseSkia().");
      _uiThread.Settle();
      return paint();
   });

   public string SavePicture(string name) => Save(CapturePicture, name);

   public string SavePicture(Window window, string name) => Save(() => CapturePicture(window), name);

   string Save(Func<Bitmap> capture, string name) => Run(() =>
   {
      using var picture = capture();
      return PictureFile.Save(picture, _options.PicturesFolder, name);
   });

   public void CloseAllWindows() => Run(() =>
   {
      foreach(var window in _windows.ShownFromFront.ToList())
         if(window.IsShown) window.Window.Close();
      _uiThread.Settle();
      _mouse.Reset();
      _keyboard.Reset();
      var remaining = _windows.ShownFromFront.Select(it => ControlDescription.Describe(it.Window)).ToList();
      if(remaining.Count > 0) throw new InvalidOperationException($"The application refuses to close {string.Join(" and ", remaining)}.");
   });
}
