using System;
using System.Collections.Concurrent;
using System.Threading;
using Xunit;
using task17;

namespace task17tests;

public class ServerThreadTests
{
    private class CounterCommand : ICommand
    {
        public int FunctionCalls = 0;
        public void Execute()
        {
            FunctionCalls++;
        }
    }

    [Fact]
    public void HardStop_ShouldStopImmediately()
    {
        var server = new ServerThread();
        var myCommand = new CounterCommand();
        server.queue.Add(new HardStopCommand(server));
        server.queue.Add(myCommand);
        server.thread.Join();
        Assert.Equal(0, myCommand.FunctionCalls);
    }

    [Fact]
    public void SoftStop_ShouldExecuteAllCommands()
    {
        var server = new ServerThread();
        var myCommand = new CounterCommand();
        server.queue.Add(myCommand);
        server.queue.Add(myCommand);
        server.queue.Add(new SoftStopCommand(server));
        server.thread.Join();
        Assert.Equal(2, myCommand.FunctionCalls);
    }


    [Fact]
public void StopCommands_ExecutedOutsideServerThread_ThrowException()
{
    var server = new ServerThread();
    var hardStop = new HardStopCommand(server);
    var softStop = new SoftStopCommand(server);
    Assert.Throws<InvalidOperationException>(() => hardStop.Execute());
    Assert.Throws<InvalidOperationException>(() => softStop.Execute());
    server.queue.Add(new HardStopCommand(server));
    server.thread.Join();
}
}
