using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Embedding;
using Compze.Must;
using Compze.xUnitBDD;

namespace Testalonia.Specifications.Reading;

public class When_a_user_reads_the_texts_of_a_control : DesktopSpecification
{
   static StackPanel CreatePanel(params Control[] children)
   {
      var panel = new StackPanel();
      panel.Children.AddRange(children);
      return panel;
   }

   static IReadOnlyList<string> ReadTexts(Func<Control> create) => Desktop.GetDisplayedTexts(ShowControl("The document", create));

   [XF] public void they_are_in_the_order_of_the_visual_tree() =>
      ReadTexts(() => CreatePanel(new TextBlock { Text = "Discard changes?" }, new Button { Content = "Discard" }, CreatePanel(new TextBlock { Text = "neko" }, new TextBlock { Text = "cat" })))
        .Must().SequenceEqual(["Discard changes?", "Discard", "neko", "cat"]);

   [XF] public void a_text_block_displays_its_own_text() => ReadTexts(() => new TextBlock { Text = "Saved" }).Must().SequenceEqual(["Saved"]);

   [XF] public void a_text_of_several_inlines_is_one_text() =>
      ReadTexts(() => new TextBlock { Inlines = [new Run("88 "), new Bold { Inlines = { new Run("notes") } }, new Run(" found")] }).Must().SequenceEqual(["88 notes found"]);

   [XF] public void the_marker_of_an_access_key_is_not_part_of_the_text() => ReadTexts(() => new Button { Content = "_Save" }).Must().SequenceEqual(["Save"]);

   [XF] public void white_space_around_a_text_is_not_part_of_it_and_an_empty_text_is_omitted() =>
      ReadTexts(() => CreatePanel(new TextBlock { Text = " a\n" }, new TextBlock(), new TextBlock { Text = " " }, new TextBlock { Text = "b" })).Must().SequenceEqual(["a", "b"]);

   [XF] public void a_control_without_text_displays_none() => ReadTexts(() => new Border()).Must().BeEmpty();

   [XF] public void hidden_texts_are_not_included() =>
      ReadTexts(() => CreatePanel(new TextBlock { Text = "shown" }, new TextBlock { Text = "hidden", IsVisible = false }, new Border { IsVisible = false, Child = new TextBlock { Text = "in a hidden border" } }))
        .Must().SequenceEqual(["shown"]);

   [XF] public void texts_that_are_scrolled_out_of_view_are_included() =>
      ReadTexts(() => new ScrollViewer { Height = 50, Content = CreatePanel(new TextBlock { Text = "top", Height = 200 }, new TextBlock { Text = "bottom" }) }).Must().SequenceEqual(["top", "bottom"]);

   [XF] public void a_text_box_displays_its_placeholder_until_something_is_typed_which_is_not_included()
   {
      var box = ShowControl("The document", () => new TextBox { PlaceholderText = "Search" });
      var before = Desktop.GetDisplayedTexts(box);
      Mouse.Click(box);
      Keyboard.Type("cat");
      (Before: string.Join(", ", before), After: string.Join(", ", Desktop.GetDisplayedTexts(box))).Must().Be(("Search", ""));
   }

   [XF] public void a_change_that_the_application_has_just_made_is_included()
   {
      var button = ShowControl("The document", () => new Button { Content = "Save" });
      Desktop.Run(() => button.Content = "Saved");
      Desktop.GetDisplayedTexts(button).Must().SequenceEqual(["Saved"]);
   }

   [XF] public void they_can_be_read_while_waiting()
   {
      var button = ShowControl("The document", () => new Button { Content = "Save" });
      Desktop.Run(() => button.Click += async (_, _) =>
      {
         await Task.Delay(20);
         button.Content = "Saved";
      });
      Mouse.Click(button);
      Desktop.WaitUntil(() => Desktop.GetDisplayedTexts(button).Contains("Saved"), "the button displayed Saved");
   }

   [XF] public void a_control_that_is_in_no_window_displays_none() => Desktop.GetDisplayedTexts(Desktop.Run(() => new TextBlock { Text = "Saved" })).Must().BeEmpty();

   ///<summary>As an editor that an IDE shows in its own window, which is not an Avalonia <see cref="Window"/>.</summary>
   [XF] public void a_control_that_is_embedded_in_the_window_of_another_program_displays_its_texts()
   {
      var root = Desktop.Run(() => new EmbeddableControlRoot(new Window().PlatformImpl!) { Content = new Button { Content = "Save" } });
      Desktop.Run(root.Prepare);
      Desktop.GetDisplayedTexts(root).Must().SequenceEqual(["Save"]);
      Desktop.Run(root.Dispose);
   }

   public class of_a_window : When_a_user_reads_the_texts_of_a_control
   {
      readonly Window _window = Show("The title", () => new Button { Content = "Save" });

      [XF] public void its_title_is_not_included() => Desktop.GetDisplayedTexts(_window).Must().SequenceEqual(["Save"]);

      [XF] public void there_are_none_while_the_window_is_minimized()
      {
         Desktop.GetFrame(_window).ClickMinimizeButton();
         Desktop.GetDisplayedTexts(_window).Must().BeEmpty();
      }

      [XF] public void there_are_none_after_the_window_is_closed()
      {
         Desktop.GetFrame(_window).ClickCloseButton();
         Desktop.GetDisplayedTexts(_window).Must().BeEmpty();
      }

      [XF] public void they_are_included_when_another_window_covers_it()
      {
         Show("In front");
         Desktop.GetDisplayedTexts(_window).Must().SequenceEqual(["Save"]);
      }

      public class with_a_tooltip_open : of_a_window
      {
         public with_a_tooltip_open()
         {
            var button = Read(() => (Button)_window.Content!);
            Desktop.Run(() => ToolTip.SetTip(button, CreatePanel(new TextBlock { Text = "Saves the document" }, new TextBlock { Text = "Ctrl+S" })));
            Mouse.Hover(button);
         }

         [XF] public void the_tooltip_is_not_part_of_the_window() => Desktop.GetDisplayedTexts(_window).Must().SequenceEqual(["Save"]);
         [XF] public void the_texts_of_the_tooltip_are_those_of_its_top_level() => Desktop.GetDisplayedTexts(Desktop.TopLevels[0]).Must().SequenceEqual(["Saves the document", "Ctrl+S"]);
      }
   }
}
