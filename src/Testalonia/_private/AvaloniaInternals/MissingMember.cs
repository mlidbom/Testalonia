using Avalonia.Controls;

namespace Testalonia._private.AvaloniaInternals;

///<summary>Creates the exception for a private API of Avalonia or .NET that the current version does not have.</summary>
static class MissingMember
{
   ///<param name="member">The missing member, such as "the type Avalonia.AvaloniaLocator".</param>
   public static NotSupportedException CreateException(string member) =>
      new($"This version of Testalonia is not compatible with Avalonia {typeof(Window).Assembly.GetName().Version}: {member} is missing. Upgrade Testalonia or downgrade Avalonia.");

   ///<param name="member">The missing member, such as "the field Stopwatch._elapsed".</param>
   public static NotSupportedException CreateDotNetException(string member) =>
      new($"{nameof(DesktopOptions)}.{nameof(DesktopOptions.SkipAnimationsBeforeScreenshots)} is not compatible with .NET {Environment.Version}: {member} is missing. Upgrade Testalonia, or don't set the option.");
}
