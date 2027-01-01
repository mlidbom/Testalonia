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

### The edge of the screen

- **The mouse pointer stops at the edge,** also while a button is held down: the last position is one pixel inside the screen.
- **The user drags the lower right corner of a window:** the corner stops at the edge of the screen, because the mouse pointer does.
- **When the user resizes a window that is partly above the screen,** Windows also moves it down, so that its title bar is at the upper
  edge. The position changes before the size.
- **The user cannot resize a maximized or full-screen window.** An attempt has no effect.
- **Windows limits the size of a window,** including its frame, to that of the screen plus 20 pixels in each direction. That is noticeable
  when a part of the window is to the left of the screen or above it. On a screen of 1024 x 768 pixels, the client area became 1028
  pixels wide and 749 pixels high.

### Dialogs

- **A window that a modal dialog blocks** receives no mouse input, and its title bar buttons have no effect. But the application can
  activate it, and so can the user with the taskbar.

### Menus, drop-down lists and tooltips

- **They do not become the active window.** The focused control in them receives the keyboard input.
- **An open menu closes** when another window becomes active, and when the user clicks outside the menu. In another window, that click
  also activates the window and clicks the control under the mouse pointer. In the same window, the effect of the click depends on the
  popup: see the next section.

### Input outside a popup that closes on a click outside it

This applies to every popup with `Popup.IsLightDismissEnabled`, such as menus, drop-down lists and flyouts. Avalonia covers the rest of
the window with a transparent overlay while such a popup is open.

- **A click in the same window** closes the popup. It has no other effect, unless the popup passes the press on to the control under the
  mouse pointer: a `ContextMenu` always does, and other popups do when `Popup.OverlayDismissEventPassThrough` is true. The default of a
  `MenuFlyout` is false.
- **When the popup passes the press on,** the control receives the press before the popup closes, and then the moves and the release. A
  click, a right-click, a double-click and a drag therefore have their normal effect.
- **Mouse moves and the mouse wheel** do not reach the controls outside the popup, also when the popup passes the press on.
- **When several popups are open over the window,** one that passes the press on is sufficient. The popups are notified of the press in
  the order in which they were opened, up to and including the first one that passes it on. These close, and the popups that were opened
  later stay open.
- **A menu that was opened from a control in a popup** closes together with that popup. A click in the popup, outside the menu, closes
  only the menu.
- **`Popup.OverlayInputPassThroughElement`:** the controls in that element receive all mouse input as if no popup were open, and a click on
  them does not close the popup. The element itself does not: a click on its background closes the popup. When several popups are
  open, only the element of the popup that was opened last counts.

### Transparency

- **The transparent parts of a popup** show what is behind them: its window, and beside it the other windows. Partly transparent parts
  are blended with what is behind them. Avalonia's Fluent theme makes the background of every popup transparent.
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
- **When a popup closes during a press:** Windows sends an additional mouse move to the control that received the press, without a change of
  position, if the popup has its own window. Testalonia does not. An application that starts a drag on any move while the button is held
  down would therefore start it on Windows, and not on Testalonia.
- **A window that the application makes larger than the screen:** on Windows, the limit above also applies to the application. A window
  that set its size to 2024 x 1768 on a screen of 1024 x 768 pixels got a client area of 1028 x 749. On Testalonia, the application can
  give its windows any size. Recorded on 2027-01-01 for a window that can be resized. No scenario contains it, because the results differ.
- **When the user drags the lower border of a window to the lower edge of the screen,** Windows snaps the window: it moves to the upper
  edge and becomes as high as the working area. `IWindowFrame.ResizeTo` does not do that. It corresponds to a user who stops before the
  edge.
- **While a window is hidden:** on Windows, `Window.WindowState` is the state that the application set last. On Testalonia, it is the
  state in which the window was hidden. No public or private API of Avalonia's headless platform can change that. Only code that reads
  the state of a hidden window is affected. The window is shown again in the correct state.
