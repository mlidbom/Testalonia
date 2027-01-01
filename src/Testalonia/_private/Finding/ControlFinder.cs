using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
using Testalonia._private.TopLevels;

namespace Testalonia._private.Finding;

sealed class ControlFinder(TopLevelStack topLevels)
{
   public TControl Find<TControl>(string text, Window? window) where TControl : Control
   {
      ArgumentException.ThrowIfNullOrWhiteSpace(text);
      var shownControls = new ShownControls<TControl>(GetTopLevels(window).Reverse());
      var controlDescription = $"{typeof(TControl).Name} \"{text}\"";
      var scopeDescription = window is null ? "" : $" in {window.Describe()}";
      return shownControls.FindMatches(text) switch
      {
         [var control] => control,
         []            => throw new ImpossibleUserActionException($"No {controlDescription} is shown{scopeDescription}. Other {typeof(TControl).Name} controls shown{scopeDescription}: {(shownControls.IsEmpty ? "none" : shownControls.DescribeTexts())}."),
         var controls  => throw new ImpossibleUserActionException($"{controls.Count} controls match {controlDescription}{scopeDescription}. To find one of them, {(window is null ? "specify the window that contains it, or " : "")}search with the methods of Avalonia, such as GetVisualDescendants.")
      };
   }

   IEnumerable<TopLevel> GetTopLevels(Window? window)
   {
      if(window is null) return topLevels.TopLevelsBackToFront;
      if(!topLevels.TopLevelsBackToFront.Contains(window)) throw new ImpossibleUserActionException($"Controls cannot be found in {window.Describe()}: the window is not shown, or it or its owner is minimized.");
      return topLevels.GetWindowAndPopups(window);
   }
}
