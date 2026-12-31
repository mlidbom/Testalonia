using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Finding;

public class When_a_person_looks_for_a_control_that_is_in_another_of_its_kind : FindingSpecification
{
   public When_a_person_looks_for_a_control_that_is_in_another_of_its_kind() => Show("Tree", () => new TreeView
   {
      ItemsSource = new[] { new Node("Fruit", new Node("Apple"), new Node("Pear")) },
      ItemTemplate = new FuncTreeDataTemplate<Node>((node, _) => new TextBlock { Text = node.Name }, node => node.Children)
   });

   sealed record Node(string Name, params IReadOnlyList<Node> Children);

   [XF] public void each_is_found_only_by_its_own_text()
   {
      var fruit = Desktop.Find<TreeViewItem>("Fruit");
      Desktop.Run(() => fruit.IsExpanded = true);
      var apple = Desktop.Find<TreeViewItem>("Apple");
      Desktop.Find<TreeViewItem>("Fruit").Must().ReferenceEqual(fruit);
      Read(() => ((Node)apple.DataContext!).Name).Must().Be("Apple");
   }
}
