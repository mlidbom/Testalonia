using Avalonia;
using Avalonia.Controls;
using Testalonia.DesktopScenarios;

namespace Testalonia.Specifications;

///<summary>A specification of what happens on a desktop. All of them share one, since a process can have only one, and each starts with no window on it.</summary>
public abstract class DesktopSpecification : IDisposable
{
   protected static string PicturesFolder { get; } = Path.Combine(AppContext.BaseDirectory, "DesktopPictures", "Of the specifications");

   protected static IDesktop Desktop { get; } = IDesktop.Start(() => AppBuilder.Configure<ScenarioApplication>().UseSkia(), new DesktopOptions { PicturesFolder = PicturesFolder });

   ///<summary>
   /// With a static constructor, the desktop is started before the first specification runs. Without it, only the first use of <see cref="Desktop"/> starts it, and in a specification that uses<br/>
   /// Avalonia's Dispatcher.UIThread before that, Avalonia takes the thread of the specification for the UI thread.
   ///</summary>
   static DesktopSpecification() {}

   protected static IMouse Mouse => Desktop.Mouse;
   protected static IKeyboard Keyboard => Desktop.Keyboard;

   ///<summary>Shows a window with <paramref name="createContent"/>, which runs on the UI thread, at the upper left corner of the screen unless <paramref name="position"/> says otherwise.</summary>
   protected static Window Show(string title, Func<Control?>? createContent = null, PixelPoint position = default) => Desktop.Run(() =>
   {
      var window = new Window { Title = title, Width = 400, Height = 300, Position = position, Content = createContent?.Invoke() };
      window.Show();
      return window;
   });

   ///<summary>Shows a window with the control that <paramref name="create"/> returns, and returns the control.</summary>
   protected static TControl ShowControl<TControl>(string title, Func<TControl> create, PixelPoint position = default) where TControl : Control
   {
      TControl? control = null;
      Show(title, () => control = create(), position);
      return control!;
   }

   protected static TResult Read<TResult>(Func<TResult> read) => Desktop.Run(read);

   public virtual void Dispose() => Desktop.CloseAllWindows();
}
