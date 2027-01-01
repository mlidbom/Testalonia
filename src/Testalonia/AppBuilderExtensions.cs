using Avalonia;
using Avalonia.Headless;
using Testalonia._private;

namespace Testalonia;

///<summary>Extension methods that configure an application to use an <see cref="IDesktop"/>.</summary>
public static class AppBuilderExtensions
{
   ///<summary>
   /// Configures the application to show its windows on an in-memory desktop, which <see cref="IDesktop.Current"/> returns.<br/>
   /// Use it instead of <see cref="AvaloniaHeadlessPlatformExtensions.UseHeadless"/> when code other than Testalonia runs the UI thread, such as Avalonia's <see cref="HeadlessUnitTestSession"/>.
   ///</summary>
   ///<param name="builder">
   /// The builder of the application. Configure the rendering subsystem, such as Skia, before this call.<br/>
   /// Without a rendering subsystem, nothing is rendered, and no screenshots can be captured.
   ///</param>
   ///<param name="options">The options of the desktop. The default options when null.</param>
   ///<returns>The builder, for further configuration.</returns>
   public static AppBuilder UseTestalonia(this AppBuilder builder, DesktopOptions? options = null) => DesktopPlatform.Configure(builder, options ?? new DesktopOptions(), unhandledExceptions: null);
}
