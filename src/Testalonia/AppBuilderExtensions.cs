using Avalonia;
using Avalonia.Headless;
using Testalonia._private;

namespace Testalonia;

///<summary>Configures an application for an <see cref="IDesktop"/>.</summary>
public static class AppBuilderExtensions
{
   ///<summary>
   /// Has the application show its windows on a desktop that exists only in memory: <see cref="IDesktop.Current"/>. For an application whose UI thread something else runs, such as<br/>
   /// Avalonia's <see cref="HeadlessUnitTestSession"/>. Use it instead of <see cref="AvaloniaHeadlessPlatformExtensions.UseHeadless"/>.
   ///</summary>
   ///<param name="builder">Without a rendering subsystem, such as Skia, nothing is drawn, and there are no pictures. Configure Skia before this.</param>
   ///<param name="options">The defaults, when null.</param>
   public static AppBuilder UseTestalonia(this AppBuilder builder, DesktopOptions? options = null) => DesktopPlatform.Configure(builder, options ?? new DesktopOptions(), collectFailures: null);
}
