using System.Text;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Testalonia._private.AvaloniaBX.ControlsBX;

namespace Testalonia._private.Finding;

///<summary>A control that is shown, and what a person knows it by.</summary>
sealed class ShownControl<TControl> where TControl : Control
{
   readonly IReadOnlyList<string> _texts;
   readonly string _wholeText;
   readonly string? _name;

   ///<summary>Null for a control that shows words: those are what a person knows it by.</summary>
   readonly string? _toolTip;

   ///<param name="control">The control.</param>
   ///<param name="textBlocks">Those that it shows. What another <typeparamref name="TControl"/> in it shows isn't among them.</param>
   ShownControl(TControl control, IEnumerable<TextBlock> textBlocks)
   {
      Control = control;
      _texts = control is Window window ? [window.Title ?? ""] : [..textBlocks.Select(it => it.ShownText).Where(it => it.Length > 0)];
      _wholeText = string.Join(" ", _texts);
      _name = AutomationProperties.GetName(control);
      _toolTip = ShowsWords ? null : GetToolTipText(control);
   }

   public TControl Control { get; }

   ///<summary>The text that a person would call it by. Null when it has none.</summary>
   public string? Text => new[] { ShowsWords ? _wholeText : null, _toolTip, _name, _wholeText }.FirstOrDefault(it => !string.IsNullOrEmpty(it));

   ///<summary>Whether it shows more than symbols, such as an icon from a font.</summary>
   bool ShowsWords => _wholeText.EnumerateRunes().Any(Rune.IsLetterOrDigit);

   ///<summary>Those in <paramref name="topLevel"/>, which can be one itself.</summary>
   public static IEnumerable<ShownControl<TControl>> GetAll(TopLevel topLevel)
   {
      var shown = topLevel.GetSelfAndVisualDescendants().Where(it => it.IsEffectivelyVisible).ToList();
      var textBlocks = shown.OfType<TextBlock>().ToLookup(it => it.FindAncestorOfType<TControl>(includeSelf: true));
      return shown.OfType<TControl>().Select(it => new ShownControl<TControl>(it, textBlocks[it]));
   }

   public bool IsKnownBy(string text) => _texts.Contains(text) || new[] { _wholeText, _toolTip, _name }.Contains(text);

   static string? GetToolTipText(Control control) => ToolTip.GetTip(control) switch
   {
      string text   => text,
      Visual visual => string.Join(" ", visual.GetSelfAndVisualDescendants().OfType<TextBlock>().Select(it => it.ShownText)),
      _             => null
   };
}
