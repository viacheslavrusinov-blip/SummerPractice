using CommandRunner;
using task10;

namespace task10tests;

public class UnitTest1
{
    [Fact]
    public void LoadPluign_ShouldPrintSuccessMessages()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        CommandRunner.Program.Main([]);
        string output = stringWriter.ToString();
        Assert.Contains("PluginA", output);
        Assert.Contains("PluginB", output);
        Assert.Contains("PluginC", output);
    }

    [Fact]
    public void TestName()
    {
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        CommandRunner.Program.Main(["UserPath"]);
        string output = stringWriter.ToString();
        Assert.Contains("Директория не найдена", output);
    }
}
