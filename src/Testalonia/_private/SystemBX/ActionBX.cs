namespace Testalonia._private.SystemBX;

static class ActionBX
{
   extension(Action @this)
   {
      ///<summary>A function that executes the action and returns true, for a method that accepts only a <see cref="Func{TResult}"/>.</summary>
      public Func<bool> ToFunc() => () =>
      {
         @this();
         return true;
      };
   }
}
