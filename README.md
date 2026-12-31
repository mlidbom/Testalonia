# Testalonia

A desktop for the tests of an application with an [Avalonia](https://avaloniaui.net) UI.

`Avalonia.Headless` lets a test show windows that exist only in memory. But it imitates a window, not the desktop around it:
all windows are active at once, a window behind an open dialog can be clicked, a maximized window keeps its size, and timers
stand still. So a test can pass on something that a person can't do.

Testalonia is used beside `Avalonia.Headless`, and adds that desktop. Windows, dialogs, menus and tooltips do what they do on
Windows, [as recorded from real windows](https://github.com/mlidbom/Testalonia/blob/main/dev_docs/what-windows-does.md). And its mouse and
keyboard can do what a person can do, and nothing else.

```csharp
IDesktop desktop = IDesktop.Start(() => AppBuilder.Configure<App>().UseSkia());

MainWindow window = desktop.Run(() => new MainWindow());
desktop.Run(() => window.Show());

desktop.Mouse.Click(desktop.Find<TextBox>("Name"));
desktop.Keyboard.Type("Annual report");
desktop.Keyboard.Press(PhysicalKey.S, KeyModifiers.Control);
desktop.WaitUntil(() => window.Title == "Annual report", "the document was saved");
```

## What a person can't do throws

A click on something that a person couldn't click throws an `ImpossibleUserActionException`, and its message tells why:

> The Button "Save" can't be clicked: the dialog "Discard changes?" is open and blocks the window "Annual report".

It's the same for a control that is disabled, hidden, covered by another one, scrolled out of sight, behind another window or
beside an open menu.

## What there is

| | |
| --- | --- |
| `IDesktop.Find<Button>("Save")` | Find a control by the text that it shows, also in open menus, lists and dialogs. An icon is found by its tooltip, and any control, such as a text box, by its `AutomationProperties.Name`. When there is none, the message lists the others of its kind |
| `IDesktop.Mouse` | Click, double-click, right-click, drag, scroll, hold a button down, and rest on a control to see its tooltip. With Ctrl held down: `Click(row, modifiers: KeyModifiers.Control)` |
| `IDesktop.Keyboard` | Type text, press keys and shortcuts, and hold keys down |
| `IDesktop.GetFrame(window)` | Close, minimize and maximize a window by its title bar, move and resize it, and snap it to half of the screen |
| `IDesktop.SwitchTo(window)` | Bring a window to the front, as from the taskbar |
| `IDesktop.GetOpenMenu()`, `GetMenu(menu)` | Read a menu, and choose from it: `desktop.GetOpenMenu().Choose("Move to", "Another folder")` |
| `IDesktop.TopLevels` | What is on the screen, from the front: the windows, and the menus, lists and tooltips that are open over them |
| `IDesktop.WaitUntil(condition, description)` | Wait while the application runs, with its timers and animations. After a timeout, the message tells what was waited for, and where a picture of the desktop is |
| `IDesktop.WaitUntilIdle()` | Let the application lay out and draw what the test has just changed itself |
| `IDesktop.SavePicture(window, name)` | Save a picture of a window with its open menus. Without a window, of the whole desktop |
| `IDesktop.CloseAllWindows()` | Clean up at the end of a test |

## What the application throws

When the application throws an unhandled exception on the UI thread, a call to the `IDesktop` throws it:

- **During a call,** that call throws the exception as it is.
- **Between two calls,** such as in code that loads data in the background, the next call throws it in an
  `EarlierUnhandledException`. That call was not executed and can be retried.
- **`WaitUntil` and `WaitUntilIdle`** throw it as it is in both cases.

## Two ways to start

**`IDesktop.Start`** runs the application on a UI thread of its own, as a real one does. Every member of `IDesktop` can be used from
any thread, and `Run` runs your own code on the UI thread. Avalonia allows one application per process, so the tests of a process
share it, and run one at a time.

**`UseTestalonia`** is for tests that run on the UI thread in Avalonia's own `HeadlessUnitTestSession`. Use it where you would
use `UseHeadless`:

```csharp
public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().UseTestalonia();
```

Then `IDesktop.Current` is the desktop of the test that runs.

**With `UseSkia`, the windows are drawn,** and there are pictures. Without it, nothing is drawn.

## What it doesn't do

- **Input methods,** such as for typing Japanese. `Keyboard.Type("日本")` enters the text, but there is no composition.
- **More than one monitor.** The screen has 1920 x 1280 pixels.
- **File dialogs, the icon in the notification area, and dragging between programs.**
- **The look of title bars and frames,** which Windows draws. They aren't in the pictures.

It needs Avalonia 12.1.5 or later. It uses a few members that Avalonia hides from other assemblies, so a new version of
Avalonia can require a new version of Testalonia. Testalonia checks for them when the desktop starts, and throws an exception
that names what is missing.
