using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Testalonia.DesktopScenarios;

///<summary>Scenarios with mouse input outside open popups that close when the user clicks outside them. Some popups pass that press on to the control at its position.</summary>
static class LightDismissScenarios
{
   public static IReadOnlyList<DesktopScenario> All { get; } =
   [
      new("Clicking beside a popup", context =>
      {
         var window = new PopupWindow(context, new Popup { Name = "the popup" });
         window.OpenPopups();
         context.RunStep("The user clicks the box", () => context.User.ClickControlPosition(window.Box));
         window.RecordState();
      }),
      new("Clicking beside a popup that passes the press on", context => PlayPressesBeside(new Popup { Name = "the popup", OverlayDismissEventPassThrough = true }, context)),
      new("Clicking beside a popup in the overlay layer that passes the press on", context => PlayPressesBeside(new Popup { Name = "the popup", OverlayDismissEventPassThrough = true, ShouldUseOverlayLayer = true }, context)),
      new("Moving and scrolling beside a popup that passes the press on", context =>
      {
         var window = new PopupWindow(context, new Popup { Name = "the popup", OverlayDismissEventPassThrough = true });
         window.OpenPopups();
         context.RunStep("The user moves the mouse to the box", () => context.User.AttemptImpossibleAction(() => context.User.MoveMouseTo(window.Box)));
         window.RecordState();
         context.RunStep("The user scrolls down over the box", () => context.User.AttemptImpossibleAction(() => context.User.Scroll(window.Box, ScrollDirection.Down)));
         window.RecordState();
      }),
      new("Clicking beside two popups of which the first passes the press on", context => PlayClicksBesideTwoPopups(context, doesFirstPassPressOn: true, doesSecondPassPressOn: false)),
      new("Clicking beside two popups of which the second passes the press on", context => PlayClicksBesideTwoPopups(context, doesFirstPassPressOn: false, doesSecondPassPressOn: true)),
      new("Clicking beside two popups that pass the press on", context => PlayClicksBesideTwoPopups(context, doesFirstPassPressOn: true, doesSecondPassPressOn: true)),
      new("Clicking beside a menu that is open over a popup that passes the press on", context =>
      {
         var menu = new MenuFlyout { Items = { new MenuItem { Header = "One" } } };
         menu.Closed += (_, _) => context.Record("the menu closed");
         var popupContent = new Border { Width = 60, Height = 40, Background = Brushes.LightGray, ContextFlyout = menu };
         var window = new PopupWindow(context, new Popup { Name = "the popup", OverlayDismissEventPassThrough = true, Child = popupContent });
         window.OpenPopups();
         context.User.Click(popupContent, MouseButton.Right);
         context.User.Wait();
         context.RunStep("The user clicks the box", () => context.User.Click(window.Box));
         window.RecordState();
      }),
      new("Clicking beside a ContextMenu", context =>
      {
         var menu = new ContextMenu { Items = { new MenuItem { Header = "One" } } };
         menu.Closed += (_, _) => context.Record("the menu closed");
         var button = new Button { Content = "With a menu", ContextMenu = menu };
         var otherButton = new Button { Content = "Another" };
         otherButton.Click += (_, _) => context.Record("Another was clicked");
         context.ShowWindow(button, otherButton);
         context.User.Click(button, MouseButton.Right);
         context.User.Wait();
         context.RunStep("The user clicks another button of the window", () => context.User.Click(otherButton));
         context.Record($"the menu is {(menu.IsOpen ? "open" : "closed")}");
      }),
      new("Clicking in a popup beside a ContextMenu of the popup", context => PlayClickBesideContextMenuOf(new Popup { Name = "the popup" }, context)),
      new("Clicking in a popup in the overlay layer beside a ContextMenu of the popup", context => PlayClickBesideContextMenuOf(new Popup { Name = "the popup", ShouldUseOverlayLayer = true }, context)),
      new("Clicking the element that the overlay of a popup excludes", context =>
      {
         var popup = new Popup { Name = "the popup" };
         var window = new PopupWindow(context, popup);
         var content = AddContentToBox(window);
         popup.OverlayInputPassThroughElement = window.Box;
         window.OpenPopups();
         context.RunStep("The user scrolls down over the content of the box", () => context.User.Scroll(content, ScrollDirection.Down));
         window.RecordState();
         context.RunStep("The user clicks the content of the box", () => context.User.Click(content));
         window.RecordState();
         context.RunStep("The user clicks the box itself", () => context.User.ClickControlPosition(window.Box));
         window.RecordState();
      }),
      new("Clicking the element that the overlay of the first of two popups excludes", context =>
      {
         var firstPopup = new Popup { Name = "the first popup" };
         var window = new PopupWindow(context, firstPopup, new Popup { Name = "the second popup" });
         var content = AddContentToBox(window);
         firstPopup.OverlayInputPassThroughElement = window.Box;
         window.OpenPopups();
         context.RunStep("The user clicks the content of the box", () => context.User.ClickControlPosition(content));
         window.RecordState();
      })
   ];

   ///<summary>Plays each kind of press on the box, with <paramref name="popup"/> open before each one.</summary>
   static void PlayPressesBeside(Popup popup, ScenarioContext context)
   {
      var window = new PopupWindow(context, popup);
      PlayPress("The user clicks the box", () => context.User.Click(window.Box));
      PlayPress("The user right-clicks the box", () => context.User.Click(window.Box, MouseButton.Right));
      PlayPress("The user double-clicks the box", () => context.User.DoubleClick(window.Box));
      PlayPress("The user drags the box to the other box", () => context.User.Drag(window.Box, window.OtherBox));

      void PlayPress(string description, Action press)
      {
         window.OpenPopups();
         context.RunStep(description, press);
         window.RecordState();
      }
   }

   static void PlayClicksBesideTwoPopups(ScenarioContext context, bool doesFirstPassPressOn, bool doesSecondPassPressOn)
   {
      var window = new PopupWindow(context, new Popup { Name = "the first popup", OverlayDismissEventPassThrough = doesFirstPassPressOn }, new Popup { Name = "the second popup", OverlayDismissEventPassThrough = doesSecondPassPressOn });
      window.OpenPopups();
      context.RunStep("The user clicks the box", () => context.User.Click(window.Box));
      window.RecordState();
      context.RunStep("The user clicks the box again", () => context.User.ClickControlPosition(window.Box));
      window.RecordState();
   }

   static void PlayClickBesideContextMenuOf(Popup popup, ScenarioContext context)
   {
      var menu = new ContextMenu { Items = { new MenuItem { Header = "One" } } };
      menu.Closed += (_, _) => context.Record("the menu closed");
      var button = new Button { Content = "With a menu", ContextMenu = menu };
      var otherButton = new Button { Content = "Another" };
      otherButton.Click += (_, _) => context.Record("Another was clicked");
      popup.Child = new StackPanel { Background = Brushes.LightGray, Spacing = 100, Children = { button, otherButton } };
      var window = new PopupWindow(context, popup);
      window.OpenPopups();
      context.User.Click(button, MouseButton.Right);
      context.User.Wait();
      context.RunStep("The user clicks another button of the popup", () => context.User.Click(otherButton));
      window.RecordState();
   }

   ///<summary>Adds content to the left side of the box. The center of the box is not covered by it.</summary>
   static Border AddContentToBox(PopupWindow window)
   {
      var content = new Border { Width = 30, HorizontalAlignment = HorizontalAlignment.Left, Background = Brushes.Orange };
      window.Box.Child = content;
      return content;
   }
}
