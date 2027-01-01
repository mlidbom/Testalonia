# Changelog

All notable changes to the package Testalonia. The format is that of [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Fixed

- **Two screenshots of the same state of a window could differ by a few pixels,** which nobody sees, but which a test that compares
  screenshots exactly finds. Avalonia draws only the part of a window that has changed, and the edges of rounded corners then get slightly
  different colors, depending on which part that is. Testalonia now has the windows and popups in a screenshot drawn entirely. Stored
  screenshots that a test compares exactly can therefore differ once from those of this version.
  - **A screenshot of a window in which little has changed takes a few milliseconds longer:** about 10 in a window of 1800 × 1000 pixels
    with 600 buttons.
  - **The frames that a test reads with `CaptureRenderedFrame`** are still drawn as Avalonia does.

## [0.12.0] - 2027-01-01

### Added

- **`DesktopOptions.SkipAnimationsBeforeScreenshots`** makes the running transitions and animations skip to their end before each
  screenshot: `new DesktopOptions { SkipAnimationsBeforeScreenshots = true }`. A screenshot then shows, for example, a dialog that has just
  opened as it is after it has faded in. A test that waits before its screenshots for that reason no longer has to. The default is false.
  - **The animations have ended for the application too.** Endless animations, such as that of a progress ring, continue from another
    position.
  - **These do not skip:** the part of an animation that is more than 10 seconds away, and what the application animates with a
    `DispatcherTimer` or `TopLevel.RequestAnimationFrame`.
  - **The screenshot that `IDesktop.WaitUntil` saves after a timeout** shows the animations as they are.
  - **With this option, Testalonia uses more private API.** Of Avalonia: `IGlobalClock`, `Compositor.Server` and `ServerCompositor.Clock`. Of
    .NET: the field `Stopwatch._elapsed`. When the desktop is created, it checks that they exist. Without the option, it doesn't use them.

## [0.11.0] - 2027-01-01

### Added

- **`IMouse.ScrollIntoView(control)`** turns the mouse wheel until a control is visible: `desktop.Mouse.ScrollIntoView(saveButton)`. A
  click on a control that is scrolled out of view still throws an `ImpossibleUserActionException`, because a user has to scroll first
  too.

## [0.10.0] - 2027-01-01

**Tests with large windows run much faster, because Testalonia has the windows drawn only when something reads their image.** In one
application with a large settings window, the window tests took less than half as long: 45 seconds instead of 113. Layout, animations and
the mouse work as before.

**This version can make tests fail that passed before:**

- **The faster run can expose errors of timing,** in a test or in the application, that the slow drawing used to hide. For example, a test
  now presses Esc before the application has loaded its data. If it is an error of the test, wait for the state that the test needs, with
  `IDesktop.WaitUntil`. But it can be a real error of the application: a user can be that fast too.
- **A screenshot can show an animation that is still running,** because the test captures it sooner: for example a dialog that is almost
  transparent while it fades in, or a button that still looks disabled. The slow drawing used to outlast such animations. Before the
  screenshot, wait until the animation has ended.
- **A test that reads the image of a window through `Avalonia.Headless`** instead of a screenshot has to change in two cases. Otherwise, it
  gets an old image or null:
  - **It calls `GetLastRenderedFrame`** after a user action or a wait. Call `CaptureRenderedFrame` instead, which draws the window first.
  - **It calls `CaptureRenderedFrame` outside `IDesktop.Run`,** in an application that `IDesktop.Start` has started: for example through
    `Dispatcher.UIThread`, or after an `await` in the code that `IDesktop.Run` executes. Call it directly inside `IDesktop.Run`. In a
    `HeadlessUnitTestSession`, it can be called anywhere.
- **A test that checks that a control draws itself,** for example by counting the calls of `ICustomDrawOperation.Render`, must capture a
  screenshot first. Avalonia still calls `Render` of a control without one.

### Changed

- **Testalonia has the windows and popups drawn only for a screenshot, and when the code of a test requests a frame** inside
  `IDesktop.Run`, or in the condition or the details of `IDesktop.WaitUntil`. This includes the screenshot that `IDesktop.WaitUntil` saves
  after a timeout. Before, it had them drawn several times for each click or key press.
- **`IDesktop.WaitUntilIdle` no longer promises that the windows are rendered,** only that they are laid out.
- **Testalonia uses four more members of Avalonia's private API:** `ITopLevelImpl.Surfaces`, `IPlatformRenderSurface.IsReady`,
  `IFramebufferPlatformSurface.CreateFramebufferRenderTarget` and `IPlatformRenderSurfaceRenderTarget.State`. When the desktop is created,
  it checks that they exist.

## [0.9.0] - 2027-01-01

### Added

- **`IDesktop.IsMenuOpen`** is true when a context menu or menu flyout is open, which `IDesktop.GetOpenMenu` then returns. A test can
  thereby check that a right-click opens no menu, or that a menu has closed. Drop-down lists, tooltips and the submenus of a menu bar
  don't count.

### Fixed

- **`IDesktop.GetOpenMenu` no longer returns a menu bar that is in an open `Flyout`.** It returns only a context menu or a menu flyout, as
  documented, and throws an `ImpossibleUserActionException` when none is open. For a menu bar, call `IDesktop.GetMenu`.

## [0.8.0] - 2027-01-01

**This version can make tests fail that passed before,** if they do something that a user cannot do:

- **Use the mouse outside the screen, or enlarge a window beyond it.** The screen has 1920 x 1280 pixels by default. Specify a larger one:
  `new DesktopOptions { ScreenSize = new PixelSize(3840, 2160) }`. Or move the window first, with `IWindowFrame.MoveTo`, or show it at
  another position.
- **Resize a window while it is maximized or full screen.** Restore the window first.

### Changed

- **The mouse pointer stops at the edge of the screen,** as on a real desktop:
  - A click or any other mouse action on a control outside the screen throws an `ImpossibleUserActionException` that states the reason. The
    same applies to a `position` outside the screen.
  - A control that is partly on the screen can still be clicked. Without a `position`, the target is the center of the part that is visible
    and on the screen.
  - `IMouse.Drag`, `IMouse.MoveBy`, and `IMouse.MoveTo` while a button is held down stop at the edge. Before, the documentation of
    `IMouse.MoveTo` stated that the mouse pointer can then be moved to any position. A drag to a control that is entirely outside the
    screen throws an `ImpossibleUserActionException`.
- **`IWindowFrame.ResizeTo` stops when the lower right corner of the window is at the edge of the screen,** as on Windows. The maximum size
  therefore depends on the position of the window. At the position 0, 0, the maximum client area is 8 pixels less wide and 31 pixels less
  high than the screen: the title bar and the borders need room too. The application can still give its windows any size.
- **`IWindowFrame.ResizeTo` moves a window down that is partly above the screen,** to the upper edge of the screen, as Windows does.
- **`IWindowFrame.ResizeTo` throws an `ImpossibleUserActionException` when the window is maximized or full screen.** Before, it resized the
  window, which remained maximized or full screen. On Windows, a user cannot resize such a window. Restore a maximized window first, with
  `IWindowFrame.ClickMaximizeButton`.

## [0.7.2] - 2027-01-01

### Fixed

- **A control can be clicked while a popup is open that passes the click on to the control.** `IMouse.Click`, `RightClick`, `DoubleClick`,
  `HoldDown` and `Drag` threw an `ImpossibleUserActionException` for a control outside such a popup. Now they close the popup and click,
  press or drag the control, as on Windows. This applies to a popup with `Popup.OverlayDismissEventPassThrough`, and to every
  `ContextMenu`, because Avalonia sets that property for it. **A test that expects the exception for a control beside an open
  `ContextMenu` now fails.** Beside other menus, such as a `MenuFlyout`, a click is still impossible by default.

### Changed

- **The documentation no longer promises an `ImpossibleUserActionException` for every control outside an open menu.** It now promises the
  exception only if a click there does nothing but close the menu or other popup. Beside a `ContextMenu`, the click is possible.
- **The message of the `ImpossibleUserActionException` for a control outside an open popup** now also applies to popups other than menus and
  drop-down lists. For a mouse move, a hover and the mouse wheel, the message states the actual reason: these do not reach the controls
  outside the popup.

## [0.7.1] - 2027-01-01

### Fixed

- **The transparent parts of a popup or window no longer make a hole in a screenshot.** They show what is behind them, as on Windows, and
  partly transparent parts are blended with it. Before, for example, the pixels at the rounded corners of a menu were transparent in the
  screenshot, although the window was behind them. The screenshot is still transparent where nothing is behind a popup.
- **A saved screenshot of a transparent window is transparent.** Before, its transparent pixels were black in the file, unless a popup was
  open.

Every pixel of an opaque window has the same color as before. The PNG file of a window without an open popup now has an alpha channel.

## [0.7.0] - 2027-01-01

### Added

- **`DesktopOptions.ScreenSize`** specifies the size of the screen, for `IDesktop.Start` and `UseTestalonia`:
  `new DesktopOptions { ScreenSize = new PixelSize(3840, 2160) }`. The default remains 1920 x 1280. The size applies to what the
  application reads from `Window.Screens`, to maximized, full-screen and snapped windows, and to the windows and popups that Avalonia
  places on the screen. It does not change the maximum size of a window or popup that is sized to its content, which remains
  1920 x 1080.

### Changed

- **Testalonia uses two more members of Avalonia's private API,** the setters of `Screen.Bounds` and `Screen.WorkingArea`. When the
  desktop is created, it checks that they exist.

## [0.6.2] - 2027-01-01

### Changed

- **The documentation now guarantees that a call releases the keys and the mouse button that it has pressed, also when the call throws an
  exception.** This applies to `IKeyboard.Press` and `Type`, and to the clicks and drags of `IMouse`. The behavior is that of 0.6.1.

## [0.6.1] - 2027-01-01

### Fixed

- **A key or a mouse button no longer stays held down when the application throws an exception** during `IKeyboard.Press`,
  `IKeyboard.Type`, `IMouse.Click`, `RightClick`, `DoubleClick` or `Drag`. Before, a modifier key that stayed held down affected all later
  input, and after a mouse button had stayed held down, each later click threw an `ImpossibleUserActionException`. Now the key or button
  is released before the call throws the exception. Three consequences for a test that expects such an exception:
  - The application receives the release. A button that was clicked can therefore still raise its `Click` event.
  - When the application throws another exception on the release, the call throws an `AggregateException` that contains both.
  - A test that released the mouse button itself after the exception must no longer do so: `IMouse.Release` throws an
    `InvalidOperationException` when no button is held down.
- **`IMouse.Drag` releases the mouse button when the target is not shown,** and then throws the `ImpossibleUserActionException`.
- **When the application throws an exception on the release of a modifier key,** the other modifier keys of that call are released too.
- **A click no longer throws a `NullReferenceException`** when the application calls `IDesktop.CloseAllWindows` in a handler of the press.

`IKeyboard.HoldDown` and `IMouse.HoldDown` are unchanged: the key or button remains held down until the test releases it.

## [0.6.0] - 2027-01-01

### Added

- **`IMouse.ScrollLeft` and `IMouse.ScrollRight`** tilt the mouse wheel over a control, which scrolls it horizontally.

## [0.5.1] - 2027-01-01

### Fixed

Testalonia kept controls, windows and popups in memory after the application had removed or closed them. A test that checks that such an
object is garbage collected therefore failed, although the application was correct.

- **A control that had received a key press** stayed in memory until the next key press. This also applied to key presses that a test
  sends directly through `Avalonia.Headless`, and to those for which a key handler of the application throws an exception.
- **A window or popup that was closed while the mouse pointer was over it** stayed in memory until the next mouse input.
- **A window or popup that was closed while a mouse button was held down in it** stayed in memory until the button was released.

Also fixed:

- **A key press that a key handler of the application forwards to another control,** by raising a `KeyDown` event of its own: whether
  Testalonia sends the text of the key now depends on `Handled` of the original event. Before, it depended on the forwarded event, so a
  key press that the application had handled could still type its character.

## [0.5.0] - 2027-01-01

### Added

- **`IDesktop.GetDisplayedTexts(control)`** returns the texts that a control displays, such as the labels in a dialog or the columns of a
  row: `desktop.GetDisplayedTexts(dialog)`. It reads the texts by which `IDesktop.Find` finds a control: without hidden texts, and
  without the underscore that marks an access key.

## [0.4.0] - 2027-01-01

**Breaking:** some public names are renamed to the standard terms. No behavior changes, and the old names are removed. To upgrade,
replace the names in the table.

### Changed

| Old name | New name |
| --- | --- |
| `IMouse.RestOn` | `IMouse.Hover` |
| `IDesktop.CapturePicture()` | `IDesktop.CaptureScreenshot()` |
| `IDesktop.CapturePicture(Window)` | `IDesktop.CaptureScreenshot(Window)` |
| `IDesktop.SavePicture(string)` | `IDesktop.SaveScreenshot(string)` |
| `IDesktop.SavePicture(Window, string)` | `IDesktop.SaveScreenshot(Window, string)` |
| `DesktopOptions.PicturesFolder` | `DesktopOptions.ScreenshotsFolder` |
| The parameter `at` of `IMouse.Click`, `DoubleClick`, `RightClick`, `MoveTo`, `HoldDown` and `RestOn`, which is now `Hover` | `position` |

- **The parameter `position`** affects only calls that name the argument: `Click(control, at: point)` is now
  `Click(control, position: point)`.
- **The default folder of the screenshots** is now `DesktopScreenshots` instead of `DesktopPictures`, in the same parent folder. A CI
  workflow that uploads the folder, or a `.gitignore` that lists it, may have to be adapted.
- **The exception messages** contain "screenshot" instead of "picture". A test that checks one of them may have to be adapted:
  - `IDesktop.CaptureScreenshot` and `IDesktop.SaveScreenshot`: "The screenshot cannot be captured: …" and "Screenshots cannot be
    captured: …"
  - `IDesktop.WaitUntil`, after a timeout: "Screenshot of the desktop: …"

## [0.3.2] - 2027-01-01

### Changed

- **All exception messages are rewritten in precise terms.** A test that checks a message may have to be adapted. Examples:
  - "The Button "Save" cannot be clicked: the dialog "Discard changes?" is modal and blocks input to the window "Annual report"."
  - "Timed out after 30 seconds waiting until the document was saved."
  - "Keyboard input is not possible: no window is active."
- **The file name of the picture that `IDesktop.WaitUntil` saves after a timeout** begins with "Timed out waiting until" instead of
  "Waited in vain until".
- The documentation comments, `README.md` and the description of the package are rewritten in precise terms. The documentation
  comments also state exceptions that were thrown before but not documented, such as the `TimeoutException` of `IMenu.OpenSubmenu`.

### Fixed

- A click on a `Button` whose `Command` cannot execute throws an `ImpossibleUserActionException` that states this reason. It threw an
  `InvalidOperationException` with the message "Sequence contains no matching element". The same applies to a control that overrides
  `IsEnabledCore`.
- Three exception messages stated an incorrect reason:
  - For a control whose `IsHitTestVisible` is false, that the control behind it was in front of it.
  - For a control in a window whose `IsHitTestVisible` is false, that the control was outside the window.
  - For a window whose owner is minimized, that the window itself was minimized.

## [0.3.1] - 2027-01-01

### Changed

- **The message of `EarlierUnhandledException`** now states that the call was not executed and can be retried: "Before this call,
  the application threw an unhandled NotSupportedException on the UI thread. This call was not executed and can be retried."
- The documentation of `IDesktop.WaitUntilIdle` states that it can also be called on the UI thread, such as inside `IDesktop.Run`.

### Fixed

- `IMenu.Choose` with the text of an item in a submenu throws an exception that the application throws during the call as it is.
  When the application threw it between two of the clicks, `IMenu.Choose` threw it in an `EarlierUnhandledException`, although it
  had already clicked an item.

## [0.3.0] - 2026-12-31

### Added

- `IDesktop.Find`: finds a control as a person does, by the text that it shows, also in open menus, lists and dialogs:
  `desktop.Find<Button>("Save")`. An icon without words is found by its tooltip or its name for screen readers. When there is
  no such control, the message lists the others of its kind.
- The parameter `modifiers` of `IMouse.Click`, `DoubleClick`, `RightClick`, `Drag`, `ScrollDown` and `ScrollUp`: holds keys such
  as Ctrl down meanwhile, and releases them also when the call throws an exception.
- `IDesktop.WaitUntilIdle`: waits until the application has laid out and drawn its windows, and has done all that is waiting on
  the UI thread.

### Changed

- **An exception that the application threw before a call** is now thrown in an `EarlierUnhandledException`, whose message tells
  that the call probably has nothing to do with it. `IDesktop.WaitUntil` and `IDesktop.WaitUntilIdle` still throw it as it is, and
  so does every call that the application throws it during.
- `IKeyboard.Press` releases the modifier keys also when it throws an exception.

## [0.2.1] - 2026-12-31

### Fixed

- A hidden window that is shown again has the state that the application has set last, as on Windows. It always was in its
  normal state.
- A window that the application has moved or resized while it was hidden is there, and has that size, when it's shown again.

## [0.2.0] - 2026-12-31

### Added

- `IWindowFrame.SnapToLeftHalf` and `IWindowFrame.SnapToRightHalf`: snap a window to half of the screen, as with Win+Left and
  Win+Right.

### Fixed

- `IDesktop.Run` and the other members no longer throw an exception that the application has handled itself, in a handler of
  `Dispatcher.UnhandledException`.
- When a window is maximized, minimized or restored, nothing that the application has posted runs before the window has its new
  state. It used to see a window with its new position and size, but its old state.

## [0.1.0] - 2026-12-31

The first version.

### Added

- `IDesktop`: a desktop that exists only in memory, on which an Avalonia application shows its windows. It does with them what
  Windows does: one window is active at a time, dialogs block their owner, menus and tooltips open in windows of their own,
  and minimized, maximized and hidden windows are where Windows puts them.
- `IDesktop.Mouse` and `IDesktop.Keyboard`: do what a person can do, and throw an `ImpossibleUserActionException` that tells
  why when a person couldn't do it.
- `IDesktop.GetFrame`: the title bar and the edges of a window.
- `IDesktop.GetOpenMenu` and `IDesktop.GetMenu`: choose from a menu by its texts.
- `IDesktop.TopLevels`: all that is on the screen, from the front, with the popups that are open over the windows.
- `IDesktop.WaitUntil`: waits while the application runs, with its timers and animations.
- `IDesktop.CapturePicture` and `IDesktop.SavePicture`: pictures of a window with its open menus, and of the whole desktop.
- `AppBuilderExtensions.UseTestalonia`: for specifications that run in Avalonia's `HeadlessUnitTestSession`.
