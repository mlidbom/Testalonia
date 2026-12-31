namespace Testalonia._private.Input;

///<summary>What a person wants to do to a control with the mouse.</summary>
///<param name="Participle">What is done to the control, for the message "… can't be clicked".</param>
///<param name="NeedsEnabledControl">Whether a person can't do it to a disabled control.</param>
sealed record MouseAction(string Participle, bool NeedsEnabledControl)
{
   public static readonly MouseAction Click = new("clicked", NeedsEnabledControl: true);
   public static readonly MouseAction DoubleClick = new("double-clicked", NeedsEnabledControl: true);
   public static readonly MouseAction Drag = new("dragged", NeedsEnabledControl: true);
   public static readonly MouseAction Point = new("pointed at", NeedsEnabledControl: false);
   public static readonly MouseAction Scroll = new("scrolled", NeedsEnabledControl: false);
}
