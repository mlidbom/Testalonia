using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.AvaloniaInternals;
using Testalonia._private.Finding;
using Testalonia._private.Input;
using Testalonia._private.Menus;
using Testalonia._private.Pictures;
using Testalonia._private.Popups;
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
   readonly DesktopPictures _pictures;
   readonly ConditionWaiter _waiter;

   ///<param name="uiThread">The UI thread of the application.</param>
   ///<param name="picturesFolder">The folder in which pictures are saved.</param>
   ///<param name="draws">Whether the application has a rendering subsystem, which pictures require.</param>
   public Desktop(UiThread uiThread, string picturesFolder, bool draws)
   {
      _uiThread = uiThread;
      var platformWindowMembers = new PlatformWindowMembers();
      WindowManager = new WindowManager(platformWindowMembers, uiThread);
      Popups = new OpenPopups(platformWindowMembers);
      _topLevels = new TopLevelStack(WindowManager, Popups);
      _controlFinder = new ControlFinder(_topLevels);
      _taskbar = new Taskbar(WindowManager, uiThread);
      KeyboardInput = new KeyboardInput(uiThread, WindowManager);
      _mouseInput = new MouseInput(uiThread, _topLevels, KeyboardInput, DoubleClickSettings.Install());
      Keyboard = new Keyboard(uiThread, KeyboardInput);
      Mouse = new Mouse(uiThread, _mouseInput, KeyboardInput, new MouseTargetFinder(WindowManager, Popups, _topLevels, new LightDismissLayer()), WindowManager);
      _pictures = new DesktopPictures(new Painter(WindowManager, _topLevels), uiThread, picturesFolder, isAvailable: draws);
      _waiter = new ConditionWaiter(uiThread, WindowManager, _pictures);
   }

   public WindowManager WindowManager { get; }

   public OpenPopups Popups { get; }

   public KeyboardInput KeyboardInput { get; }

   public IMouse Mouse { get; }

   public IKeyboard Keyboard { get; }

   public IReadOnlyList<Window> Windows => Run<IReadOnlyList<Window>>(() => [..WindowManager.ShownFromFront.Select(it => it.Window)]);

   public IReadOnlyList<TopLevel> TopLevels => Run<IReadOnlyList<TopLevel>>(() => [.._topLevels.FromBack.Reverse()]);

   public Window? ActiveWindow => Run(() => WindowManager.Active?.Window);

   public IWindowFrame GetFrame(Window window) => new WindowFrame(window, WindowManager, _uiThread);

   public void SwitchTo(Window window) => _taskbar.SwitchTo(window);

   public TControl Find<TControl>(string text, Window? window = null) where TControl : Control => _uiThread.SettleAndRun(() => _controlFinder.Find<TControl>(text, window));

   public IMenu GetOpenMenu() => _uiThread.SettleAndRun(() => ShownMenu.FindOpen(this, Popups) ?? throw new ImpossibleUserActionException("No menu is open."));

   public IMenu GetMenu(Menu menu) => new ShownMenu(this, Popups, "the menu", menu);

   public void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout = null, Func<string>? getDetails = null) => _waiter.WaitUntil(condition, description, timeout, getDetails);

   public void WaitUntilIdle() => _uiThread.RunWait(_uiThread.Settle);

   public TResult Run<TResult>(Func<TResult> function) => _uiThread.Run(function);

   public void Run(Action action) => _uiThread.Run(action);

   public Bitmap CapturePicture() => _pictures.Capture();

   public Bitmap CapturePicture(Window window) => _pictures.Capture(window);

   public string SavePicture(string name) => _pictures.Save(name);

   public string SavePicture(Window window, string name) => _pictures.Save(window, name);

   public void CloseAllWindows() => Run(() =>
   {
      WindowManager.CloseAll();
      _uiThread.Settle();
      _mouseInput.Reset();
      KeyboardInput.Reset();
      ThrowIfAnyWindowIsShown();
   });

   void ThrowIfAnyWindowIsShown()
   {
      var shown = WindowManager.ShownFromFront.Select(it => it.Window.Describe()).ToList();
      if(shown.Count > 0) throw new InvalidOperationException($"Not all windows were closed. Still shown: {string.Join(", ", shown)}. The application cancelled the closing of a window, or showed a window while the windows were closed.");
   }
}
