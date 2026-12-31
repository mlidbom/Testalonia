namespace Testalonia.Specifications.UnhandledExceptions;

///<summary>A specification of what comes of an exception that the application throws on the UI thread, with nobody there to catch it.</summary>
public abstract class UnhandledExceptionSpecification : DesktopSpecification
{
   ///<summary>Returns no task, as an event handler of an application, so that what it throws has nobody to go to.</summary>
   protected static async void LoadInVain()
   {
      await Task.Delay(50);
      throw new NotSupportedException("from the application");
   }
}
