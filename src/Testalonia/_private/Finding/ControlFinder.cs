using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Finding;

sealed class ControlFinder(TopLevelStack topLevels)
{
   public TControl Find<TControl>(string text, Window? window) where TControl : Control
   {
      ArgumentException.ThrowIfNullOrWhiteSpace(text);
      var shown = new ShownControls<TControl>(GetTopLevels(window).Reverse());
      var wanted = $"{typeof(TControl).Name} \"{text}\"";
      var place = window is null ? "" : $" in {window.Describe()}";
      return shown.GetKnownBy(text) switch
      {
         [var found] => found,
         []          => throw new ImpossibleUserActionException($"No {wanted} is shown{place}. Other {typeof(TControl).Name} controls shown{place}: {(shown.IsEmpty ? "none" : shown.DescribeTexts())}."),
         var several => throw new ImpossibleUserActionException($"{several.Count} controls match {wanted}{place}. To find one of them, {(window is null ? "specify the window that contains it, or " : "")}search with the methods of Avalonia, such as GetVisualDescendants.")
      };
   }

   IEnumerable<TopLevel> GetTopLevels(Window? window)
   {
      if(window is null) return topLevels.FromBack;
      if(!topLevels.FromBack.Contains(window)) throw new ImpossibleUserActionException($"Controls cannot be found in {window.Describe()}: the window is not shown, or it or its owner is minimized.");
      return topLevels.GetWithPopups(window);
   }
}
