using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Testalonia._private;

namespace Testalonia;

///<summary>
/// An in-memory desktop on which an Avalonia application shows its windows. Windows, dialogs, menus and tooltips behave as on Windows.<br/>
/// <see cref="Mouse"/>, <see cref="Keyboard"/>, <see cref="GetFrame"/> and <see cref="SwitchTo"/> perform user actions. An action that a user could not perform throws an <see cref="ImpossibleUserActionException"/>.
///</summary>
///<remarks>
/// There are two ways to create a desktop:<br/>
/// - <see cref="Start"/> runs the application on a dedicated UI thread. Every member can then be called from any thread.<br/>
/// - <see cref="AppBuilderExtensions.UseTestalonia"/> is for an application whose UI thread is run by other code, such as Avalonia's <see cref="HeadlessUnitTestSession"/>.<br/>
///   The members must then be called on that thread. On another thread, they throw an <see cref="InvalidOperationException"/>.<br/>
/// <b>Unhandled exceptions:</b> an unhandled exception on the UI thread normally terminates the process. After <see cref="Start"/>, the members throw it instead:<br/>
/// - An exception that the application throws during a call is thrown unchanged by that call.<br/>
/// - An exception that the application throws between two calls is thrown by the next call, in an <see cref="EarlierUnhandledException"/>. That call is not executed and can be retried.<br/>
/// - <see cref="WaitUntil"/> and <see cref="WaitUntilIdle"/> throw the exception unchanged in both cases.<br/>
/// - Several exceptions are thrown in an <see cref="AggregateException"/>.
///</remarks>
public interface IDesktop
{
   ///<summary>The desktop of the running application.</summary>
   ///<exception cref="InvalidOperationException">No desktop has been created in this process.</exception>
   static IDesktop Current => DesktopPlatform.Current;

   ///<summary>
   /// Starts an application on a new desktop, and returns when the application is initialized.<br/>
   /// The application runs on a dedicated UI thread until the process exits. Avalonia allows only one application per process.
   ///</summary>
   ///<param name="buildApplication">
   /// Configures the application, without a windowing subsystem: <c>() => AppBuilder.Configure&lt;App>().UseSkia()</c>.<br/>
   /// Without a rendering subsystem, such as Skia, nothing is rendered, and no screenshots can be captured.
   ///</param>
   ///<param name="options">The options of the desktop. The default options when null.</param>
   ///<exception cref="InvalidOperationException"><see cref="Start"/> has already been called in this process.</exception>
   ///<exception cref="NotSupportedException">This version of Testalonia is not compatible with the version of Avalonia. The message names the member of Avalonia that is missing.</exception>
   static IDesktop Start(Func<AppBuilder> buildApplication, DesktopOptions? options = null) => DesktopThread.Start(buildApplication, options ?? new DesktopOptions());

   ///<summary>The mouse, which performs the mouse actions of a user.</summary>
   IMouse Mouse { get; }

   ///<summary>The keyboard, which performs the keyboard actions of a user.</summary>
   IKeyboard Keyboard { get; }

   ///<summary>The windows that are shown, including minimized windows, in z-order from front to back.</summary>
   IReadOnlyList<Window> Windows { get; }

   ///<summary>
   /// The top levels that are on the screen, in z-order from front to back: windows, and open popups such as menus, drop-down lists and tooltips.<br/>
   /// A window is not on the screen while it or its owner is minimized.
   ///</summary>
   ///<remarks>
   /// Each popup has its own top level. The controls in a popup, such as the text of a tooltip, are therefore visual descendants of that top level,<br/>
   /// and not of the window over which the popup is open.
   ///</remarks>
   IReadOnlyList<TopLevel> TopLevels { get; }

   ///<summary>The active window, which receives the keyboard input. Null when no window is active.</summary>
   Window? ActiveWindow { get; }

   ///<summary>Returns the frame of <paramref name="window"/>: the title bar and the borders, which Windows draws and Avalonia has no controls for.</summary>
   IWindowFrame GetFrame(Window window);

   ///<summary>Activates <paramref name="window"/> and brings it to the front, as a click on its taskbar button does. Restores the window if it is minimized.</summary>
   ///<exception cref="ImpossibleUserActionException">The window is not shown.</exception>
   void SwitchTo(Window window);

   ///<summary>
   /// Finds the control with the text <paramref name="text"/> on the screen, including open dialogs, menus and drop-down lists.<br/>
   /// <c>desktop.Mouse.Click(desktop.Find&lt;Button>("Save"))</c>
   ///</summary>
   ///<remarks>
   /// <b>A control matches</b> when one of these is equal to <paramref name="text"/>:<br/>
   /// - a text that the control displays, such as one column of a row, or all of its texts, separated by spaces<br/>
   /// - its <see cref="ToolTip"/>, if the control displays no letters or digits, such as a button with an icon<br/>
   /// - its <see cref="AutomationProperties.NameProperty">AutomationProperties.Name</see>, which screen readers use<br/>
   /// - the title, if the control is a window<br/>
   /// The content of a text box is not compared.<br/>
   /// <b>The control does not have to be clickable.</b> It can be disabled, covered or scrolled out of view. The exception that <see cref="Mouse"/> then throws states the reason.<br/>
   /// <b>The method does not wait</b> until the control is shown. Use <see cref="WaitUntil"/> for that.
   ///</remarks>
   ///<param name="text">The complete text, without the underscore that marks an access key. The comparison is case-sensitive.</param>
   ///<param name="window">The window to search, together with its open popups. All windows and popups when null.</param>
   ///<typeparam name="TControl">The type of the control, such as <see cref="Button"/>. Derived types match too.</typeparam>
   ///<exception cref="ImpossibleUserActionException">
   /// No control matches, or several do. When none does, the message lists the texts of the other controls of that type.<br/>
   /// Also thrown when <paramref name="window"/> is not on the screen.
   ///</exception>
   ///<exception cref="ArgumentException"><paramref name="text"/> is empty or consists only of white space.</exception>
   TControl Find<TControl>(string text, Window? window = null) where TControl : Control;

   ///<summary>
   /// Returns the texts that <paramref name="control"/> displays, such as the labels in a dialog or the columns of a row. Empty when it displays none.<br/>
   /// <c>desktop.GetDisplayedTexts(dialog).Contains("Discard changes?")</c>
   ///</summary>
   ///<remarks>
   /// <b>Each text</b> is the complete text of one <see cref="TextBlock"/>, without the underscore that marks an access key and without white space at the beginning and the end.<br/>
   /// <b>The order</b> is that of the visual tree, in which a panel lists its children in the order in which they were added.<br/>
   /// <b>Included</b> are texts that are covered or scrolled out of view, and the placeholder of an empty text box.<br/>
   /// <b>Not included</b> are:<br/>
   /// - hidden texts. The list is empty when the control itself is hidden, or its window is closed or minimized.<br/>
   /// - the content of a text box. Read <see cref="TextBox.Text"/>.<br/>
   /// - the title of a window. Read <see cref="Window.Title"/>.<br/>
   /// - texts in the open popups of the control, such as its tooltip. Specify the top level of the popup, which <see cref="TopLevels"/> contains.<br/>
   /// - text that a control renders without a <see cref="TextBlock"/>.
   ///</remarks>
   ///<param name="control">The control. Can also be a window, or the top level of a popup.</param>
   IReadOnlyList<string> GetDisplayedTexts(Control control);

   ///<summary>Whether a context menu or menu flyout is open, which <see cref="GetOpenMenu"/> then returns.</summary>
   ///<remarks>False when only other popups are open, such as drop-down lists, tooltips and the submenus of a menu bar.</remarks>
   bool IsMenuOpen { get; }

   ///<summary>Returns the context menu or menu flyout that is open. When several are open, returns the one that was opened last.</summary>
   ///<exception cref="ImpossibleUserActionException">No such menu is open: <see cref="IsMenuOpen"/> is false.</exception>
   IMenu GetOpenMenu();

   ///<summary>Returns the <see cref="IMenu"/> of a menu that is always shown, such as the menu bar of a window.</summary>
   IMenu GetMenu(Menu menu);

   ///<summary>Waits until <paramref name="condition"/> returns true. Meanwhile, the application continues to run, including its timers, animations and background work.</summary>
   ///<param name="condition">The condition. Called repeatedly on the UI thread.</param>
   ///<param name="description">Describes the condition in the message of the <see cref="TimeoutException"/>: "Timed out after 30 seconds waiting until <paramref name="description"/>."</param>
   ///<param name="timeout">The timeout. 30 seconds when null.</param>
   ///<param name="getDetails">Returns details for the message of the <see cref="TimeoutException"/>, such as the state that the condition depends on. Called on the UI thread after the timeout.</param>
   ///<exception cref="TimeoutException">
   /// <paramref name="condition"/> did not return true within the timeout. The message contains <paramref name="description"/>, the details, the windows that are shown,<br/>
   /// and the path of a screenshot of the desktop, if the application has a rendering subsystem.
   ///</exception>
   ///<exception cref="Exception">
   /// An exception that <paramref name="condition"/> or <paramref name="getDetails"/> throws, or an unhandled exception that the application throws on the UI thread during this call, or threw since the previous one.
   ///</exception>
   void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout = null, Func<string>? getDetails = null);

   ///<summary>
   /// Waits until the UI thread has executed all queued dispatcher operations, and the windows are laid out.<br/>
   /// Call it after a change that <see cref="Run(Action)"/> has made, before reading a result of that change, such as the size of a control. After an action of <see cref="Mouse"/> or <see cref="Keyboard"/>, it is not necessary.<br/>
   /// Can also be called on the UI thread, such as inside <see cref="Run(Action)"/>.
   ///</summary>
   ///<remarks>
   /// Does not wait for work on other threads, timers or animations. Use <see cref="WaitUntil"/> for that.<br/>
   /// Avalonia has called <see cref="Visual.Render"/> of the changed controls, but has not drawn the windows: see <see cref="Run{TResult}"/>.
   ///</remarks>
   ///<exception cref="Exception">An unhandled exception that the application throws on the UI thread during this call, or threw since the previous one.</exception>
   void WaitUntilIdle();

   ///<summary>Executes <paramref name="function"/> on the UI thread and returns its result. When called on the UI thread, executes it directly.</summary>
   ///<remarks>
   /// Avalonia swallows exceptions thrown by <see cref="DispatcherTimer"/> handlers. Testalonia cannot detect them.<br/>
   /// Testalonia has the windows drawn only for a screenshot, and when your own code requests a frame. To read the image of a window directly, call <see cref="HeadlessWindowExtensions.CaptureRenderedFrame"/> in <paramref name="function"/>.<br/>
   /// <see cref="HeadlessWindowExtensions.GetLastRenderedFrame"/> does not request a frame, and can return an old image or null.
   ///</remarks>
   ///<exception cref="Exception">An exception that <paramref name="function"/> throws.</exception>
   TResult Run<TResult>(Func<TResult> function);

   ///<summary>Executes <paramref name="action"/> on the UI thread, as <see cref="Run{TResult}"/> executes a function.</summary>
   void Run(Action action);

   ///<summary>
   /// Captures a screenshot of all windows and popups that are on the screen, cropped to the area that they occupy.<br/>
   /// The screenshot does not contain title bars. An outline marks the edges of each window.<br/>
   /// It shows running animations as they are at that moment, unless <see cref="DesktopOptions.SkipAnimationsBeforeScreenshots"/> is true.
   ///</summary>
   ///<returns>The screenshot, which the caller must dispose.</returns>
   ///<exception cref="InvalidOperationException">The application is configured without a rendering subsystem, such as Skia.</exception>
   Bitmap CaptureScreenshot();

   ///<summary>Captures a screenshot of <paramref name="window"/> and its open popups. If a popup extends beyond the window, the screenshot is larger than the window.</summary>
   ///<returns>The screenshot, which the caller must dispose.</returns>
   ///<exception cref="InvalidOperationException">The application is configured without a rendering subsystem, such as Skia, or the window is not shown, or it or its owner is minimized.</exception>
   Bitmap CaptureScreenshot(Window window);

   ///<summary>
   /// Saves the screenshot that <see cref="CaptureScreenshot()"/> returns as <c><paramref name="name"/>.png</c> in <see cref="DesktopOptions.ScreenshotsFolder"/>. Overwrites an existing file.<br/>
   /// Replaces characters that a file name cannot contain, and truncates a long name.
   ///</summary>
   ///<returns>The full path of the file.</returns>
   ///<exception cref="InvalidOperationException">The screenshot cannot be captured, for the reasons documented for <see cref="CaptureScreenshot()"/>.</exception>
   string SaveScreenshot(string name);

   ///<summary>
   /// Saves the screenshot that <see cref="CaptureScreenshot(Window)"/> returns as <c><paramref name="name"/>.png</c> in <see cref="DesktopOptions.ScreenshotsFolder"/>. Overwrites an existing file.<br/>
   /// Replaces characters that a file name cannot contain, and truncates a long name.
   ///</summary>
   ///<returns>The full path of the file.</returns>
   ///<exception cref="InvalidOperationException">The screenshot cannot be captured, for the reasons documented for <see cref="CaptureScreenshot(Window)"/>.</exception>
   string SaveScreenshot(Window window, string name);

   ///<summary>Closes all windows, and releases the mouse buttons and keys that are held down. Intended for the cleanup after a test.</summary>
   ///<exception cref="InvalidOperationException">A window is still shown, for example because the application has cancelled its closing.</exception>
   void CloseAllWindows();
}
