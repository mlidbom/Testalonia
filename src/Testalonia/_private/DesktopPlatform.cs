using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Testalonia._private.Threading;

namespace Testalonia._private;

///<summary>Has Avalonia show the windows of an application on a <see cref="Desktop"/>, and tells the desktop what happens to them.</summary>
static class DesktopPlatform
{
   static Desktop? _current;
   static bool _isForwardingEvents;

   ///<summary>The desktop of the application that runs.</summary>
   public static Desktop Current => _current ?? throw new InvalidOperationException($"No application runs on a desktop of Testalonia. Start one with {nameof(IDesktop)}.{nameof(IDesktop.Start)}, or call {nameof(AppBuilderExtensions.UseTestalonia)} where the application is configured.");

   ///<param name="builder">Configures the application.</param>
   ///<param name="options">The options.</param>
   ///<param name="collectFailures">Begins to collect what the application throws on the UI thread, when that is run by <see cref="DesktopThread"/>. Null when something else runs it.</param>
   public static AppBuilder Configure(AppBuilder builder, DesktopOptions options, Func<ApplicationFailures>? collectFailures)
   {
      var draws = builder.RenderingSubsystemInitializer is not null;
      return builder.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = !draws, OverlayPopups = false, UseSharedMouseDevice = true, Fps = options.FramesPerSecond })
                    .AfterPlatformServicesSetup(_ =>
                     {
                        ForwardEventsOnce();
                        _current = new Desktop(new UiThread(Dispatcher.UIThread, collectFailures?.Invoke()), options.PicturesFolder, draws);
                     });
   }

   ///<summary>Avalonia raises these events for the windows and popups of every application that the process runs. They go to the desktop of the one that runs then.</summary>
   static void ForwardEventsOnce()
   {
      if(_isForwardingEvents) return;
      _isForwardingEvents = true;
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
