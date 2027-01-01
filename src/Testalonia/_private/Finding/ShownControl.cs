using System.Text;
using Avalonia.Automation;
using Avalonia.Controls;
using Testalonia._private.AvaloniaBX.ControlsBX;

namespace Testalonia._private.Finding;

///<summary>A control that is shown, with the texts that identify it.</summary>
sealed class ShownControl<TControl> where TControl : Control
{
   readonly IReadOnlyList<string> _texts;
   readonly string _wholeText;
   readonly string? _automationName;

   ///<summary>Null when <see cref="HasLettersOrDigits"/> is true. Then the displayed text identifies the control, and the tooltip does not.</summary>
   readonly string? _toolTip;

   ///<param name="control">The control.</param>
   ///<param name="textBlocks">The text blocks that the control displays, except those in a nested <typeparamref name="TControl"/>.</param>
   public ShownControl(TControl control, IEnumerable<TextBlock> textBlocks)
   {
      Control = control;
      _texts = control is Window window ? [window.Title ?? ""] : [..textBlocks.Select(it => it.DisplayedText).Where(it => it.Length > 0)];
      _wholeText = string.Join(" ", _texts);
      _automationName = AutomationProperties.GetName(control);
      _toolTip = HasLettersOrDigits ? null : control.ToolTipText;
   }

   public TControl Control { get; }

   //refactor: VisualDescriber.GetText uses other rules to select the text that identifies a control. For a button that displays "×" and has the tooltip "Close", it selects "×", and this property "Close".
   ///<summary>The text that identifies the control in an exception message. Null when it has none.</summary>
   public string? Text => new[] { HasLettersOrDigits ? _wholeText : null, _toolTip, _automationName, _wholeText }.FirstOrDefault(it => !string.IsNullOrEmpty(it));

   ///<summary>Whether the control displays letters or digits, and not only symbols, such as an icon from a font.</summary>
   bool HasLettersOrDigits => _wholeText.EnumerateRunes().Any(Rune.IsLetterOrDigit);

   public bool IsMatch(string text) => _texts.Contains(text) || new[] { _wholeText, _toolTip, _automationName }.Contains(text);
}
