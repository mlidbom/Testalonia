using Avalonia.Media.Imaging;

namespace Testalonia._private.Pictures;

static class PictureFile
{
   ///<summary>What Windows doesn't allow in the name of a file. Not used on any other system either, so that a picture has the same name everywhere.</summary>
   const string InvalidCharacters = "\\/:*?\"<>|";

   ///<summary>Replaces an earlier picture with the same name as a whole, so that a program that shows it, or another process that saves it too, never gets half a file.</summary>
   ///<returns>The full path.</returns>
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
