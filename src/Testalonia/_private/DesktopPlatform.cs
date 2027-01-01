using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Testalonia._private.Rendering;
using Testalonia._private.Threading;

namespace Testalonia._private;

///<summary>Configures Avalonia to show the windows of an application on a <see cref="Desktop"/>, and forwards the events of the windows and popups to the desktop.</summary>
static class DesktopPlatform
{
   static Desktop? _current;
   static bool _isForwardingEvents;

   public static Desktop Current => _current ?? throw new InvalidOperationException($"No desktop has been created in this process. Start the application with {nameof(IDesktop)}.{nameof(IDesktop.Start)}, or call {nameof(AppBuilderExtensions.UseTestalonia)} on its {nameof(AppBuilder)}.");

   ///<param name="builder">The builder of the application.</param>
   ///<param name="options">The options of the desktop.</param>
   ///<param name="unhandledExceptions">Stores the unhandled exceptions of the application, when <see cref="DesktopThread"/> runs the UI thread. Null when other code runs it.</param>
   public static AppBuilder Configure(AppBuilder builder, DesktopOptions options, UnhandledExceptionQueue? unhandledExceptions)
   {
      var hasRenderingSubsystem = builder.RenderingSubsystemInitializer is not null;
      return builder.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = !hasRenderingSubsystem, OverlayPopups = false, UseSharedMouseDevice = true })
                    .AfterPlatformServicesSetup(_ =>
                     {
                        ForwardEventsOnce();
                        var rendering = new WindowRendering(isSuspendedByDefault: unhandledExceptions is not null); // Between two calls to the desktop, DesktopThread runs only the application. Code that runs the UI thread itself, such as in a HeadlessUnitTestSession, can read the image of a window then.
                        _current = new Desktop(new UiThread(Dispatcher.UIThread, unhandledExceptions, rendering), rendering, options, hasRenderingSubsystem);
                     })
                    .AfterSetup(_ =>
                     {
                        if(options.SkipAnimationsBeforeScreenshots) _current!.InstallSkippableClock(); // Application.RegisterServices, which Avalonia calls later than AfterPlatformServicesSetup, registers the clock.
                     });
   }

   ///<summary>Registers class handlers, which remain registered until the process exits. They receive the events of every application that the process runs, and forward them to the desktop of the current one.</summary>
   static void ForwardEventsOnce()
   {
      if(_isForwardingEvents) return;
      _isForwardingEvents = true;
      TopLevel.ClientSizeProperty.Changed.AddClassHandler<TopLevel>((topLevel, _) => // The constructor of TopLevel sets ClientSize, before the application can read the size of the screen, and before the first frame.
      {
         _current?.Screen.ApplyTo(topLevel);
         _current?.Rendering.ApplyTo(topLevel);
      });
      Window.WindowOpenedEvent.AddClassHandler<Window>((window, _) => _current?.WindowManager.OnShowing(window));
      Window.WindowClosedEvent.AddClassHandler<Window>((window, _) => _current?.WindowManager.OnClosed(window));
      Popup.IsOpenProperty.Changed.AddClassHandler<Popup, bool>((popup, change) =>
      {
         if(change.NewValue.Value) _current?.Popups.OnOpened(popup);
         else _current?.Popups.OnClosed(popup);
      });
      InputElement.KeyDownEvent.AddClassHandler<InputElement>((_, keyDown) => _current?.KeyboardInput.OnKeyDown(keyDown), RoutingStrategies.Tunnel, handledEventsToo: true);
   }
}
