using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.AvaloniaBX.ControlsBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Finding;
using Testalonia._private.Input;
using Testalonia._private.Menus;
using Testalonia._private.Popups;
using Testalonia._private.Rendering;
using Testalonia._private.Screenshots;
using Testalonia._private.SystemBX;
using Testalonia._private.Threading;
using Testalonia._private.TopLevels;
using Testalonia._private.Waiting;
using Testalonia._private.Windows;

namespace Testalonia._private;

sealed class Desktop : IDesktop
{
   readonly UiThread _uiThread;
   readonly TopLevelStack _topLevels;
   readonly Taskbar _taskbar;
   readonly MouseInput _mouseInput;
   readonly ControlFinder _controlFinder;
   readonly DesktopScreenshots _screenshots;
   readonly ConditionWaiter _waiter;

   ///<param name="uiThread">The UI thread of the application.</param>
   ///<param name="rendering">The rendering of the windows and popups.</param>
   ///<param name="options">The options of the desktop.</param>
   ///<param name="hasRenderingSubsystem">Whether the application has a rendering subsystem, which screenshots require.</param>
   public Desktop(UiThread uiThread, WindowRendering rendering, DesktopOptions options, bool hasRenderingSubsystem)
   {
      _uiThread = uiThread;
      Rendering = rendering;
      Screen = new DesktopScreen(options.ScreenSize);
      var platformWindowMembers = new PlatformWindowMembers();
      WindowManager = new WindowManager(platformWindowMembers, uiThread);
      Popups = new OpenPopups(platformWindowMembers);
      _topLevels = new TopLevelStack(WindowManager, Popups);
      _controlFinder = new ControlFinder(_topLevels);
      _taskbar = new Taskbar(WindowManager, uiThread);
      KeyboardInput = new KeyboardInput(uiThread, WindowManager);
      _mouseInput = new MouseInput(uiThread, Screen, _topLevels, KeyboardInput, DoubleClickSettings.Install());
      Keyboard = new Keyboard(uiThread, KeyboardInput);
      Mouse = new Mouse(uiThread, _mouseInput, KeyboardInput, new MouseTargetFinder(Screen, WindowManager, Popups, _topLevels, new LightDismissLayerType()), WindowManager);
      Animations = options.SkipAnimationsBeforeScreenshots ? new RunningAnimations(uiThread, _topLevels) : null;
      _screenshots = new DesktopScreenshots(new ScreenshotRenderer(WindowManager, _topLevels, uiThread, rendering), uiThread, Animations, options.ScreenshotsFolder, isAvailable: hasRenderingSubsystem);
      _waiter = new ConditionWaiter(uiThread, rendering, WindowManager, _screenshots);
   }

   public DesktopScreen Screen { get; }

   public WindowRendering Rendering { get; }

   ///<summary>Null unless <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/> is true.</summary>
   public RunningAnimations? Animations { get; }

   public WindowManager WindowManager { get; }

   public OpenPopups Popups { get; }

   public KeyboardInput KeyboardInput { get; }

   public IMouse Mouse { get; }

   public IKeyboard Keyboard { get; }

   public IReadOnlyList<Window> Windows => Run<IReadOnlyList<Window>>(() => [..WindowManager.ShownWindowsFrontToBack.Select(it => it.Window)]);

   public IReadOnlyList<TopLevel> TopLevels => Run<IReadOnlyList<TopLevel>>(() => [.._topLevels.TopLevelsBackToFront.Reverse()]);

   public Window? ActiveWindow => Run(() => WindowManager.ActiveWindow?.Window);

   public IWindowFrame GetFrame(Window window) => new WindowFrame(window, WindowManager, _uiThread);

   public void SwitchTo(Window window) => _taskbar.SwitchTo(window);

   public TControl Find<TControl>(string text, Window? window = null) where TControl : Control => _uiThread.RunWhenIdle(() => _controlFinder.Find<TControl>(text, window));

   public IReadOnlyList<string> GetDisplayedTexts(Control control) => _uiThread.RunWhenIdle<IReadOnlyList<string>>(() => _topLevels.IsDisplayed(control) ? [..control.VisibleTextBlocks.DisplayedTexts] : []);

   public bool IsMenuOpen => FindOpenMenu() is not null;

   public IMenu GetOpenMenu() => FindOpenMenu() ?? throw new ImpossibleUserActionException("No menu is open.");

   ShownMenu? FindOpenMenu() => _uiThread.RunWhenIdle(() => ShownMenu.FindOpenMenu(this, Popups));

   public IMenu GetMenu(Menu menu) => new ShownMenu(this, Popups, "the menu", menu);

   public void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout = null, Func<string>? getDetails = null) => _waiter.WaitUntil(condition, description, timeout, getDetails);

   public void WaitUntilIdle() => _uiThread.RunWait(_uiThread.RunUntilIdle);

   public TResult Run<TResult>(Func<TResult> function) => _uiThread.Run(() => Rendering.RunResumed(function));

   public void Run(Action action) => Run(action.ToFunc());

   public Bitmap CaptureScreenshot() => _screenshots.Capture();

   public Bitmap CaptureScreenshot(Window window) => _screenshots.Capture(window);

   public string SaveScreenshot(string name) => _screenshots.Save(name);

   public string SaveScreenshot(Window window, string name) => _screenshots.Save(window, name);

   public void CloseAllWindows() => Run(() =>
   {
      WindowManager.CloseAll();
      _uiThread.RunUntilIdle();
      _mouseInput.Reset();
      KeyboardInput.Reset();
      ThrowIfAnyWindowIsShown();
   });

   void ThrowIfAnyWindowIsShown()
   {
      var shownWindows = WindowManager.ShownWindowsFrontToBack.Select(it => it.Window.Describe()).ToList();
      if(shownWindows.Count > 0) throw new InvalidOperationException($"Not all windows were closed. Still shown: {string.Join(", ", shownWindows)}. The application cancelled the closing of a window, or showed a window while the windows were closed.");
   }
}
