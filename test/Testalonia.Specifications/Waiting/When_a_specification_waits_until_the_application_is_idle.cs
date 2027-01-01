using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Waiting;

public class When_a_specification_waits_until_the_application_is_idle : DesktopSpecification
{
   readonly Window _window = Show("The document");
   readonly Button _button = Read(() => new Button { Content = "Save", Width = 100, Height = 40 });

   void AddButton() => _window.Content = _button;

   [XF] public void what_it_has_added_to_a_window_is_laid_out()
   {
      Desktop.Run(AddButton);
      Desktop.WaitUntilIdle();
      Read(() => _button.Bounds.Width).Must().Be(100.0);
   }

   [XF] public void Avalonia_has_called_its_Render_method()
   {
      var counter = ShowControl("Render counter", () => new RenderCounter());
      Desktop.WaitUntilIdle();
      var initialRenderCount = Read(() => counter.RenderCount);
      Desktop.Run(counter.InvalidateVisual);
      Desktop.WaitUntilIdle();
      Read(() => counter.RenderCount).Must().Be(initialRenderCount + 1);
   }

   [XF] public void what_the_application_does_later_because_of_what_it_does_later_is_done_too()
   {
      Desktop.Run(() => PostInBackground(() => PostInBackground(() => PostInBackground(AddButton))));
      Desktop.WaitUntilIdle();
      Read(() => _button.Bounds.Width).Must().Be(100.0);

      static void PostInBackground(Action action) => Dispatcher.UIThread.Post(action, DispatcherPriority.Background);
   }

   [XF] public void what_the_application_throws_meanwhile_is_thrown() => Desktop.Run(() =>
   {
      Dispatcher.UIThread.Post(() => throw new NotSupportedException("from the application"));
      Invoking(() => Desktop.WaitUntilIdle()).Must().Throw<NotSupportedException>();
   });

   sealed class RenderCounter : Control
   {
      public int RenderCount { get; private set; }

      public override void Render(DrawingContext context) => RenderCount++;
   }
}
