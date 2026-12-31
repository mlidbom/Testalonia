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

   [XF] public void what_it_has_added_to_a_window_is_laid_out()
   {
      var button = Read(() => new Button { Content = "Save", Width = 100, Height = 40 });
      Desktop.Run(() => _window.Content = button);
      Desktop.WaitUntilIdle();
      Read(() => button.Bounds.Width).Must().Be(100.0);
   }

   [XF] public void it_is_drawn_too()
   {
      var drawing = ShowControl("A drawing", () => new DrawingCounter());
      Desktop.WaitUntilIdle();
      var before = Read(() => drawing.Drawings);
      Desktop.Run(drawing.InvalidateVisual);
      Desktop.WaitUntilIdle();
      Read(() => drawing.Drawings).Must().Be(before + 1);
   }

   [XF] public void what_the_application_does_later_because_of_what_it_does_later_is_done_too()
   {
      var button = Read(() => new Button { Content = "Save", Width = 100, Height = 40 });
      Desktop.Run(() => Dispatcher.UIThread.Post(() => Dispatcher.UIThread.Post(() => Dispatcher.UIThread.Post(() => _window.Content = button, DispatcherPriority.Background), DispatcherPriority.Background), DispatcherPriority.Background));
      Desktop.WaitUntilIdle();
      Read(() => button.Bounds.Width).Must().Be(100.0);
   }

   [XF] public void what_the_application_throws_meanwhile_is_thrown() => Desktop.Run(() =>
   {
      Dispatcher.UIThread.Post(() => throw new NotSupportedException("from the application"));
      Invoking(() => Desktop.WaitUntilIdle()).Must().Throw<NotSupportedException>();
   });

   sealed class DrawingCounter : Control
   {
      public int Drawings { get; private set; }

      public override void Render(DrawingContext context) => Drawings++;
   }
}
