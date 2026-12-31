using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Testalonia.DesktopScenarios;

///<summary>The windows of a <see cref="DesktopScenario"/> while it is played, and the record of what happens to them.</summary>
public sealed class ScenarioStage(IPerson person)
{
   static readonly Size StartSize = new(400, 200);

   readonly StringBuilder _recording = new();
   readonly List<RecordedWindow> _windows = [];
   bool _isRecording;

   public IPerson Person { get; } = person;

   internal string Recording => _recording.ToString();

   ///<summary>A window that isn't shown yet. All that happens to it is recorded under <paramref name="name"/>. Its title bar isn't covered by the windows created after it.</summary>
   public Window CreateWindow(string name, object? content = null)
   {
      var startPosition = new PixelPoint(100 + 30 * _windows.Count, 60 + 60 * _windows.Count);
      var window = new Window { Title = name, Position = startPosition, WindowStartupLocation = WindowStartupLocation.Manual, Width = StartSize.Width, Height = StartSize.Height, Content = content };
      _windows.Add(new RecordedWindow(window, startPosition, StartSize, Record));
      return window;
   }

   ///<summary>Shows windows that the scenario starts with.</summary>
   public Window[] Show(params string[] names)
   {
      var windows = names.Select(it => CreateWindow(it)).ToArray();
      foreach(var window in windows)
      {
         window.Show();
         Person.Wait();
      }

      return windows;
   }

   ///<summary>Shows a window named A that the scenario starts with, with <paramref name="controls"/> below each other.</summary>
   internal Window ShowWindowWith(params Control[] controls)
   {
      var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = 100, Margin = new Thickness(10) };
      panel.Children.AddRange(controls);
      var window = CreateWindow("A", panel);
      window.Show();
      Person.Wait();
      return window;
   }

   ///<summary>Does something, and records what happens because of it, and how the windows are afterwards. What happens before the first time isn't recorded.</summary>
   public void Do(string description, Action action)
   {
      _isRecording = true;
      _recording.Append(description).Append('\n');
      action();
      Person.Wait();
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
      Person.Wait();
   }

   string DescribeWindows()
   {
      var shown = _windows.Where(it => it.Window.IsVisible).ToList();
      if(shown.Count == 0) return "no window is shown";
      var active = shown.Where(it => it.Window.IsActive).Select(it => it.Window.Title).ToList();
      return string.Join("; ", [$"active: {(active.Count == 0 ? "none" : string.Join(" and ", active))}", ..shown.Where(it => !it.IsAsAtStart).Select(it => it.Describe())]);
   }
}
