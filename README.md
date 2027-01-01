# Testalonia

An in-memory desktop for testing applications with an [Avalonia](https://avaloniaui.net) UI.

With `Avalonia.Headless`, a test can show windows that exist only in memory. But it simulates only the windows, not the desktop:

- All windows are active at the same time.
- A window can be clicked while a modal dialog blocks it.
- A maximized window keeps its size.
- `Dispatcher.RunJobs` does not run the timers that are due.

A test can therefore pass although a user could not perform its actions.

Testalonia is used together with `Avalonia.Headless`, and adds the desktop. Windows, dialogs, menus and tooltips behave as on
Windows, [according to recordings of real windows](https://github.com/mlidbom/Testalonia/blob/main/dev_docs/what-windows-does.md).
The mouse and the keyboard perform only actions that a user can perform.

```csharp
IDesktop desktop = IDesktop.Start(() => AppBuilder.Configure<App>().UseSkia());

MainWindow window = desktop.Run(() => new MainWindow());
desktop.Run(() => window.Show());

desktop.Mouse.Click(desktop.Find<TextBox>("Name"));
desktop.Keyboard.Type("Annual report");
desktop.Keyboard.Press(PhysicalKey.S, KeyModifiers.Control);
desktop.WaitUntil(() => window.Title == "Annual report", "the document was saved");
```

## Impossible user actions

A click on a control that a user could not click throws an `ImpossibleUserActionException`. The message states the reason:

> The Button "Save" cannot be clicked: the dialog "Discard changes?" is modal and blocks input to the window "Annual report".

The same applies to a control that is disabled, hidden, scrolled out of view or outside the screen, or that another control or window
covers. It also applies to a control outside an open menu or other popup in the same window, if a click there only closes the popup.
Some popups, such as a `ContextMenu`, also pass the click on to the control. That click is possible.

## Features

| | |
| --- | --- |
| `IDesktop.Find<Button>("Save")` | Finds a control by its displayed text, including controls in open menus, drop-down lists and dialogs. Finds an icon by its tooltip, and any control, such as a text box, by its `AutomationProperties.Name`. When no control matches, the exception message lists the other controls of that type |
| `IDesktop.GetDisplayedTexts(dialog)` | Reads the texts that a control displays, such as the labels in a dialog, the columns of a row, or a tooltip |
| `IDesktop.Mouse` | Clicks, double-clicks, right-clicks, drags, scrolls vertically and horizontally, scrolls a control into view, holds a button down, and hovers over a control to open its tooltip. With Ctrl held down: `Click(row, modifiers: KeyModifiers.Control)` |
| `IDesktop.Keyboard` | Types text, presses keys and keyboard shortcuts, and holds keys down |
| `IDesktop.GetFrame(window)` | Closes, minimizes and maximizes a window with its title bar buttons, moves and resizes it, and snaps it to half of the screen |
| `IDesktop.SwitchTo(window)` | Activates a window and brings it to the front, as a click on its taskbar button does |
| `IDesktop.GetOpenMenu()`, `GetMenu(menu)` | Reads the items of a menu, and chooses from it: `desktop.GetOpenMenu().Choose("Move to", "Another folder")` |
| `IDesktop.IsMenuOpen` | Whether a context menu or menu flyout is open, for example to check that a right-click opens none |
| `IDesktop.TopLevels` | The windows and the open menus, drop-down lists and tooltips that are on the screen, in z-order from front to back |
| `IDesktop.WaitUntil(condition, description)` | Waits until a condition is true, while the application runs with its timers and animations. The message of the `TimeoutException` contains the description and the path of a screenshot of the desktop |
| `IDesktop.WaitUntilIdle()` | Waits until the application has laid out a change that the test has made directly |
| `IDesktop.SaveScreenshot(window, name)` | Saves a screenshot of a window with its open menus. Without a window, saves a screenshot of the entire desktop |
| `IDesktop.CloseAllWindows()` | Closes all windows at the end of a test |

## Unhandled exceptions of the application

After `IDesktop.Start`, a call to the `IDesktop` throws an unhandled exception that the application throws on the UI thread:

- **During a call:** that call throws the exception unchanged.
- **Between two calls,** for example in code that loads data in the background: the next call throws the exception in an
  `EarlierUnhandledException`. That call was not executed and can be retried.
- **`WaitUntil` and `WaitUntilIdle`** throw the exception unchanged in both cases.

## Two ways to create a desktop

**`IDesktop.Start`** runs the application on a dedicated UI thread. Every member of `IDesktop` can be called from any thread, and
`Run` executes your own code on the UI thread. Avalonia allows only one application per process. The tests of a process therefore
share the application, and must run one at a time.

**`UseTestalonia`** is for tests that run on the UI thread in Avalonia's `HeadlessUnitTestSession`. Call it instead of
`UseHeadless`:

```csharp
public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().UseTestalonia();
```

`IDesktop.Current` is then the desktop of the current test.

**Screenshots require a rendering subsystem,** such as Skia, which `UseSkia` configures. Without one, the windows are not rendered.

## When the windows are drawn

Drawing takes most of the time of a click in a large window. Therefore, Testalonia has the windows drawn only for a screenshot, and
when your own code requests a frame. Layout, animations and the mouse do not depend on it.

To read the image of a window directly, call `CaptureRenderedFrame` of `Avalonia.Headless`. After `IDesktop.Start`, call it inside
`IDesktop.Run`: `desktop.Run(() => window.CaptureRenderedFrame())`. `GetLastRenderedFrame` does not request a frame, and can return an
old image or null.

## Animations in screenshots

A test is usually faster than an animation. A screenshot can therefore show, for example, a dialog that is still almost transparent
while it fades in. With `DesktopOptions.SkipAnimationsBeforeScreenshots`, the running animations skip to their end before each
screenshot, without waiting:

```csharp
IDesktop.Start(() => AppBuilder.Configure<App>().UseSkia(), new DesktopOptions { SkipAnimationsBeforeScreenshots = true });
```

The animations have then ended for the application too. What the application animates with a timer of its own does not skip.

## The size of the screen

The screen has 1920 x 1280 pixels, unless `DesktopOptions.ScreenSize` specifies another size:

```csharp
IDesktop.Start(() => AppBuilder.Configure<App>().UseSkia(), new DesktopOptions { ScreenSize = new PixelSize(3840, 2160) });
```

`UseTestalonia` has the same parameter. The size applies to the entire application: to what it reads from `Window.Screens`, to
maximized, full-screen and snapped windows, and to the windows and popups that Avalonia places on the screen.

The mouse pointer stops at the edge of the screen. A control outside the screen therefore cannot be clicked, and `IWindowFrame.ResizeTo`
enlarges a window only until its lower right corner is at the edge.

## Limitations

Testalonia does not simulate:

- **Input methods,** for example for Japanese. `Keyboard.Type("日本")` enters the text without composition.
- **Multiple monitors, scaling, and a change of the screen size** while the application runs. There is one screen, with a scaling of 1.
- **The effect of the screen size on windows that are sized to their content.** With `Window.SizeToContent`, a window has at most
  1920 x 1080 pixels, regardless of the size of the screen. On a small screen, it can therefore be larger than the screen. Popups have
  the same limit, but by default, Avalonia also limits them to the screen.
- **File dialogs, icons in the notification area, and drag and drop between applications.**
- **The appearance of title bars and borders,** which Windows draws. Screenshots do not contain them.

## Compatibility

Testalonia requires Avalonia 12.1.5 or later. It uses some members of Avalonia's private API, so a new version of Avalonia can
require a new version of Testalonia. When the desktop is created, Testalonia checks that these members exist. If one is missing, it
throws a `NotSupportedException` that names the member.
