namespace Testalonia._private.AvaloniaBX;

static class AccessKeyBX
{
   extension(string @this)
   {
      ///<summary>
      /// As Avalonia shows the text on a control that has an access key, such as a button or a menu item: without the first underscore, which marks the character after it as the access key.<br/>
      /// Two underscores in a row are shown as one.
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
