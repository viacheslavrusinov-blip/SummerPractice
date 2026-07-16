using System.Collections.Generic;
using System.Threading;
using Xunit;
using task17; 

namespace task17tests;

public class ServerThreadTests
{
    [Fact]
    public void ServerThread_ShouldExecute_AllFiveCommandsThreeTimes_WithSoftStop()
    {
        var server = new ServerThread();
        for (int i = 1; i <= 5; i++)
        {
            server.queue.Add(new TestCommand(i));
        }
        server.queue.Add(new SoftStopCommand(server));
        
        bool finishedOnTime = server.thread.Join(2000);
        Assert.True(finishedOnTime);
    }

    [Fact]
    public void ServerThread_ShouldInterrupt_Immediately_WithHardStop()
    {
        var server = new ServerThread();
        for (int i = 1; i <= 5; i++)
        {
            server.queue.Add(new TestCommand(i));
        }
        Thread.Sleep(5);
        server.queue.Add(new HardStopCommand(server));
        bool finishedOnTime = server.thread.Join(1000);
        Assert.True(finishedOnTime);
    }
}