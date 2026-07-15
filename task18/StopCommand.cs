namespace task17;

public class HardStopCommand : ICommand
{
    private readonly ServerThread _server;

    public HardStopCommand(ServerThread server)
    {
        _server = server;
    }

    public void Execute()
    {
        if (Thread.CurrentThread.ManagedThreadId != _server.thread.ManagedThreadId)
        {
            throw new InvalidOperationException("HardStop не может быть использован не в своем потоке.");
        }
        _server.HardStop();
    }
}

public class SoftStopCommand : ICommand
{
    private readonly ServerThread _server;
    public SoftStopCommand(ServerThread server)
    {
        _server = server;
    }

    public void Execute()
    {
        if (Thread.CurrentThread.ManagedThreadId != _server.thread.ManagedThreadId)
        {
            throw new InvalidOperationException("SoftStop не может быть использован не в своем потоке.");
        }

        _server.SoftStop();
    }
}