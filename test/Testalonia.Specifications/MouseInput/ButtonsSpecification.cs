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
      (Save, Other) = Read(() => (CreateButton("Save"), CreateButton("Other")));
      Panel = ShowControl("Buttons", () => new StackPanel { Name = "Toolbar", HorizontalAlignment = HorizontalAlignment.Left, Children = { Save, Other } });
      Window = Read(() => (Window)TopLevel.GetTopLevel(Panel)!);
      Desktop.Run(() =>
      {
         Save.Click += (_, _) => Clicks++;
         Save.AddHandler(InputElement.PointerPressedEvent, (_, pressed) =>
         {
            LastPress = pressed;
            LastPressPoint = pressed.GetPosition(Save);
         }, RoutingStrategies.Tunnel);
      });
   }

   protected Window Window { get; }
   protected StackPanel Panel { get; }
   protected Button Save { get; }
   protected Button Other { get; }
   protected int Clicks { get; private set; }
   protected PointerPressedEventArgs? LastPress { get; private set; }
   protected Point LastPressPoint { get; private set; }

   static Button CreateButton(string text) => new() { Content = text, Width = 100, Height = 40 };
}
