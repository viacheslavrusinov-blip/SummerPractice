using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Metadata;

public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Путь не задан");
            return;
        }
        string pathtoDLL = args[0];
        if (!File.Exists(pathtoDLL))
        {
            Console.WriteLine("Файл не найден");
            return;
        }
        else
        {
            Assembly assembly = Assembly.LoadFrom(pathtoDLL);
            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {
                if (type.IsClass)
                {
                    Console.WriteLine($"Класс {type.Name}: ");
                    var attributes = type.GetCustomAttributes();
                    foreach (var attribute in attributes)
                    {
                        Console.WriteLine($"{attribute.GetType().Name}");

                    }

                    Console.WriteLine("Методы: ");
                    foreach (var method in type.GetMethods())
                    {
                        Console.WriteLine($"Метод {method.Name}");
                        var methodAttributes = method.GetCustomAttributes();
                        var methodParameters = method.GetParameters();
                        foreach (ParameterInfo parameter in methodParameters)
                        {
                            Console.WriteLine($"Параметр: {parameter}");
                        }

                        foreach (Attribute attribute in methodAttributes)
                        {
                            var methodattribute = attribute.GetType().Name;
                            Console.WriteLine($"Аттрибут ({method.Name}): {methodattribute}");
                        }   
                    }
                    
                    foreach (var constructor in type.GetConstructors())
                    {
                        var constructorParameters = constructor.GetParameters();
                        var constructorAttributes = constructor.GetCustomAttributes();
                        foreach (ParameterInfo parameter in constructorParameters)
                        {
                            Console.WriteLine($"Параметр: {parameter}");
                        }
                        foreach (Attribute attribute in constructorAttributes)
                        {
                            var constructorAttribute = attribute.GetType().Name;
                            Console.WriteLine($"Аттрибут: {constructor.Name}: {constructorAttribute}");
                        }
                    }


                }
            }

        }
    }
}