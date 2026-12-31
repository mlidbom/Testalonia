# Changelog

All notable changes to the package Testalonia. The format is that of [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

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
