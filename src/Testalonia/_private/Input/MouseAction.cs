namespace Testalonia._private.Input;

///<summary>A user action on a control with the mouse.</summary>
///<param name="Participle">The participle in the message "… cannot be clicked".</param>
///<param name="RequiresEnabledControl">Whether the action is impossible on a disabled control.</param>
sealed record MouseAction(string Participle, bool RequiresEnabledControl)
{
   public static readonly MouseAction Click = new("clicked", RequiresEnabledControl: true);
   public static readonly MouseAction DoubleClick = new("double-clicked", RequiresEnabledControl: true);
   public static readonly MouseAction Drag = new("dragged", RequiresEnabledControl: true);
   public static readonly MouseAction Move = new("reached with the mouse pointer", RequiresEnabledControl: false);
   public static readonly MouseAction Scroll = new("scrolled", RequiresEnabledControl: false);
}
