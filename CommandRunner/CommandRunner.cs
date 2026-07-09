using System;
using System.Reflection;
using System.Collections.Generic;
using System.IO;
using task10;
namespace CommandRunner;

public class Program
{
    public static void Main(string[] userPath)
    {
        string pathToDirectory;

        if (userPath.Length > 0)
        {
            pathToDirectory = userPath[0];
        }
        else
        {
            pathToDirectory = AppContext.BaseDirectory;
        }
        if (!Directory.Exists(pathToDirectory))
        {
            Console.WriteLine("Директория не найдена");
            return;
        }
        string[] dllFiles = Directory.GetFiles(pathToDirectory, "*.dll");
        if (dllFiles.Length == 0)
            Console.WriteLine($"Ошибка: в {pathToDirectory} не существует dll файлов");
        var allPlugins = new List<Type>();
        var inDegree = new Dictionary<Type, int>();
        var graph = new Dictionary<string, List<Type>>();
        foreach (var dll in dllFiles)
        {
            
            Assembly assembly = Assembly.LoadFrom(dll);
            Type[] types = assembly.GetTypes();

            

            foreach (var type in types)
            {
                if (type.IsClass && !type.IsAbstract && typeof(ICommand).IsAssignableFrom(type))
                {
                    var attr = type.GetCustomAttribute<PluginLoadAttribute>();
                    if (attr == null) continue;
                    allPlugins.Add(type);
                    inDegree[type] = attr.Dependencies.Length;
                    foreach (var dep in attr.Dependencies)
                    {
                        if (!graph.ContainsKey(dep))
                            graph[dep] = new List<Type>();   
                        graph[dep].Add(type);
                    }
                }

            }

            

        }

        var queue = new Queue<Type>();
        foreach (var plugin in allPlugins)
        {
            if (inDegree[plugin] == 0)
            {
                queue.Enqueue(plugin);
            }
        }
        var executedPlugins = new List<string>();

        while (queue.Count > 0)
        {
            Type current = queue.Dequeue();
            var instance = (ICommand)Activator.CreateInstance(current)!;
            instance.Execute();
            executedPlugins.Add(current.Name);
            if (graph.TryGetValue(current.Name, out var dependents))
            {
                foreach (var dep in dependents)
                {
                    inDegree[dep]--;
                    if (inDegree[dep] == 0)
                    {
                        queue.Enqueue(dep);
                    }
                }
            }
        }
        if (executedPlugins.Count < allPlugins.Count)
        {
            var unresolved = new List<string>();
            foreach (var plugin in allPlugins)
            {
                if (inDegree[plugin] > 0)
                {
                    unresolved.Add(plugin.Name);
                }
            }
            
            string unresolvedNames = string.Join(", ", unresolved);
            Console.WriteLine($"Существует циклическая зависимость");
        }
    }
}