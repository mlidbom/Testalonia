using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Screenshots;

public class When_a_screenshot_is_captured : DesktopSpecification
{
   static readonly Color Red = Colors.Red;
   static readonly Color Blue = Colors.Blue;

   readonly Window _window = Show("Red", () => new Border { Background = Brushes.Red }, new PixelPoint(100, 50));

   Control Content => Read(() => (Control)_window.Content!);

   void AddContextMenu() => Desktop.Run(() => Content.ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });

   static unsafe Color GetColorAt(Bitmap screenshot, int x, int y)
   {
      using var pixel = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
      using var framebuffer = pixel.Lock();
      screenshot.CopyPixels(new PixelRect(x, y, 1, 1), framebuffer.Address, framebuffer.RowBytes, framebuffer.RowBytes);
      var bytes = (byte*)framebuffer.Address;
      return screenshot.Format == PixelFormat.Rgba8888 ? Color.FromArgb(bytes[3], bytes[0], bytes[1], bytes[2]) : Color.FromArgb(bytes[3], bytes[2], bytes[1], bytes[0]);
   }

   public class of_a_window : When_a_screenshot_is_captured
   {
      [XF] public void it_shows_the_window()
      {
         using var screenshot = Desktop.CaptureScreenshot(_window);
         (screenshot.PixelSize, GetColorAt(screenshot, 200, 150)).Must().Be((new PixelSize(400, 300), Red));
      }

      [XF] public void it_shows_the_menu_that_is_open_over_the_window()
      {
         AddContextMenu();
         using var screenshotWithoutMenu = Desktop.CaptureScreenshot(_window);
         Mouse.RightClick(Content);
         using var screenshotWithMenu = Desktop.CaptureScreenshot(_window);
         GetColorAt(screenshotWithoutMenu, 215, 165).Must().Be(Red);
         GetColorAt(screenshotWithMenu, 215, 165).Must().NotBe(Red);
      }

      [XF] public void it_is_larger_than_the_window_when_a_menu_reaches_out_of_it()
      {
         AddContextMenu();
         Mouse.RightClick(Content, position: new Point(395, 295));
         using var screenshot = Desktop.CaptureScreenshot(_window);
         screenshot.PixelSize.Must().Satisfy(it => it is { Width: > 400, Height: > 300 });
      }

      [XF] public void there_is_none_of_a_minimized_window()
      {
         Desktop.GetFrame(_window).ClickMinimizeButton();
         Invoking(() => Desktop.CaptureScreenshot(_window)).Must().Throw<InvalidOperationException>();
      }
   }

   public class of_the_desktop : When_a_screenshot_is_captured
   {
      public of_the_desktop() => Show("Blue", () => new Border { Background = Brushes.Blue }, new PixelPoint(300, 150));

      [XF] public void it_shows_all_windows_where_they_are_with_the_active_one_in_front()
      {
         using var screenshot = Desktop.CaptureScreenshot();
         (screenshot.PixelSize, OnlyRed: GetColorAt(screenshot, 10, 10), Both: GetColorAt(screenshot, 300, 200), OnlyBlue: GetColorAt(screenshot, 590, 390)).Must().Be((new PixelSize(600, 400), Red, Blue, Blue));
      }

      [XF] public void it_shows_another_window_in_front_after_switching_to_it()
      {
         Desktop.SwitchTo(_window);
         using var screenshot = Desktop.CaptureScreenshot();
         GetColorAt(screenshot, 300, 200).Must().Be(Red);
      }
   }

   public class and_saved : When_a_screenshot_is_captured
   {
      [XF] public void it_is_in_the_folder_that_the_options_of_the_desktop_say() => Path.GetDirectoryName(Desktop.SaveScreenshot("Anything")).Must().Be(ScreenshotsFolder);

      [XF] public void it_is_a_PNG_file_with_that_name()
      {
         var file = Desktop.SaveScreenshot(_window, "A red window");
         Path.GetFileName(file).Must().Be("A red window.png");
         using var savedScreenshot = new Bitmap(file);
         savedScreenshot.PixelSize.Must().Be(new PixelSize(400, 300));
      }

      [XF] public void characters_that_a_file_name_cannot_have_are_replaced() => Path.GetFileName(Desktop.SaveScreenshot("Is it saved: yes/no?")).Must().Be("Is it saved- yes-no-.png");
   }
}
