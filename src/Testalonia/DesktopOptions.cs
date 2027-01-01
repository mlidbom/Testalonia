namespace Testalonia;

///<summary>The options of an <see cref="IDesktop"/>.</summary>
public sealed record DesktopOptions
{
   ///<summary>The folder in which screenshots are saved. The default is the folder <c>DesktopScreenshots</c> in <see cref="AppContext.BaseDirectory"/>.</summary>
   public string ScreenshotsFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "DesktopScreenshots");
}
