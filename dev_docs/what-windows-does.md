# What Windows does, and how we know

Testalonia does with windows, menus and tooltips what Windows does. What that is, we record, and don't guess.

- **`test/Testalonia.DesktopScenarios`** contains the scenarios, such as closing the active window. They use only Avalonia,
  and an `IPerson` who clicks and types.
- **`test/Testalonia.DesktopScenarios.Recorder`** plays them on real windows, with the real mouse and keyboard, and writes
  what the windows did to `test/Testalonia.DesktopScenarios/RecordedOnWindows`.
- **`When_a_scenario_is_played_that_was_recorded_on_Windows`** plays the same scenarios on Testalonia, and compares.

## To record again

Do it after a change to a scenario, and when a new version of Avalonia comes. The recorder takes over the desktop, so it runs
only on GitHub's machines:

1. Push. The workflow `record-scenarios.yml` starts by itself when a scenario has changed. For another version of Avalonia,
   start it by hand, and enter the version.
2. Replace the folder `RecordedOnWindows` with the artifact of that name: `gh run download <run> -n RecordedOnWindows`.
3. Look at what changed with `git diff`, and run the specifications.

**A hidden desktop won't do.** Windows behaves differently on one: no other window becomes active when the active one closes
or hides, minimized windows go to another place, and the mouse and the keyboard can't be used.

## What we learned

- **The active window closes:** its owner becomes active. If it has none, the next window in front does.
- **The active window is hidden or minimized:** the next window in front becomes active, not the owner. If there is none, no
  window is active.
- **The old window is deactivated** before the new one is activated.
- **An owned window is always in front of its owner,** also when it isn't activated, and when only the owner is topmost.
- **A window that is shown is in front of all others,** also when it isn't activated because `ShowActivated` is false.
- **Switching to an owned window brings its owner along,** in front of other windows. Showing an owned window doesn't.
- **Minimized windows** are at (-32000, -32000) and keep their size. A maximized one is maximized again when it's restored,
  also when the application sets its state to normal.
- **A hidden window that is shown again** has the state that the application has set last, before or after it was hidden. What
  the person did to its state in between doesn't count: one that only the person has maximized is in its normal state then.
- **A hidden window that the application resizes** has the new size in its normal state. One that it moves is there, but only if
  it was in its normal state when it was hidden.
- **A snapped window** is in its normal state. It's snapped again when it's restored after it was minimized. But after it was
  maximized, or hidden and shown again, it's back where it was before it was snapped.
- **When the person changes the state of a window,** its position and size change before `WindowState`. When the application
  does, they change after it. Nothing that the application has posted runs in between.
- **A window that a dialog blocks** gets nothing from the mouse, and neither do its title bar buttons. But the application can
  activate it, and so can the person from the taskbar.
- **Menus, lists and tooltips** don't become the active window. The keys go to what has the focus in them.
- **A click in another window while Ctrl is held down:** the window that was active is told that the key is pressed. The clicked
  window is told of the click, with Ctrl, and that the key is released.
- **An open menu closes** when another window becomes active, and when the person clicks beside it. That click does nothing
  else.

## The known differences

- **As a window opens:** on Windows, it's active before Avalonia raises its event `Opened`. On Testalonia, it becomes active
  soon after it, because Avalonia's headless platform does it in that order. For the same reason, a window that the application
  activates with `Activate()` becomes active when the UI thread does its next work, and not before `Activate()` returns.
- **While a window is hidden:** on Windows, `Window.WindowState` is the state that the application has set last. On Testalonia,
  it's the state that the window was hidden in. No public or hidden member of Avalonia's headless platform changes that. It
  makes a difference only for code that reads the state of a hidden window. The window is shown again in the right state.
