using Avalonia.Media.Imaging;

namespace Testalonia._private.Screenshots;

static class ScreenshotFile
{
   ///<summary>The characters that Windows does not allow in a file name. They are replaced on every operating system, so that a screenshot has the same file name on all of them.</summary>
   const string InvalidCharacters = "\\/:*?\"<>|";

   ///<summary>Writes a temporary file and then renames it, so that another process that reads the screenshot, or saves one with the same name, never accesses an incomplete file.</summary>
   ///<returns>The full path of the file.</returns>
   public static string Save(Bitmap screenshot, string folder, string name)
   {
      var file = Path.GetFullPath(Path.Combine(Directory.CreateDirectory(folder).FullName, GetFileName(name)));
      var temporaryFile = $"{file}.{Guid.NewGuid():N}.unfinished";
      screenshot.Save(temporaryFile, PngBitmapEncoderOptions.Default);
      File.Move(temporaryFile, file, overwrite: true);
      return file;
   }

   static string GetFileName(string name)
   {
      const int maxLength = 100;
      var validName = string.Concat(name.Select(it => char.IsControl(it) || InvalidCharacters.Contains(it, StringComparison.Ordinal) ? '-' : it));
      return $"{(validName.Length > maxLength ? validName[..maxLength] : validName)}.png";
   }
}
