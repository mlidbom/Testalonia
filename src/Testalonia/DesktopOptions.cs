namespace Testalonia;

///<summary>How an <see cref="IDesktop"/> is set up.</summary>
public sealed record DesktopOptions
{
   ///<summary>Where pictures are saved. By default, the folder <c>DesktopPictures</c> beside the program.</summary>
   public string PicturesFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "DesktopPictures");
}
