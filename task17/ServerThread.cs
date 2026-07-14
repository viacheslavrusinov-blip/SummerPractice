using System;
using System.Collections.Concurrent;
using System.Threading;
namespace task17;

public class ServerThread
{
    public readonly BlockingCollection<ICommand> queue;
    public readonly Thread thread;
    public readonly IExceptionHandler? exceptionHandler;
    private volatile bool _hardStopRequested;
    public ServerThread()
    {
        queue = new BlockingCollection<ICommand>();
        thread = new Thread(RunServerThread);
        thread.Start();

    }

    
    public void HardStop()
    {
        _hardStopRequested = true;
    }

    public void SoftStop()
    {
        queue.CompleteAdding();
    }

    public void RunServerThread()
    {
        try
        {
            foreach (var command in queue.GetConsumingEnumerable())
            {
                try
                {
                    command.Execute();
                }
                catch (Exception ex)
                {
                    exceptionHandler?.Handle(command, ex);
                }
                if (_hardStopRequested)
                {
                    break;
                }
            }
        }
        catch (ThreadInterruptedException)
        {
            Console.WriteLine("Поток был прерван");
        }
    }
}