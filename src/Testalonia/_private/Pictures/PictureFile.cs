using Avalonia.Media.Imaging;

namespace Testalonia._private.Pictures;

static class PictureFile
{
   ///<summary>The characters that Windows does not allow in a file name. They are replaced on every operating system, so that a picture has the same file name on all of them.</summary>
   const string InvalidCharacters = "\\/:*?\"<>|";

   ///<summary>Writes a temporary file and then renames it, so that another process that reads the picture, or saves one with the same name, never accesses an incomplete file.</summary>
   ///<returns>The full path of the file.</returns>
   public static string Save(Bitmap picture, string folder, string name)
   {
      var file = Path.GetFullPath(Path.Combine(Directory.CreateDirectory(folder).FullName, GetFileName(name)));
      var unfinished = $"{file}.{Guid.NewGuid():N}.unfinished";
      picture.Save(unfinished, PngBitmapEncoderOptions.Default);
      File.Move(unfinished, file, overwrite: true);
      return file;
   }

   static string GetFileName(string name)
   {
      const int maxLength = 100;
      var valid = string.Concat(name.Select(it => char.IsControl(it) || InvalidCharacters.Contains(it, StringComparison.Ordinal) ? '-' : it));
      return $"{(valid.Length > maxLength ? valid[..maxLength] : valid)}.png";
   }
}
