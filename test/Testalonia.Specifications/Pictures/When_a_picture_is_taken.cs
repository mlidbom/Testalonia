using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Pictures;

public class When_a_picture_is_taken : DesktopSpecification
{
   static readonly Color Red = Colors.Red;
   static readonly Color Blue = Colors.Blue;

   readonly Window _window;

   public When_a_picture_is_taken() => _window = Show("Red", () => new Border { Background = Brushes.Red }, new PixelPoint(100, 50));

   static unsafe Color ColorAt(Bitmap picture, int x, int y)
   {
      using var pixel = new WriteableBitmap(new PixelSize(1, 1), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
      using var locked = pixel.Lock();
      picture.CopyPixels(new PixelRect(x, y, 1, 1), locked.Address, locked.RowBytes, locked.RowBytes);
      var bytes = (byte*)locked.Address;
      return picture.Format == PixelFormat.Rgba8888 ? Color.FromArgb(bytes[3], bytes[0], bytes[1], bytes[2]) : Color.FromArgb(bytes[3], bytes[2], bytes[1], bytes[0]);
   }

   public class of_a_window : When_a_picture_is_taken
   {
      [XF] public void it_shows_the_window()
      {
         using var picture = Desktop.CapturePicture(_window);
         (picture.PixelSize, ColorAt(picture, 200, 150)).Must().Be((new PixelSize(400, 300), Red));
      }

      [XF] public void it_shows_the_menu_that_is_open_over_the_window()
      {
         Desktop.Run(() => ((Control)_window.Content!).ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });
         using var before = Desktop.CapturePicture(_window);
         Mouse.RightClick((Control)Read(() => _window.Content!));
         using var after = Desktop.CapturePicture(_window);
         ColorAt(before, 215, 165).Must().Be(Red);
         ColorAt(after, 215, 165).Must().NotBe(Red);
      }

      [XF] public void it_is_larger_than_the_window_when_a_menu_reaches_out_of_it()
      {
         Desktop.Run(() => ((Control)_window.Content!).ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });
         Mouse.Click((Control)Read(() => _window.Content!), Avalonia.Input.MouseButton.Right, at: new Point(395, 295));
         using var picture = Desktop.CapturePicture(_window);
         picture.PixelSize.Must().Satisfy(it => it.Width > 400 && it.Height > 300);
      }

      [XF] public void there_is_none_of_a_minimized_window()
      {
         Desktop.GetFrame(_window).ClickMinimizeButton();
         Invoking(() => Desktop.CapturePicture(_window)).Must().Throw<InvalidOperationException>();
      }
   }

   public class of_the_desktop : When_a_picture_is_taken
   {
      readonly Window _blue;

      public of_the_desktop() => _blue = Show("Blue", () => new Border { Background = Brushes.Blue }, new PixelPoint(300, 150));

      [XF] public void it_shows_all_windows_where_they_are_with_the_active_one_in_front()
      {
         using var picture = Desktop.CapturePicture();
         (picture.PixelSize, OnlyRed: ColorAt(picture, 10, 10), Both: ColorAt(picture, 300, 200), OnlyBlue: ColorAt(picture, 590, 390)).Must().Be((new PixelSize(600, 400), Red, Blue, Blue));
      }

      [XF] public void it_shows_another_window_in_front_after_switching_to_it()
      {
         Desktop.SwitchTo(_window);
         using var picture = Desktop.CapturePicture();
         ColorAt(picture, 300, 200).Must().Be(Red);
      }
   }

   public class and_saved : When_a_picture_is_taken
   {
      [XF] public void it_is_a_PNG_file_with_that_name()
      {
         var file = Desktop.SavePicture(_window, "A red window");
         Path.GetFileName(file).Must().Be("A red window.png");
         using var saved = new Bitmap(file);
         saved.PixelSize.Must().Be(new PixelSize(400, 300));
      }

      [XF] public void characters_that_a_file_name_cannot_have_are_replaced() => Path.GetFileName(Desktop.SavePicture("Is it saved: yes/no?")).Must().Be("Is it saved- yes-no-.png");
   }
}
