using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Input;

///<summary>A user action on a control with the mouse.</summary>
///<param name="Participle">The participle in the message "… cannot be clicked".</param>
///<param name="IsPress">Whether the action begins with the press of a mouse button.</param>
sealed record MouseAction(string Participle, bool IsPress)
{
   public static readonly MouseAction Click = new("clicked", IsPress: true);
   public static readonly MouseAction DoubleClick = new("double-clicked", IsPress: true);
   public static readonly MouseAction Drag = new("dragged", IsPress: true);
   public static readonly MouseAction Move = new("reached with the mouse pointer", IsPress: false);
   public static readonly MouseAction Scroll = new("scrolled", IsPress: false);
   public static readonly MouseAction ScrollIntoView = new("scrolled into view", IsPress: false);

   ///<summary>Whether the action is impossible on a disabled control.</summary>
   public bool RequiresEnabledControl => IsPress;

   public ImpossibleUserActionException CreateImpossibleException(Control control, string reason) => new($"{control.Describe().Capitalize()} cannot be {Participle}: {reason}");
}
