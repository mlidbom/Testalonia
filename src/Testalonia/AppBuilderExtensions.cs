using Avalonia;
using Testalonia._private;

namespace Testalonia;

public static class AppBuilderExtensions
{
   ///<summary>
   /// Has the application show its windows on a desktop that exists only in memory: <see cref="IDesktop.Current"/>. For an application whose UI thread something else runs, such as<br/>
   /// Avalonia's <c>HeadlessUnitTestSession</c>. Use it instead of <c>UseHeadless</c>.
   ///</summary>
   ///<param name="builder">Without a rendering subsystem, such as Skia, nothing is drawn, which is faster, and there are no pictures. Configure Skia before this.</param>
   ///<param name="options">The defaults, when null.</param>
   public static AppBuilder UseTestalonia(this AppBuilder builder, DesktopOptions? options = null) => Desktop.Configure(builder, options ?? new DesktopOptions(), uiThread: null);
}
