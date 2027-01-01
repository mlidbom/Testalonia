using Avalonia;
using Avalonia.Controls;
using Testalonia.DesktopScenarios;

namespace Testalonia.Specifications;

///<summary>A specification that uses a desktop. All specifications share one desktop, because a process can have only one. Each specification starts without windows.</summary>
public abstract class DesktopSpecification : IDisposable
{
   protected static string ScreenshotsFolder { get; } = Path.Combine(AppContext.BaseDirectory, "DesktopScreenshots", "Specifications");

   protected static IDesktop Desktop { get; } = IDesktop.Start(() => AppBuilder.Configure<ScenarioApplication>().UseSkia(), new DesktopOptions { ScreenshotsFolder = ScreenshotsFolder });

   ///<summary>
   /// With a static constructor, the desktop is started before the first specification runs. Without it, only the first use of <see cref="Desktop"/> starts it. If a specification<br/>
   /// uses Avalonia's Dispatcher.UIThread before that, Avalonia uses the thread of the specification as the UI thread.
   ///</summary>
   static DesktopSpecification() {}

   protected static IMouse Mouse => Desktop.Mouse;
   protected static IKeyboard Keyboard => Desktop.Keyboard;

   ///<summary>Shows a window at <paramref name="position"/>, by default the upper left corner of the screen. <paramref name="createContent"/> creates its content, and is called on the UI thread.</summary>
   protected static Window Show(string title, Func<Control?>? createContent = null, PixelPoint position = default) => Desktop.Run(() =>
   {
      var window = new Window { Title = title, Width = 400, Height = 300, Position = position, Content = createContent?.Invoke() };
      window.Show();
      return window;
   });

   ///<summary>Shows a window that contains the control that <paramref name="create"/> returns, and returns the control.</summary>
   protected static TControl ShowControl<TControl>(string title, Func<TControl> create, PixelPoint position = default) where TControl : Control
   {
      TControl? control = null;
      Show(title, () => control = create(), position);
      return control!;
   }

   protected static TResult Read<TResult>(Func<TResult> read) => Desktop.Run(read);

   ///<summary>Waits, because Avalonia itself refers to some controls until its timers have elapsed: for example, to a pressed control until the time has elapsed after which a press becomes a hold gesture.</summary>
   protected static void WaitUntilGarbageCollected(WeakReference reference, string description) => Desktop.WaitUntil(() =>
   {
      GC.Collect();
      return !reference.IsAlive;
   }, $"{description} was garbage collected", TimeSpan.FromSeconds(5));

   public virtual void Dispose() => Desktop.CloseAllWindows();
}
