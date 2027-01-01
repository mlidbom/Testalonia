namespace Testalonia;

///<summary>The options of an <see cref="IDesktop"/>.</summary>
public sealed record DesktopOptions
{
   ///<summary>The folder in which pictures are saved. The default is the folder <c>DesktopPictures</c> in <see cref="AppContext.BaseDirectory"/>.</summary>
   public string PicturesFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "DesktopPictures");
}
