using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Testalonia._private;

namespace Testalonia;

///<summary>
/// A desktop that exists only in memory, on which an Avalonia application shows its windows. It does with them what Windows does, and a specification does with them, through<br/>
/// <see cref="Mouse"/>, <see cref="Keyboard"/> and <see cref="GetFrame"/>, what a person can do, and nothing else.
///</summary>
///<remarks>
/// There are two ways to get one:<br/>
/// - <see cref="Start"/> runs the application on a UI thread of its own, as a real one does. Every member can then be used from any thread.<br/>
/// - <see cref="AppBuilderExtensions.UseTestalonia"/>, where something else runs the UI thread, such as Avalonia's <see cref="HeadlessUnitTestSession"/>. The members must then be used on that thread.<br/>
/// <b>An unhandled exception that the application throws on the UI thread</b> would end a real application. After <see cref="Start"/>, a member throws it instead:<br/>
/// - The member that is being executed throws the exception as it is.<br/>
/// - When none is, the next member that is called throws it in an <see cref="EarlierUnhandledException"/>. That call was not executed and can be retried.<br/>
/// - <see cref="WaitUntil"/> and <see cref="WaitUntilIdle"/> throw it as it is in both cases.
///</remarks>
public interface IDesktop
{
   ///<summary>The desktop of the application that runs.</summary>
   ///<exception cref="InvalidOperationException">No application runs on a desktop.</exception>
   static IDesktop Current => DesktopPlatform.Current;

   ///<summary>Starts an application on a desktop, and on a UI thread that runs until the process ends. Avalonia allows one per process.</summary>
   ///<param name="buildApplication">Configures the application, without a windowing subsystem: <c>() => AppBuilder.Configure&lt;App>().UseSkia()</c>.<br/>
   /// Without a rendering subsystem such as Skia, nothing is drawn, and there are no pictures.</param>
   ///<param name="options">The defaults, when null.</param>
   static IDesktop Start(Func<AppBuilder> buildApplication, DesktopOptions? options = null) => DesktopThread.Start(buildApplication, options ?? new DesktopOptions());

   ///<summary>The mouse that the person uses.</summary>
   IMouse Mouse { get; }

   ///<summary>The keyboard that the person uses.</summary>
   IKeyboard Keyboard { get; }

   ///<summary>The windows that are shown, also those that are minimized, from the one in front to the one at the back.</summary>
   IReadOnlyList<Window> Windows { get; }

   ///<summary>All that is on the screen, from what is in front: the windows, and the menus, lists, tooltips and other popups that are open over them, which each have a top level of their own.</summary>
   ///<remarks>What is in a popup is found here, such as the text of a tooltip. It isn't found by searching the window that the popup is open over.</remarks>
   IReadOnlyList<TopLevel> TopLevels { get; }

   ///<summary>The window that has the keyboard. Null when none has.</summary>
   Window? ActiveWindow { get; }

   ///<summary>The title bar and the edges of <paramref name="window"/>, which Windows draws and Avalonia doesn't have.</summary>
   IWindowFrame GetFrame(Window window);

   ///<summary>Brings <paramref name="window"/> to the front, as a click on its button in the taskbar does. Restores it if it's minimized.</summary>
   ///<exception cref="ImpossibleUserActionException">The window isn't shown.</exception>
   void SwitchTo(Window window);

   ///<summary>
   /// Finds a control as a person does: by its text, in what is on the screen now, also in the dialogs, menus and lists that are open.<br/>
   /// <c>desktop.Mouse.Click(desktop.Find&lt;Button>("Save"))</c>
   ///</summary>
   ///<remarks>
   /// <b>The text</b> is what the control shows, or one of the texts in it, such as a column of a row. A control that shows no words, such as a button with an icon, is found by its <see cref="ToolTip"/>.<br/>
   /// A control is also found by its <see cref="AutomationProperties.NameProperty">AutomationProperties.Name</see>, which screen readers tell. What is typed in a text box doesn't count as its text.<br/>
   /// <b>It's found also when it can't be clicked,</b> because it's disabled, covered, or scrolled out of sight. The message of the <see cref="Mouse"/> then tells why.<br/>
   /// <b>It doesn't wait</b> until the control is shown. <see cref="WaitUntil"/> does.
   ///</remarks>
   ///<param name="text">The whole text, without the underscore of an access key. Upper and lower case matter.</param>
   ///<param name="window">Where to look, and in the menus, lists and tooltips that are open over it. Null for everywhere.</param>
   ///<typeparam name="TControl">What kind of control it is, such as <see cref="Button"/>. One of a derived type is found too.</typeparam>
   ///<exception cref="ImpossibleUserActionException">No such control is shown, and the message lists the others of its kind. Or there are several.</exception>
   TControl Find<TControl>(string text, Window? window = null) where TControl : Control;

   ///<summary>The menu that is open: the one that a click with the right button, or a button, has opened.</summary>
   ///<exception cref="ImpossibleUserActionException">No menu is open.</exception>
   IMenu GetOpenMenu();

   ///<summary>A menu that is always shown, such as the menu bar of a window.</summary>
   IMenu GetMenu(Menu menu);

   ///<summary>Waits until <paramref name="condition"/> is true. Meanwhile, the application runs as it does for a person: its timers, its animations, and what it does in the background.</summary>
   ///<param name="condition">Runs on the UI thread, many times.</param>
   ///<param name="description">What is waited for, as the end of "Waited in vain until …".</param>
   ///<param name="timeout">30 seconds when null.</param>
   ///<param name="getDetails">Runs on the UI thread, after the timeout. Returns what helps to find out why the condition isn't true.</param>
   ///<exception cref="TimeoutException">The condition didn't become true in time. The message tells what was waited for, and where pictures of the windows are saved.</exception>
   ///<exception cref="Exception">What <paramref name="condition"/> throws, or what the application throws on the UI thread meanwhile, or has thrown there since the last call, with nobody there to catch it.</exception>
   void WaitUntil(Func<bool> condition, string description, TimeSpan? timeout = null, Func<string>? getDetails = null);

   ///<summary>
   /// Waits until the application has done all that is waiting to be done on the UI thread, has laid out its windows, and has drawn them. <see cref="Mouse"/> and <see cref="Keyboard"/> do it after all that they do.<br/>
   /// It's for a specification that changes something itself, in <see cref="Run(Action)"/>, and then reads what comes of it, such as the size of a control.<br/>
   /// Can also be called on the UI thread, such as inside <see cref="Run(Action)"/>.
   ///</summary>
   ///<remarks>It doesn't wait for what the application does on other threads, for its timers, or for its animations. <see cref="WaitUntil"/> does.</remarks>
   ///<exception cref="Exception">What the application throws on the UI thread meanwhile, or has thrown there since the last call, with nobody there to catch it.</exception>
   void WaitUntilIdle();

   ///<summary>Runs <paramref name="function"/> on the UI thread, and returns its result. Runs it at once when called on that thread.</summary>
   ///<remarks>Avalonia itself catches what a handler of a <see cref="DispatcherTimer"/> throws, and tells nobody. That is so in every application, and a specification can't see it either.</remarks>
   ///<exception cref="Exception">What <paramref name="function"/> throws.</exception>
   TResult Run<TResult>(Func<TResult> function);

   ///<summary>Runs <paramref name="action"/> on the UI thread, as <see cref="Run{TResult}"/> runs a function.</summary>
   void Run(Action action);

   ///<summary>A picture of all windows and what is open over them, where they are on the screen. Their title bars aren't in it, but an outline shows where each window ends.</summary>
   ///<exception cref="InvalidOperationException">The application is configured without a rendering subsystem, such as Skia.</exception>
   Bitmap CapturePicture();

   ///<summary>A picture of <paramref name="window"/>, with the menus, lists and tooltips that are open over it. It is larger than the window where they reach outside of it.</summary>
   ///<exception cref="InvalidOperationException">The application is configured without a rendering subsystem, such as Skia, or the window isn't shown.</exception>
   Bitmap CapturePicture(Window window);

   ///<summary>Saves what <see cref="CapturePicture()"/> returns as <c><paramref name="name"/>.png</c> in <see cref="DesktopOptions.PicturesFolder"/>.</summary>
   ///<returns>The full path of the file.</returns>
   string SavePicture(string name);

   ///<summary>Saves what <see cref="CapturePicture(Window)"/> returns as <c><paramref name="name"/>.png</c> in <see cref="DesktopOptions.PicturesFolder"/>.</summary>
   ///<returns>The full path of the file.</returns>
   string SavePicture(Window window, string name);

   ///<summary>Closes every window, and releases the buttons and keys that are held down: for the end of a specification.</summary>
   ///<exception cref="InvalidOperationException">The application refuses to close a window.</exception>
   void CloseAllWindows();
}
