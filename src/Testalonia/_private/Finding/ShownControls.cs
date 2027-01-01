using Avalonia.Controls;
using Avalonia.VisualTree;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Finding;

///<summary>The controls of type <typeparamref name="TControl"/> that are shown in a set of windows and popups.</summary>
sealed class ShownControls<TControl>(IEnumerable<TopLevel> topLevels) where TControl : Control
{
   readonly IReadOnlyList<ShownControl<TControl>> _controls = [..topLevels.SelectMany(GetAll)];

   public bool IsEmpty => _controls.Count == 0;

   public IReadOnlyList<TControl> GetKnownBy(string text) => [.._controls.Where(it => it.IsKnownBy(text)).Select(it => it.Control)];

   ///<summary>Lists the texts that identify the controls, for an exception message. Lists only the first 50, followed by the number of the others.</summary>
   public string DescribeTexts()
   {
      return string.Join(", ", Describe());

      IEnumerable<string> Describe()
      {
         const int maxTexts = 50;
         var texts = _controls.Select(it => it.Text).OfType<string>().ToList();
         foreach(var text in texts.Take(maxTexts)) yield return $"\"{text.Shorten()}\"";
         if(texts.Count > maxTexts) yield return $"{texts.Count - maxTexts} more";
         if(texts.Count < _controls.Count) yield return $"{_controls.Count - texts.Count} without text";
      }
   }

   ///<summary>Includes <paramref name="topLevel"/> itself, if it is a <typeparamref name="TControl"/>.</summary>
   static IEnumerable<ShownControl<TControl>> GetAll(TopLevel topLevel)
   {
      var shown = topLevel.GetSelfAndVisualDescendants().Where(it => it.IsEffectivelyVisible).ToList();
      var textBlocks = shown.OfType<TextBlock>().ToLookup(it => it.FindAncestorOfType<TControl>(includeSelf: true));
      return shown.OfType<TControl>().Select(it => new ShownControl<TControl>(it, textBlocks[it]));
   }
}
