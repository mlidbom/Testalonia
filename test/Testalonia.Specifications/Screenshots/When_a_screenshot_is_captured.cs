using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using Testalonia.DesktopScenarios;
using Testalonia.DesktopScenarios.AvaloniaBX.MediaBX.ImagingBX;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.Screenshots;

public class When_a_screenshot_is_captured : DesktopSpecification
{
   static readonly Color Red = Colors.Red;
   static readonly Color Blue = Colors.Blue;
   static readonly Color Transparent = Color.FromUInt32(0);
   static readonly Color PartlyTransparentBlack = Color.FromArgb(0x33, 0, 0, 0); // An opacity of exactly 20 %, so that the blended colors are not rounded.
   static readonly Color PartlyTransparentBlackOverRed = Color.FromRgb(0xCC, 0, 0);
   static readonly Color PartlyTransparentBlackOverBlue = Color.FromRgb(0, 0, 0xCC);

   readonly Window _window = Show("Red", () => new Border { Background = Brushes.Red }, new PixelPoint(100, 50));

   Control Content => Read(() => (Control)_window.Content!);

   void AddContextMenu() => Desktop.Run(() => Content.ContextFlyout = new MenuFlyout { Items = { new MenuItem { Header = "Copy" } } });

   ///<summary>100 x 40 pixels. The upper half is transparent, and the lower half is <see cref="PartlyTransparentBlack"/>.</summary>
   static StackPanel CreateTransparentPanel() => new()
   {
      Width = 100,
      Height = 40,
      HorizontalAlignment = HorizontalAlignment.Left,
      VerticalAlignment = VerticalAlignment.Top,
      Children = { new Border { Height = 20 }, new Border { Height = 20, Background = new SolidColorBrush(PartlyTransparentBlack) } }
   };

   ///<summary>Opens a popup that contains a <see cref="CreateTransparentPanel"/>, at <paramref name="position"/> in <paramref name="window"/>.</summary>
   static void OpenTransparentPopup(Window window, Point position) => Desktop.Run(() =>
   {
      var popup = new Popup
      {
         Child = CreateTransparentPanel(),
         Placement = PlacementMode.AnchorAndGravity,
         PlacementAnchor = PopupAnchor.TopLeft,
         PlacementGravity = PopupGravity.BottomRight,
         HorizontalOffset = position.X,
         VerticalOffset = position.Y
      };
      var content = (Control)window.Content!;
      window.Content = null;
      window.Content = new Panel { Children = { content, popup } }; // A popup outside the window has no theme, and is then opaque.
      popup.Open();
   });

   ///<summary>Shows a transparent window at a position within the area of Red. It contains a <see cref="CreateTransparentPanel"/>.</summary>
   static Window ShowTransparentWindow() => Desktop.Run(() =>
   {
      var window = new Window { Title = "Transparent", Width = 200, Height = 100, Position = new PixelPoint(200, 100), TransparencyLevelHint = [WindowTransparencyLevel.Transparent], Background = Brushes.Transparent, Content = CreateTransparentPanel() };
      window.Show();
      return window;
   });

   public class of_a_window : When_a_screenshot_is_captured
   {
      [XF] public void it_shows_the_window()
      {
         using var screenshot = Desktop.CaptureScreenshot(_window);
         (screenshot.PixelSize, screenshot.GetColorAt(200, 150)).Must().Be((new PixelSize(400, 300), Red));
      }

      [XF] public void it_shows_the_menu_that_is_open_over_the_window()
      {
         AddContextMenu();
         using var screenshotWithoutMenu = Desktop.CaptureScreenshot(_window);
         Mouse.RightClick(Content);
         using var screenshotWithMenu = Desktop.CaptureScreenshot(_window);
         screenshotWithoutMenu.GetColorAt(215, 165).Must().Be(Red);
         screenshotWithMenu.GetColorAt(215, 165).Must().NotBe(Red);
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

   public class of_a_window_of_which_Avalonia_redraws_a_part_that_looks_the_same_as_before : When_a_screenshot_is_captured
   {
      readonly RoundedRectangle _roundedRectangle;
      readonly DrawingCounter _otherPart;
      readonly Window _windowWithBoth;

      public of_a_window_of_which_Avalonia_redraws_a_part_that_looks_the_same_as_before()
      {
         (_roundedRectangle, _otherPart) = Read(() => (new RoundedRectangle(), new DrawingCounter { Color = Blue, Height = 50, [DockPanel.DockProperty] = Dock.Bottom }));
         _windowWithBoth = Show("Rounded", () => new DockPanel { Children = { _otherPart, _roundedRectangle } });
      }

      [XF] public void it_is_identical_to_the_previous_one() =>
         GetDifferencesAfter(() => _roundedRectangle.RequestRedrawOfCorner(), () => Desktop.CaptureScreenshot(_windowWithBoth)).Must().BeEmpty();

      [XF] public void one_of_the_desktop_is_identical_to_the_previous_one() =>
         GetDifferencesAfter(() => _roundedRectangle.RequestRedrawOfCorner(), () => Desktop.CaptureScreenshot()).Must().BeEmpty();

      ///<summary>As an application does that finishes loading a picture meanwhile.</summary>
      [XF] public void it_is_identical_to_the_previous_one_even_if_the_application_requests_that_while_Avalonia_draws_the_window() =>
         GetDifferencesAfter(() =>
         {
            _otherPart.Drawn += (_, _) => Dispatcher.UIThread.Post(_roundedRectangle.RequestRedrawOfCorner);
            _otherPart.InvalidateVisual();
         }, () => Desktop.CaptureScreenshot(_windowWithBoth)).Must().BeEmpty();

      static IReadOnlyList<PixelPoint> GetDifferencesAfter(Action redraw, Func<Bitmap> captureScreenshot)
      {
         using var previousScreenshot = captureScreenshot();
         Desktop.Run(redraw);
         using var screenshot = captureScreenshot();
         return screenshot.GetPixelsThatDifferFrom(previousScreenshot);
      }
   }

   public class of_a_window_with_a_popup_that_is_transparent_and_extends_beyond_the_window : When_a_screenshot_is_captured
   {
      readonly Bitmap _screenshot;

      public of_a_window_with_a_popup_that_is_transparent_and_extends_beyond_the_window()
      {
         OpenTransparentPopup(_window, new Point(350, 100));
         _screenshot = Desktop.CaptureScreenshot(_window);
      }

      [XF] public void it_shows_the_window_through_the_transparent_part_of_the_popup() => _screenshot.GetColorAt(375, 110).Must().Be(Red);
      [XF] public void it_shows_the_partly_transparent_part_of_the_popup_blended_with_the_window() => _screenshot.GetColorAt(375, 130).Must().Be(PartlyTransparentBlackOverRed);

      [XF] public void it_is_as_transparent_as_the_popup_where_the_popup_is_beside_the_window() =>
         (_screenshot.GetColorAt(425, 110), _screenshot.GetColorAt(425, 130)).Must().Be((Transparent, PartlyTransparentBlack));

      public override void Dispose()
      {
         _screenshot.Dispose();
         base.Dispose();
      }
   }

   public class of_a_transparent_window : When_a_screenshot_is_captured
   {
      readonly Window _transparentWindow = ShowTransparentWindow();

      [XF] public void it_is_as_transparent_as_the_window()
      {
         using var screenshot = Desktop.CaptureScreenshot(_transparentWindow);
         GetColorsOfTransparentPanel(screenshot).Must().Be((Transparent, PartlyTransparentBlack));
      }

      [XF] public void it_is_as_transparent_as_the_window_when_a_popup_is_open()
      {
         OpenTransparentPopup(_transparentWindow, new Point(100, 50));
         using var screenshot = Desktop.CaptureScreenshot(_transparentWindow);
         GetColorsOfTransparentPanel(screenshot).Must().Be((Transparent, PartlyTransparentBlack));
      }

      [XF] public void the_file_in_which_it_is_saved_is_as_transparent_as_the_window()
      {
         using var savedScreenshot = new Bitmap(Desktop.SaveScreenshot(_transparentWindow, "A transparent window"));
         GetColorsOfTransparentPanel(savedScreenshot).Must().Be((Transparent, PartlyTransparentBlack));
      }

      static (Color UpperHalf, Color LowerHalf) GetColorsOfTransparentPanel(Bitmap screenshot) => (screenshot.GetColorAt(50, 10), screenshot.GetColorAt(50, 30));
   }

   public class of_the_desktop : When_a_screenshot_is_captured
   {
      readonly Window _blueWindow;

      // ReSharper disable once ConvertConstructorToMemberInitializers A member initializer would run before those of the base class, and show Blue behind Red.
      public of_the_desktop() => _blueWindow = Show("Blue", () => new Border { Background = Brushes.Blue }, new PixelPoint(300, 150));

      [XF] public void it_shows_all_windows_where_they_are_with_the_active_one_in_front()
      {
         using var screenshot = Desktop.CaptureScreenshot();
         (screenshot.PixelSize, OnlyRed: screenshot.GetColorAt(10, 10), Both: screenshot.GetColorAt(300, 200), OnlyBlue: screenshot.GetColorAt(590, 390)).Must().Be((new PixelSize(600, 400), Red, Blue, Blue));
      }

      [XF] public void it_shows_another_window_in_front_after_switching_to_it()
      {
         Desktop.SwitchTo(_window);
         using var screenshot = Desktop.CaptureScreenshot();
         screenshot.GetColorAt(300, 200).Must().Be(Red);
      }

      [XF] public void it_shows_the_windows_through_a_transparent_popup_that_is_in_front_of_both()
      {
         OpenTransparentPopup(_blueWindow, new Point(-50, 50));
         using var screenshot = Desktop.CaptureScreenshot();
         (Red: screenshot.GetColorAt(175, 160), Blue: screenshot.GetColorAt(225, 160)).Must().Be((Red, Blue));
         (Red: screenshot.GetColorAt(175, 180), Blue: screenshot.GetColorAt(225, 180)).Must().Be((PartlyTransparentBlackOverRed, PartlyTransparentBlackOverBlue));
      }

      [XF] public void it_shows_a_window_through_a_transparent_window_in_front_of_it()
      {
         ShowTransparentWindow();
         using var screenshot = Desktop.CaptureScreenshot();
         (screenshot.GetColorAt(150, 60), screenshot.GetColorAt(150, 80)).Must().Be((Red, PartlyTransparentBlackOverRed));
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
