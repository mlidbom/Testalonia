using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.SystemBX;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Finding;

///<summary>Finds a control on the screen as a person does, by its text.</summary>
sealed class ControlFinder(TopLevelStack topLevels)
{
   ///<param name="text">All of the text that the control is known by, or of one of its texts.</param>
   ///<param name="window">Where to look, and in the popups over it. Null for everywhere.</param>
   ///<exception cref="ImpossibleUserActionException">There isn't exactly one.</exception>
   public TControl Find<TControl>(string text, Window? window) where TControl : Control
   {
      ArgumentException.ThrowIfNullOrWhiteSpace(text);
      var shown = GetTopLevels(window).Reverse().SelectMany(ShownControl<TControl>.GetAll).ToList();
      var wanted = $"{typeof(TControl).Name} \"{text}\"";
      var place = window is null ? "" : $" in {window.Describe()}";
      return shown.Where(it => it.IsKnownBy(text)).ToList() switch
      {
         [var found] => found.Control,
         []          => throw new ImpossibleUserActionException($"No {wanted} is shown{place}. {DescribeOthers(shown)}"),
         var several => throw new ImpossibleUserActionException($"The {wanted} is shown {several.Count} times{place}. Find the right one with Avalonia's own methods, such as GetVisualDescendants{(window is null ? ", or look only in the window that it's in" : "")}.")
      };
   }

   IEnumerable<TopLevel> GetTopLevels(Window? window)
   {
      if(window is null) return topLevels.FromBack;
      if(!topLevels.FromBack.Contains(window)) throw new ImpossibleUserActionException($"Nothing can be found in {window.Describe()}: it isn't on the screen, because it's closed, hidden or minimized.");
      return topLevels.GetWithPopups(window);
   }

   static string DescribeOthers<TControl>(IReadOnlyCollection<ShownControl<TControl>> shown) where TControl : Control
   {
      if(shown.Count == 0) return $"No other {typeof(TControl).Name} is shown either.";
      const int maxTexts = 50;
      var texts = shown.Select(it => it.Text).OfType<string>().Select(it => $"\"{it.Shorten()}\"").ToList();
      var withoutText = shown.Count - texts.Count;
      List<string> described = [..texts.Take(maxTexts)];
      if(texts.Count > maxTexts) described.Add($"{texts.Count - maxTexts} more");
      if(withoutText > 0) described.Add($"{withoutText} without a text");
      return $"These are: {string.Join(", ", described)}.";
   }
}
