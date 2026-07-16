using System;
using System.Collections.Generic;
using Xunit;
using task17;

namespace task17tests;

public class ServerThreadTests
{
    private class TestFastCommand : ICommand
    {
        public bool IsExecuted { get; private set; }
        public void Execute() => IsExecuted = true;
    }

    private class TestLongCommand : ILongCommand
    {
        private int _currentStep = 0;
        private readonly int _targetSteps;
        private readonly Action? _onExecute;

        public TestLongCommand(int targetSteps, Action? onExecute = null)
        {
            _targetSteps = targetSteps;
            _onExecute = onExecute;
        }

        public bool IsCompleted => _currentStep >= _targetSteps;

        public void Execute()
        {
            if (!IsCompleted)
            {
                _currentStep++;
                _onExecute?.Invoke();
            }
        }
    }

    [Fact]
    public void ServerThread_ShouldExecute_FastCommand()
    {
        var server = new ServerThread();
        var command = new TestFastCommand();

        server.queue.Add(command);
        server.SoftStop();
        server.thread.Join();

        Assert.True(command.IsExecuted);
    }

    [Fact]
    public void ServerThread_ShouldExecute_LongCommand_ToCompletion()
    {
        var server = new ServerThread();
        var Commandlog = new List<string>();
        var longCommand = new TestLongCommand(5, () => Commandlog.Add("X"));

        server.queue.Add(longCommand);
        server.SoftStop();
        server.thread.Join();

        Assert.True(longCommand.IsCompleted);
        Assert.Equal(5, Commandlog.Count);
    }

    [Fact]
    public void ServerThread_ShouldAlternate_RoundRobin()
    {
        var server = new ServerThread();
        var Commandlog = new List<string>();

        var cmdA = new TestLongCommand(3, () => Commandlog.Add("A"));
        var cmdB = new TestLongCommand(3, () => Commandlog.Add("B"));

        server.queue.Add(cmdA);
        server.queue.Add(cmdB);
        server.SoftStop();
        server.thread.Join();

        Assert.Equal(6, Commandlog.Count);
        for (int i = 0; i < Commandlog.Count - 1; i++)
        {
            Assert.NotEqual(Commandlog[i], Commandlog[i + 1]);
        }
    }
}