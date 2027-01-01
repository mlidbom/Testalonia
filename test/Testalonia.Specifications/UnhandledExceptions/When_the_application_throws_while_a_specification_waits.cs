using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Testalonia.Specifications.UnhandledExceptions;

public class When_the_application_throws_while_a_specification_waits : UnhandledExceptionSpecification
{
   [XF] public void the_wait_throws_the_same_exception() => Invoking(() =>
   {
      Desktop.Run(ThrowAfterDelay);
      Desktop.WaitUntil(() => false, "something that never happens", TimeSpan.FromSeconds(5));
   }).Must().Throw<NotSupportedException>().Which.Message.Must().Be("from the application");
}
