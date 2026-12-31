using Avalonia.Controls;
using Testalonia._private.AvaloniaBX;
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
      var shown = new ShownControls<TControl>(GetTopLevels(window).Reverse());
      var wanted = $"{typeof(TControl).Name} \"{text}\"";
      var place = window is null ? "" : $" in {window.Describe()}";
      return shown.GetKnownBy(text) switch
      {
         [var found] => found,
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

   static string DescribeOthers<TControl>(ShownControls<TControl> shown) where TControl : Control =>
      shown.IsEmpty
         ? $"No other {typeof(TControl).Name} is shown either."
         : $"These are: {shown.DescribeTexts()}.";
}
