namespace Testalonia._private.SystemBX;

static class StringBX
{
   extension(string @this)
   {
      ///<summary>With its first character in upper case, as at the start of a sentence.</summary>
      public string Capitalize() => $"{char.ToUpperInvariant(@this[0])}{@this[1..]}";

      ///<summary>Its beginning, when it's too long for a message.</summary>
      public string Shorten()
      {
         const int maxLength = 60;
         return @this.Length > maxLength ? $"{@this[..maxLength]}…" : @this;
      }
   }
}
