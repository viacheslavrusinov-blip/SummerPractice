using System;
using System.IO;
using System.Linq;
using Xunit;
using FileSystemCommands;
using Metadata;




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

    [Fact]
    public void MetaData_()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        Program.Main(new[] { typeof(DirectorySizeCommand).Assembly.Location });
        var output = stringWriter.ToString();
        string expectedClass = "Класс DirectorySizeCommand:";
        string expectedMethod = "Метод Execute";
        string expectedAttr1 = "DisplayNameAttribute";
        string expectedAttr2 = "VersionAttribute";
        Assert.Contains(expectedClass, output);
        Assert.Contains(expectedMethod, output);
        Assert.Contains(expectedAttr1, output);
        Assert.Contains(expectedAttr2, output);
    }
}