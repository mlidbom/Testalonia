using Avalonia.Controls;

namespace Testalonia._private.AvaloniaInternals;

///<summary>A member that Avalonia hides from other assemblies, and that the version in use doesn't have.</summary>
static class MissingMember
{
   ///<param name="member">Such as "the type Avalonia.AvaloniaLocator".</param>
   public static NotSupportedException CreateException(string member) =>
      new($"This version of Testalonia doesn't work with Avalonia {typeof(Window).Assembly.GetName().Version}: {member} is missing. Look for a newer version of Testalonia.");
}
