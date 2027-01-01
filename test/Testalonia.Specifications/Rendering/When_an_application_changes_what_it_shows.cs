using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Rendering.Composition;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Rendering;

///<summary>Drawing takes most of the time of a user action in a large window. Therefore, Testalonia draws windows and popups only when something reads their image.</summary>
public class When_an_application_changes_what_it_shows : DesktopSpecification
{
   ///<summary>Fills the window.</summary>
   readonly DrawingCounter _content;

   readonly Window _window;

   public When_an_application_changes_what_it_shows()
   {
      _content = ShowControl("The document", () => new DrawingCounter { Color = Colors.Red });
      _window = Read(() => (Window)TopLevel.GetTopLevel(_content)!);
   }

   static int GetDrawingCount(DrawingCounter counter) => Read(() => counter.DrawingCount);

   void ChangeColor(Color color) => Desktop.Run(() => _content.Color = color);

   static Color GetColorOfFrame(TopLevel topLevel)
   {
      using var frame = topLevel.CaptureRenderedFrame()!;
      return frame.GetColorAt(20, 20);
   }

   static Color GetColorOfScreenshot(Window window)
   {
      using var screenshot = Desktop.CaptureScreenshot(window);
      return screenshot.GetColorAt(20, 20);
   }

   ///<summary>Opens a menu whose only item has <paramref name="itemContent"/>.</summary>
   void OpenMenu(DrawingCounter itemContent)
   {
      Desktop.Run(() => _content.ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = itemContent } } });
      Mouse.RightClick(_content);
   }

   static DrawingCounter CreateItemContent() => Read(() => new DrawingCounter { Color = Colors.Red, Width = 100, Height = 30 });

   public class and_nothing_reads_an_image : When_an_application_changes_what_it_shows
   {
      [XF] public void a_window_is_not_drawn_when_it_opens()
      {
         Desktop.WaitUntilIdle();
         GetDrawingCount(_content).Must().Be(0);
      }

      [XF] public void it_is_not_drawn_during_mouse_input()
      {
         Desktop.Run(() => _content.PointerPressed += (_, _) => _content.Color = Colors.Blue);
         Mouse.Click(_content);
         (Read(() => _content.Color), GetDrawingCount(_content)).Must().Be((Colors.Blue, 0));
      }

      [XF] public void it_is_not_drawn_during_keyboard_input()
      {
         Desktop.Run(() => _window.KeyDown += (_, _) => _content.Color = Colors.Blue);
         Keyboard.Press(PhysicalKey.Enter);
         (Read(() => _content.Color), GetDrawingCount(_content)).Must().Be((Colors.Blue, 0));
      }

      [XF] public void it_is_not_drawn_during_a_wait()
      {
         var checks = 0;
         Desktop.WaitUntil(() =>
         {
            _content.Color = Color.FromRgb((byte)checks, 0, 0);
            return ++checks == 5;
         }, "the color had changed five times");
         GetDrawingCount(_content).Must().Be(0);
      }

      [XF] public void it_is_not_drawn_between_two_calls()
      {
         ChangeColor(Colors.Blue);
         Thread.Sleep(100); // The application runs about six frames meanwhile.
         GetDrawingCount(_content).Must().Be(0);
      }

      [XF] public void a_menu_is_not_drawn_when_it_opens_or_when_the_user_chooses_from_it()
      {
         var itemContent = CreateItemContent();
         OpenMenu(itemContent);
         Mouse.Click(itemContent);
         GetDrawingCount(itemContent).Must().Be(0);
      }
   }

   public class and_the_application_waits_until_Avalonia_has_rendered_it : When_an_application_changes_what_it_shows
   {
      ///<summary>As a progress dialog does that must be visible before the work begins.</summary>
      static Task ShowWindowAndWaitUntilRendered() => Desktop.Run(() =>
      {
         var content = new DrawingCounter { Color = Colors.Green };
         new Window { Title = "Progress", Content = content }.Show();
         return ElementComposition.GetElementVisual(content)!.Compositor.RequestCompositionBatchCommitAsync().Rendered;
      });

      [XF] public void the_application_continues_during_a_wait()
      {
         var rendered = ShowWindowAndWaitUntilRendered();
         Desktop.WaitUntil(() => rendered.IsCompletedSuccessfully, "the window was rendered", TimeSpan.FromSeconds(5));
      }

      [XF] public async Task it_continues_between_two_calls() => await ShowWindowAndWaitUntilRendered().WaitAsync(TimeSpan.FromSeconds(5));
   }

   public class after_a_screenshot : When_an_application_changes_what_it_shows
   {
      public after_a_screenshot() => GetColorOfScreenshot(_window).Must().Be(Colors.Red);

      [XF] public void the_window_is_not_drawn_again_until_the_next_screenshot()
      {
         var initialCount = GetDrawingCount(_content);
         Mouse.Click(_content);
         ChangeColor(Colors.Blue);
         Desktop.WaitUntilIdle();
         GetDrawingCount(_content).Must().Be(initialCount);
         GetColorOfScreenshot(_window).Must().Be(Colors.Blue);
         GetDrawingCount(_content).Must().BeGreaterThan(initialCount);
      }

      [XF] public void the_next_one_shows_all_changes_since_then()
      {
         var otherContent = ShowControl("Another document", () => new DrawingCounter { Color = Colors.Green }, new PixelPoint(500, 0));
         ChangeColor(Colors.Blue);
         Desktop.WaitUntilIdle();
         Desktop.GetFrame(_window).ResizeTo(new Size(450, 350));
         Desktop.Run(() => otherContent.Color = Colors.Yellow);
         Desktop.WaitUntilIdle();

         using var screenshot = Desktop.CaptureScreenshot();
         (Window: screenshot.GetColorAt(20, 20), EnlargedPartOfTheWindow: screenshot.GetColorAt(440, 340), OtherWindow: screenshot.GetColorAt(520, 20)).Must().Be((Colors.Blue, Colors.Blue, Colors.Yellow));
      }

      [XF] public void the_next_ones_show_a_menu_that_has_opened_and_then_changed()
      {
         var itemContent = CreateItemContent();
         OpenMenu(itemContent);
         GetColorOfItem().Must().Be(Colors.Red);
         Desktop.Run(() => itemContent.Color = Colors.Blue);
         GetColorOfItem().Must().Be(Colors.Blue);

         Color GetColorOfItem()
         {
            using var screenshot = Desktop.CaptureScreenshot();
            var center = Read(() => itemContent.PointToScreen(new Point(50, 15)));
            return screenshot.GetColorAt(center.X, center.Y);
         }
      }
   }

   public class and_a_screenshot_is_captured_in_a_handler_of_the_click_that_changes_it : When_an_application_changes_what_it_shows
   {
      Color _colorInScreenshot;

      public and_a_screenshot_is_captured_in_a_handler_of_the_click_that_changes_it()
      {
         Desktop.Run(() => _content.PointerPressed += (_, _) =>
         {
            _content.Color = Colors.Blue;
            _colorInScreenshot = GetColorOfScreenshot(_window);
         });
         Mouse.Click(_content);
      }

      [XF] public void the_screenshot_shows_the_change() => _colorInScreenshot.Must().Be(Colors.Blue);
   }

   public class and_a_wait_times_out : When_an_application_changes_what_it_shows
   {
      [XF] public void the_screenshot_of_the_desktop_shows_the_change()
      {
         ChangeColor(Colors.Blue);
         var message = Invoking(() => Desktop.WaitUntil(() => false, "the change was saved", TimeSpan.FromMilliseconds(20))).Must().Throw<TimeoutException>().Which.Message;
         const string label = "Screenshot of the desktop: ";
         using var screenshot = new Bitmap(message[(message.IndexOf(label, StringComparison.Ordinal) + label.Length)..].Trim());
         screenshot.GetColorAt(20, 20).Must().Be(Colors.Blue);
      }
   }

   public class and_the_specification_captures_a_frame_through_Avalonia : When_an_application_changes_what_it_shows
   {
      public and_the_specification_captures_a_frame_through_Avalonia() => Mouse.Click(_content);

      [XF] public void while_it_runs_code_on_the_UI_thread_the_frame_shows_the_change() => Desktop.Run(() =>
      {
         GetColorOfFrame(_window).Must().Be(Colors.Red);
         _content.Color = Colors.Blue;
         GetColorOfFrame(_window).Must().Be(Colors.Blue);
      });

      [XF] public void from_a_menu_the_frame_shows_the_menu()
      {
         var itemContent = CreateItemContent();
         OpenMenu(itemContent);
         Desktop.Run(() => itemContent.Color = Colors.Blue);
         Read(() =>
         {
            var menu = TopLevel.GetTopLevel(itemContent)!;
            var center = itemContent.TranslatePoint(new Point(50, 15), menu)!.Value;
            using var frame = menu.CaptureRenderedFrame()!;
            return frame.GetColorAt((int)center.X, (int)center.Y);
         }).Must().Be(Colors.Blue);
      }

      [XF] public void in_a_handler_of_user_input_the_frame_shows_the_change()
      {
         var color = Colors.Transparent;
         Desktop.Run(() => _window.KeyDown += (_, _) =>
         {
            _content.Color = Colors.Blue;
            color = Read(() => GetColorOfFrame(_window));
         });
         Keyboard.Press(PhysicalKey.Enter);
         color.Must().Be(Colors.Blue);
      }

      [XF] public void in_the_condition_of_a_wait_the_frame_shows_the_change()
      {
         ChangeColor(Colors.Blue);
         Desktop.WaitUntil(() => GetColorOfFrame(_window) == Colors.Blue, "the window was blue", TimeSpan.FromSeconds(5));
      }

      [XF] public void for_the_details_of_a_timeout_the_frame_shows_the_change()
      {
         ChangeColor(Colors.Blue);
         Invoking(() => Desktop.WaitUntil(() => false, "the change was saved", TimeSpan.FromMilliseconds(20), () => $"Color: {GetColorOfFrame(_window)}")).Must().Throw<TimeoutException>().Which.Message.Must().Contain($"Color: {Colors.Blue}");
      }

      [XF] public void the_window_is_not_drawn_after_that_even_if_the_code_throws_an_exception()
      {
         Invoking(() => Desktop.Run(() =>
         {
            GetColorOfFrame(_window);
            throw new NotSupportedException();
         })).Must().Throw<NotSupportedException>();
         var initialCount = GetDrawingCount(_content);
         ChangeColor(Colors.Blue);
         Desktop.WaitUntilIdle();
         GetDrawingCount(_content).Must().Be(initialCount);
      }
   }
}
