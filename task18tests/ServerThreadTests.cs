using System;
using System.Collections.Generic;
using Xunit;
using task17;

namespace task17tests 
{
    public class ServerThreadTests
    {
        private class TestFastCommand : ICommand
        {
            public bool IsExecuted { get; private set; }
            
            public void Execute()
            {
                IsExecuted = true;
            }
        }
        private class TestLongCommand : ICommand
        {
            private readonly IScheduler _scheduler;
            private readonly Action _onExecute;
            
            public int TargetSteps { get; }
            public int CurrentStep { get; private set; }

            public TestLongCommand(IScheduler scheduler, int targetSteps, Action onExecute = null)
            {
                _scheduler = scheduler;
                TargetSteps = targetSteps;
                _onExecute = onExecute;
  
            }

            public void Execute()
            {
                if (CurrentStep < TargetSteps)
                {
                    CurrentStep++;
                    _onExecute?.Invoke(); 
                    if (CurrentStep < TargetSteps)
                    {
                        _scheduler.Add(this);
                    }
                }
            }
        }

        [Fact]
        public void ServerThread_ShouldExecute_FastCommand()
        {
            var server = new ServerThread();
            var fastCommand = new TestFastCommand();
            server.queue.Add(fastCommand);
            server.SoftStop();
            server.thread.Join();
            Assert.True(fastCommand.IsExecuted);
        }

        [Fact]
        public void ServerThread_ShouldExecute_LongCommand_ToTheEnd()
        {
            var server = new ServerThread();
            int requiredSteps = 5;
            var longCommand = new TestLongCommand(server.scheduler, requiredSteps);
            server.queue.Add(longCommand);
            server.SoftStop();
            server.thread.Join();
            Assert.Equal(requiredSteps, longCommand.CurrentStep);
        }

        [Fact]
        public void ServerThread_ShouldAlternate_LongCommands_RoundRobin()
        {
            var server = new ServerThread();
            var testExecutionLogs = new List<string>();
            var cmdA = new TestLongCommand(server.scheduler, 3, () => testExecutionLogs.Add("A"));
            var cmdB = new TestLongCommand(server.scheduler, 3, () => testExecutionLogs.Add("B"));
            server.queue.Add(cmdA);
            server.queue.Add(cmdB);

            server.SoftStop();
            server.thread.Join();
            Assert.Equal(6, testExecutionLogs.Count);
            for (int i = 0; i < testExecutionLogs.Count - 1; i++)
            {
                Assert.NotEqual(testExecutionLogs[i], testExecutionLogs[i + 1]);
            }
        }
    }
}