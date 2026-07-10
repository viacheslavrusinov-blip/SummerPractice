using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CommandLib;

namespace CommandRunner;

public class CommandRunner
{
    public static void Main()
    {
        string pathToDLL = Path.Combine(AppContext.BaseDirectory, "FileSystemCommands.dll");
        if (!File.Exists(pathToDLL))
        {
            Console.WriteLine("Ошибка: dll файл не найден");
            return;
        }
        Assembly assembly = Assembly.LoadFrom(pathToDLL);
        Type[] types = assembly.GetTypes();
        foreach (Type type in types)
        {
            if (typeof(ICommand).IsAssignableFrom(type))
            {
                if (type.Name == "DirectorySizeCommand")
                {
                    var testDir = Path.Combine(Path.GetTempPath(), "TestDir_Size");
                    if (Directory.Exists(testDir)) Directory.Delete(testDir, true);
                    Directory.CreateDirectory(testDir);

                    File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
                    File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

                    var instance = (ICommand)Activator.CreateInstance(type, testDir);
                    instance.Execute();

                    Directory.Delete(testDir, true);
                }            
                else if (type.Name == "FindFilesCommand")
                {
                    var testDir = Path.Combine(Path.GetTempPath(), "TestDir_Find");
                    if (Directory.Exists(testDir)) Directory.Delete(testDir, true);
                    Directory.CreateDirectory(testDir);

                    File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Text");
                    File.WriteAllText(Path.Combine(testDir, "test2.log"), "Log");

                    var instance = (ICommand)Activator.CreateInstance(type, testDir, "*.txt");
                    instance.Execute();

                    Directory.Delete(testDir, true);
                }     
            }
        }

    }
}