namespace Testalonia;

///<summary>Thrown when a user action is not possible in the current state of the desktop. The message states the reason.</summary>
public sealed class ImpossibleUserActionException : InvalidOperationException
{
   internal ImpossibleUserActionException(string message) : base(message) {}
}
