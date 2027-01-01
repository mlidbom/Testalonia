using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Compze.Must;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Finding;

///<summary>A specification of <see cref="IDesktop.Find{TControl}"/>.</summary>
public abstract class FindingSpecification : DesktopSpecification
{
   ///<summary>Shows a window that contains the control that <paramref name="create"/> returns, between two buttons, and returns the control.</summary>
   protected static TControl ShowAmongOthers<TControl>(Func<TControl> create, string title = "The document", PixelPoint position = default) where TControl : Control
   {
      TControl? control = null;
      Show(title, () => new StackPanel { Children = { new Button { Content = "Save as" }, (control = create()), new Button { Content = "Cancel" } } }, position);
      return control!;
   }

   protected static Rectangle CreateIcon() => new() { Width = 10, Height = 10 };

   protected static Window GetWindow(Control control) => Read(() => (Window)TopLevel.GetTopLevel(control)!);

   ///<summary>Returns the message of the <see cref="ImpossibleUserActionException"/> that <paramref name="find"/> throws.</summary>
   protected static string GetExceptionMessage(Action find) => Invoking(find).Must().Throw<ImpossibleUserActionException>().Which.Message;
}
