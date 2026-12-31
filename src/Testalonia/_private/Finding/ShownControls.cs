using Avalonia.Controls;
using Avalonia.VisualTree;
using Testalonia._private.SystemBX;

namespace Testalonia._private.Finding;

///<summary>All controls of one type that are shown in some windows and popups.</summary>
sealed class ShownControls<TControl>(IEnumerable<TopLevel> topLevels) where TControl : Control
{
   readonly IReadOnlyList<ShownControl<TControl>> _controls = [..topLevels.SelectMany(GetAll)];

   public bool IsEmpty => _controls.Count == 0;

   public IReadOnlyList<TControl> GetKnownBy(string text) => [.._controls.Where(it => it.IsKnownBy(text)).Select(it => it.Control)];

   ///<summary>The texts that a person would call them by, for a message. When there are very many, only the first of them, and how many more there are.</summary>
   public string DescribeTexts()
   {
      return string.Join(", ", Describe());

      IEnumerable<string> Describe()
      {
         const int maxTexts = 50;
         var texts = _controls.Select(it => it.Text).OfType<string>().ToList();
         foreach(var text in texts.Take(maxTexts)) yield return $"\"{text.Shorten()}\"";
         if(texts.Count > maxTexts) yield return $"{texts.Count - maxTexts} more";
         if(texts.Count < _controls.Count) yield return $"{_controls.Count - texts.Count} without a text";
      }
   }

   ///<summary>Those in <paramref name="topLevel"/>, which can be one itself.</summary>
   static IEnumerable<ShownControl<TControl>> GetAll(TopLevel topLevel)
   {
      var shown = topLevel.GetSelfAndVisualDescendants().Where(it => it.IsEffectivelyVisible).ToList();
      var textBlocks = shown.OfType<TextBlock>().ToLookup(it => it.FindAncestorOfType<TControl>(includeSelf: true));
      return shown.OfType<TControl>().Select(it => new ShownControl<TControl>(it, textBlocks[it]));
   }
}
