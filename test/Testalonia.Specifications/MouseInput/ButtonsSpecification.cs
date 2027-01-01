using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace Testalonia.Specifications.MouseInput;

///<summary>A specification with a window that contains two buttons, one below the other. Records the clicks and the last press of the first button.</summary>
public abstract class ButtonsSpecification : DesktopSpecification
{
   protected ButtonsSpecification()
   {
      (SaveButton, OtherButton) = Read(() => (CreateButton("Save"), CreateButton("Other")));
      Panel = ShowControl("Buttons", () => new StackPanel { Name = "Toolbar", HorizontalAlignment = HorizontalAlignment.Left, Children = { SaveButton, OtherButton } });
      Window = Read(() => (Window)TopLevel.GetTopLevel(Panel)!);
      Desktop.Run(() =>
      {
         SaveButton.Click += (_, _) => ClickCount++;
         SaveButton.AddHandler(InputElement.PointerPressedEvent, (_, pressed) =>
         {
            LastPress = pressed;
            LastPressPosition = pressed.GetPosition(SaveButton);
         }, RoutingStrategies.Tunnel);
      });
   }

   protected Window Window { get; }
   protected StackPanel Panel { get; }
   protected Button SaveButton { get; }
   protected Button OtherButton { get; }
   protected int ClickCount { get; private set; }
   protected PointerPressedEventArgs? LastPress { get; private set; }
   protected Point LastPressPosition { get; private set; }

   static Button CreateButton(string text) => new() { Content = text, Width = 100, Height = 40 };
}
