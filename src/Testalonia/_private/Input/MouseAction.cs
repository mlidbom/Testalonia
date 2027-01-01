namespace Testalonia._private.Input;

///<summary>A user action on a control with the mouse.</summary>
///<param name="Participle">The participle in the message "… cannot be clicked".</param>
///<param name="NeedsEnabledControl">Whether the action is impossible on a disabled control.</param>
sealed record MouseAction(string Participle, bool NeedsEnabledControl)
{
   public static readonly MouseAction Click = new("clicked", NeedsEnabledControl: true);
   public static readonly MouseAction DoubleClick = new("double-clicked", NeedsEnabledControl: true);
   public static readonly MouseAction Drag = new("dragged", NeedsEnabledControl: true);
   public static readonly MouseAction Point = new("reached with the mouse pointer", NeedsEnabledControl: false);
   public static readonly MouseAction Scroll = new("scrolled", NeedsEnabledControl: false);
}
