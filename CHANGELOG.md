# Changelog

All notable changes to the package Testalonia. The format is that of [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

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
