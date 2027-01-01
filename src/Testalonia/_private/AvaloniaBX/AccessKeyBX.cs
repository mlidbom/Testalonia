namespace Testalonia._private.AvaloniaBX;

static class AccessKeyBX
{
   extension(string @this)
   {
      ///<summary>
      /// Returns the text as Avalonia displays it on a control with an access key, such as a button or a menu item: without the first single underscore, which marks the next character as the access key.<br/>
      /// A double underscore is displayed as one underscore.
      ///</summary>
      public string WithoutAccessKeyMarker()
      {
         var marker = FindMarker(@this);
         return (marker >= 0 ? @this.Remove(marker, 1) : @this).Replace("__", "_", StringComparison.Ordinal);
      }
   }

   static int FindMarker(string text)
   {
      for(var index = text.IndexOf('_', StringComparison.Ordinal); index >= 0 && index + 1 < text.Length; index = text.IndexOf('_', index + 2))
      {
         if(text[index + 1] != '_') return index;
         if(index + 2 >= text.Length) break;
      }

      return -1;
   }
}
