using System.Collections;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UnhandledExceptions;

public class When_the_application_throws_while_an_item_of_a_submenu_is_chosen : UnhandledExceptionSpecification
{
   readonly MenuItem _file = Read(() => new MenuItem { Header = "File", Items = { new MenuItem { Header = "Open" } } });
   readonly IMenu _menuBar;

   public When_the_application_throws_while_an_item_of_a_submenu_is_chosen() => _menuBar = Desktop.GetMenu(ShowControl("Document", () => new Menu { Items = { _file } }));

   [XF] public void after_the_submenu_was_opened_choosing_throws_the_exception_of_the_application_itself()
   {
      var submenuTexts = new TextsThatRunAnActionWhenRead(["Open"], () => ThrowInApplication(new NotSupportedException("from the application")));
      Invoking(() => _menuBar.Choose("File", submenuTexts)).Must().Throw<NotSupportedException>().Which.Message.Must().Be("from the application");
   }

   ///<summary>
   /// Runs <paramref name="onRead"/> when <see cref="IMenu.Choose"/> reads the text of the item in the submenu, which it does after it has opened the submenu.<br/>
   /// So the application always throws between two clicks, and not only when the threads happen to run in that order.
   ///</summary>
   sealed class TextsThatRunAnActionWhenRead(IReadOnlyList<string> texts, Action onRead) : IReadOnlyList<string>
   {
      public int Count => texts.Count;

      public string this[int index]
      {
         get
         {
            onRead();
            return texts[index];
         }
      }

      public IEnumerator<string> GetEnumerator() => texts.GetEnumerator();

      IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
   }
}
