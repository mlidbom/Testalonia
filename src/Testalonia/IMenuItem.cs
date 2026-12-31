using Avalonia.Controls;

namespace Testalonia;

///<summary>An item of an <see cref="IMenu"/>, as it was when it was read.</summary>
public interface IMenuItem
{
   ///<summary>The text that is shown, without the underscore that marks an access key.</summary>
   string Text { get; }

   ///<summary>The shortcut that is shown beside the text, such as <c>Ctrl+S</c>. Null when there is none.</summary>
   string? Shortcut { get; }

   bool IsEnabled { get; }

   bool IsChecked { get; }

   ///<summary>The control, for what else a specification has to know of it.</summary>
   MenuItem Control { get; }
}
