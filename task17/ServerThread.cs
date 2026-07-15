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
        while (!_hardStopRequested)
        {
            if (queue.IsCompleted)
            {
                break;
            }

            
            if (queue.TryTake(out ICommand command, 100))
            {
                try
                {
                    command.Execute();
                }
                catch (Exception ex)
                {
                    exceptionHandler?.Handle(command, ex);
                }
            }
        }
    }
}