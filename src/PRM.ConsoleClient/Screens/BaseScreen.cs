using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens;

public abstract class BaseScreen
{
    protected void Wait(string message = "Press any key to continue...")
    {
        ConsoleHelper.Wait(message);
    }
}
