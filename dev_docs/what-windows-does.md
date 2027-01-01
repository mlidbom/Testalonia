# The behavior of Windows, and how it is recorded

Testalonia reproduces the behavior of windows, menus and tooltips on Windows. That behavior is recorded from real windows, not
assumed.

- **`test/Testalonia.DesktopScenarios`** contains the scenarios, such as closing the active window. They use only Avalonia, and an
  `IDesktopUser` that performs the user actions.
- **`test/Testalonia.DesktopScenarios.Recorder`** plays the scenarios on real windows, with the real mouse and keyboard, and saves
  the recordings in `test/Testalonia.DesktopScenarios/RecordedOnWindows`.
- **`When_a_scenario_is_played_that_was_recorded_on_Windows`** plays the same scenarios on Testalonia, and compares the results with
  the recordings.

## Updating the recordings

Update the recordings after a change to a scenario, and for each new version of Avalonia. The recorder controls the mouse and the
keyboard, so it runs only on the CI machines of GitHub:

1. Push the change. The workflow `record-scenarios.yml` starts automatically when a scenario has changed. To record with another
   version of Avalonia, start the workflow manually and specify the version.
2. Replace the folder `RecordedOnWindows` with the artifact of that name: `gh run download <run> -n RecordedOnWindows`.
3. Review the changes with `git diff`, and run the specifications.

**The recorder cannot run on a hidden desktop,** because Windows behaves differently there: no other window becomes active when the
active window is closed or hidden, minimized windows have another position, and mouse and keyboard input is not possible.

## Recorded behavior

### Activation and z-order

- **When the active window is closed,** its owner becomes active. If it has no owner, the next window in z-order becomes active.
- **When the active window is hidden or minimized,** the next window in z-order becomes active, not the owner. If there is no other
  window, no window is active.
- **Order of the events:** the previously active window is deactivated before the new one is activated.
- **An owned window** is always in front of its owner, also when it is not activated, and when only the owner is topmost.
- **A window that is shown** is in front of all others, also when it is not activated because `ShowActivated` is false.
- **Switching to an owned window** also brings its owner in front of other windows. Showing an owned window does not.

### State, position and size

- **A minimized window** is at the position (-32000, -32000) and keeps its size. If it was maximized before, it is maximized again when
  it is restored, also when the application restores it by setting its state to normal.
- **A hidden window that is shown again** has the state that the application set last, before or after it hid the window. State
  changes by the user are lost: a window that only the user has maximized is then in its normal state.
- **A hidden window that the application resizes** has the new size in its normal state. One that the application moves has the new
  position, but only if it was in its normal state when it was hidden.
- **A snapped window** is in its normal state. After it is minimized and restored, it is snapped again. After it is maximized and
  restored, or hidden and shown again, it has the position and size from before it was snapped.
- **Order of the changes:** when the user changes the state of a window, its position and size change before `WindowState`. When the
  application changes the state, they change after it. In both cases, no operation that the application has posted to the dispatcher
  is executed in between.

### Dialogs

- **A window that a modal dialog blocks** receives no mouse input, and its title bar buttons have no effect. But the application can
  activate it, and so can the user with the taskbar.

### Menus, drop-down lists and tooltips

- **They do not become the active window.** The focused control in them receives the keyboard input.
- **An open menu closes** when another window becomes active, and when the user clicks outside the menu. In the same window, that
  click has no other effect. In another window, it also activates that window and clicks the control under the mouse pointer.

### Transparency

- **The transparent parts of a popup** show what is behind them: its window, and beside it the other windows. Partly transparent parts
  are blended with what is behind them. Avalonia's themes make popups transparent, including the corners of a menu.
- **A popup that is not in the logical tree of a window** has no theme, and is opaque with a white background.
- **A window with a transparent background** and `WindowTransparencyLevel.Transparent` in its `TransparencyLevelHint` shows what is
  behind it in the same way.

### Modifier keys

- **A click in another window while Ctrl is held down:** the previously active window receives the key press. The clicked window
  receives the click, with Ctrl as modifier, and the key release.

### Mouse wheel

- **The window under the mouse pointer** receives the wheel events, also when it is not active. It does not become active.
- **Direction:** the x-coordinate of `PointerWheelEventArgs.Delta` is negative when the user scrolls to the right, and the
  y-coordinate is negative when the user scrolls down. One notch is 1, which scrolls a `ScrollViewer` by 50 pixels.
- **When Shift is held down,** the delta remains vertical, and has Shift as modifier. A `ScrollViewer` then scrolls horizontally.

## Known differences

- **When a window opens:** on Windows, the window is active before Avalonia raises its event `Opened`. On Testalonia, it becomes
  active after that event, because Avalonia's headless platform activates it later. For the same reason, a window that the
  application activates with `Activate()` becomes active when the UI thread executes its next operations, and not before `Activate()`
  returns.
- **While a window is hidden:** on Windows, `Window.WindowState` is the state that the application set last. On Testalonia, it is the
  state in which the window was hidden. No public or private API of Avalonia's headless platform can change that. Only code that reads
  the state of a hidden window is affected. The window is shown again in the correct state.
