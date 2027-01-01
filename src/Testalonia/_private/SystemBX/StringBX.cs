namespace Testalonia._private.SystemBX;

static class StringBX
{
   extension(string @this)
   {
      public string Capitalize() => $"{char.ToUpperInvariant(@this[0])}{@this[1..]}";

      ///<summary>Truncates a text that is too long for an exception message.</summary>
      public string Truncate()
      {
         const int maxLength = 60;
         return @this.Length > maxLength ? $"{@this[..maxLength]}…" : @this;
      }
   }
}
