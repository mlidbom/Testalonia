using Avalonia.Controls;

namespace Testalonia._private.AvaloniaInternals;

///<summary>Creates the exception for a private API of Avalonia that the current version of Avalonia does not have.</summary>
static class MissingMember
{
   ///<param name="member">The missing member, such as "the type Avalonia.AvaloniaLocator".</param>
   public static NotSupportedException CreateException(string member) =>
      new($"This version of Testalonia is not compatible with Avalonia {typeof(Window).Assembly.GetName().Version}: {member} is missing. Upgrade Testalonia or downgrade Avalonia.");
}
