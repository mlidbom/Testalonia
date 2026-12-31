namespace Testalonia;

///<summary>How an <see cref="IDesktop"/> is set up.</summary>
public sealed record DesktopOptions
{
   ///<summary>Where pictures are saved. By default, the folder <c>DesktopPictures</c> beside the program.</summary>
   public string PicturesFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "DesktopPictures");

   ///<summary>How often the application draws while it runs, and so how smooth its animations are. Fewer frames take less of the processor's time.</summary>
   public int FramesPerSecond { get; init; } = 60;
}
