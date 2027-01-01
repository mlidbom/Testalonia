using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Testalonia.DesktopScenarios;

///<summary>The windows of a <see cref="DesktopScenario"/> while it is played, and the recording of their events and states.</summary>
public sealed class ScenarioContext(IDesktopUser user)
{
   static readonly Size InitialSize = new(400, 200);

   readonly StringBuilder _recording = new();
   readonly List<RecordedWindow> _windows = [];
   bool _isRecording;

   public IDesktopUser User { get; } = user;

   internal string Recording => _recording.ToString();

   ///<summary>Creates a window without showing it. Its events are recorded under <paramref name="name"/>. The windows that are created after it do not cover its title bar.</summary>
   public Window CreateWindow(string name, object? content = null) => CreateWindow(name, content, _ => new PixelPoint(100 + 30 * _windows.Count, 60 + 60 * _windows.Count));

   ///<summary>Creates a window without showing it. Its events are recorded under <paramref name="name"/>. <paramref name="getPosition"/> receives the bounds of the screen, and returns the initial position of the window.</summary>
   public Window CreateWindow(string name, object? content, Func<PixelRect, PixelPoint> getPosition)
   {
      var window = new Window { Title = name, WindowStartupLocation = WindowStartupLocation.Manual, Width = InitialSize.Width, Height = InitialSize.Height, Content = content };
      var initialPosition = getPosition(window.Screens.Primary!.Bounds);
      window.Position = initialPosition;
      _windows.Add(new RecordedWindow(window, initialPosition, InitialSize, Record));
      return window;
   }

   ///<summary>Creates and shows the initial windows of the scenario.</summary>
   public Window[] ShowWindows(params string[] names)
   {
      var windows = names.Select(it => CreateWindow(it)).ToArray();
      foreach(var window in windows)
      {
         window.Show();
         User.Wait();
      }

      return windows;
   }

   ///<summary>Creates and shows an initial window of the scenario, with the name A and with <paramref name="controls"/> in a vertical stack.</summary>
   internal Window ShowWindow(params Control[] controls)
   {
      var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = 100, Margin = new Thickness(10) };
      panel.Children.AddRange(controls);
      var window = CreateWindow("A", panel);
      window.Show();
      User.Wait();
      return window;
   }

   ///<summary>Executes <paramref name="action"/>, and records the resulting events and the final states of the windows. Events before the first call are not recorded.</summary>
   public void RunStep(string description, Action action)
   {
      _isRecording = true;
      _recording.Append(description).Append('\n');
      action();
      User.Wait();
      Record($"in the end: {DescribeWindows()}");
   }

   public void Record(string line)
   {
      if(_isRecording) _recording.Append("   ").Append(line).Append('\n');
   }

   internal void CloseWindows()
   {
      _isRecording = false;
      foreach(var window in _windows.Select(it => it.Window).Where(it => it.IsVisible).Reverse().ToList()) window.Close();
      User.Wait();
   }

   string DescribeWindows()
   {
      var shownWindows = _windows.Where(it => it.Window.IsVisible).ToList();
      if(shownWindows.Count == 0) return "no window is shown";
      var activeTitles = shownWindows.Where(it => it.Window.IsActive).Select(it => it.Window.Title).ToList();
      return string.Join("; ", [$"active: {(activeTitles.Count == 0 ? "none" : string.Join(" and ", activeTitles))}", ..shownWindows.Where(it => !it.HasInitialState).Select(it => it.Describe())]);
   }
}
