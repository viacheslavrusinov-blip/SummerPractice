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
    public readonly IScheduler scheduler;

    public ServerThread()
    {
        queue = new BlockingCollection<ICommand>();
        scheduler = new Scheduler();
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
            if (queue.IsCompleted && !scheduler.HasCommand())
            {
                break;
            }
            
            ICommand? currentCommand = null;

            try
            {
                if (scheduler.HasCommand())
                {
                    if (queue.TryTake(out currentCommand, 0))
                    {
                        ProcessCommand(currentCommand);
                    }
                    
                    currentCommand = scheduler.Select();
                    if (currentCommand != null)
                    {
                        ProcessCommand(currentCommand);
                    }
                }
                else
                {
                    if (queue.TryTake(out currentCommand, 100))
                    {
                        ProcessCommand(currentCommand);
                    }
                }
            }
            catch (Exception ex)
            {
                if (currentCommand != null)
                {
                    exceptionHandler?.Handle(currentCommand, ex);
                }                
            }
        }
    }
    private void ProcessCommand(ICommand command)
    {
        command.Execute();
        if (command is ILongCommand longCommand && !longCommand.IsCompleted)
        {
            scheduler.Add(command);
        }
    }
}