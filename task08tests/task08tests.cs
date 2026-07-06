using System;
using System.IO;
using System.Linq;
using Xunit;
using FileSystemCommands;




namespace task08tests;

public class FileSystemCommandsTests
{
    [Fact]
    public void DirectorySizeCommand_ShouldCalculateSize()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir");
        Directory.CreateDirectory(testDir);
        File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
        File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

        var command = new DirectorySizeCommand(testDir);
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        command.Execute();
        string consoleOutput = stringWriter.ToString().Trim();
        Assert.Contains(testDir, consoleOutput);
        Assert.Contains("10", consoleOutput);
        Directory.Delete(testDir, true);
    }

    [Fact]
    public void FindFilesCommand_ShouldFindMatchingFiles()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir2");
        if (Directory.Exists(testDir)) Directory.Delete(testDir, true);
        Directory.CreateDirectory(testDir);
        
        File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
        File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");

        var command = new FindFilesCommand(testDir, "*.txt");
        
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        
        command.Execute();

        string consoleOutput = stringWriter.ToString().Trim();
        Assert.Contains("file1.txt", consoleOutput);
        Assert.DoesNotContain("file2.log", consoleOutput);
        
        Directory.Delete(testDir, true);
    }
}