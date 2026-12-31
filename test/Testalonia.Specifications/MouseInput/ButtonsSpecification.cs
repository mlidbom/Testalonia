using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace Testalonia.Specifications.MouseInput;

///<summary>A window with two buttons, one below the other, and a record of what the mouse does to the first.</summary>
public abstract class ButtonsSpecification : DesktopSpecification
{
   protected ButtonsSpecification()
   {
      Window = Show("Buttons", () => new StackPanel { Name = "Toolbar", HorizontalAlignment = HorizontalAlignment.Left, Children = { new Button { Content = "Save", Width = 100, Height = 40 }, new Button { Content = "Other", Width = 100, Height = 40 } } });
      Panel = Read(() => (StackPanel)Window.Content!);
      Save = Read(() => (Button)Panel.Children[0]);
      Other = Read(() => (Button)Panel.Children[1]);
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
   protected Avalonia.Point LastPressPoint { get; private set; }
}
