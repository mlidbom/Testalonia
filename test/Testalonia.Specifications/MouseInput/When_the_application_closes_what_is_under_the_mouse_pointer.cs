using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.MouseInput;

public class When_the_application_closes_what_is_under_the_mouse_pointer : DesktopSpecification
{
   static void CloseWindowOf(Control control) => Desktop.Run(() => ((Window)TopLevel.GetTopLevel(control)!).Close());

   static WeakReference CreateReferenceToTopLevelOf(Control control) => new(Read(() => TopLevel.GetTopLevel(control)));

   public class and_it_is_a_window : When_the_application_closes_what_is_under_the_mouse_pointer
   {
      readonly WeakReference _window;

      public and_it_is_a_window()
      {
         var button = ShowControl("Closed", () => new Button { Content = "Save" });
         _window = CreateReferenceToTopLevelOf(button);
         Mouse.MoveTo(button);
         CloseWindowOf(button);
      }

      [XF] public void the_window_is_garbage_collected() => WaitUntilGarbageCollected(_window, "the window");
   }

   public class and_it_is_a_window_in_which_a_button_is_held_down : When_the_application_closes_what_is_under_the_mouse_pointer
   {
      readonly WeakReference _window;

      public and_it_is_a_window_in_which_a_button_is_held_down()
      {
         var button = ShowControl("Closed", () => new Button { Content = "Save" });
         _window = CreateReferenceToTopLevelOf(button);
         Mouse.HoldDown(button);
         CloseWindowOf(button);
      }

      [XF] public void the_window_is_garbage_collected() => WaitUntilGarbageCollected(_window, "the window");

      [XF] public void the_mouse_button_remains_held_down_until_the_user_releases_it()
      {
         Mouse.Release();
         Invoking(Mouse.Release).Must().Throw<InvalidOperationException>();
      }
   }

   public class and_it_is_a_popup : When_the_application_closes_what_is_under_the_mouse_pointer
   {
      readonly WeakReference _popup;

      public and_it_is_a_popup()
      {
         var button = ShowControl("Window", () => new Button { Content = "Save" });
         var item = Read(() => new MenuItem { Header = "Copy" });
         var menu = Read(() => new ContextMenu { Items = { item } });
         Desktop.Run(() => menu.Open(button));
         Desktop.WaitUntilIdle();
         _popup = CreateReferenceToTopLevelOf(item);
         Mouse.MoveTo(item);
         Desktop.Run(menu.Close);
      }

      [XF] public void the_popup_is_garbage_collected() => WaitUntilGarbageCollected(_popup, "the popup");
   }
}
