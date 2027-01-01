namespace Testalonia._private.Input;

///<summary>Ensures that a key or a mouse button that a call has pressed is released when the call returns, as a user releases it also when the application fails.</summary>
static class GuaranteedRelease
{
   ///<summary>
   /// Executes <paramref name="press"/>, which can include what the user does while holding the key or button down, and then <paramref name="release"/>, also when <paramref name="press"/> throws an exception.<br/>
   /// The release executes handlers of the application, which can throw an exception too. A finally block would then lose the first exception.
   ///</summary>
   ///<exception cref="AggregateException">Both threw an exception. Contains the two in the order in which they were thrown.</exception>
   public static void Run(Action press, Action release)
   {
      try
      {
         press();
      }
      catch(Exception pressException)
      {
         try
         {
            release();
         }
         catch(Exception releaseException)
         {
            throw new AggregateException("An exception was thrown while a key or mouse button was held down, and another one when it was released.", pressException, releaseException);
         }

         throw;
      }

      release();
   }
}
