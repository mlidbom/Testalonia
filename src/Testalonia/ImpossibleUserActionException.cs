namespace Testalonia;

///<summary>A specification tried to do something that a person at the same desktop couldn't do. The message tells why not.</summary>
public sealed class ImpossibleUserActionException : InvalidOperationException
{
   internal ImpossibleUserActionException(string message) : base(message) {}
}
