using System;
using System.IO;
using System.Runtime.Loader;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace task11;

public static class CalculatorGenerator
{
    public static ICalculator CreateCalculator(string classCode)
    {
        string finalCode = classCode.Replace(
            "public class Calculator", 
            "public class Calculator : task11.ICalculator");

        var syntaxTree = CSharpSyntaxTree.ParseText(finalCode);
        var references = new MetadataReference[]
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(ICalculator).Assembly.Location),
            MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location)
        };

        var compilation = CSharpCompilation.Create($"Calculator{Guid.NewGuid()}",
            new[] { syntaxTree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var memoryStream = new MemoryStream();
        var emitResult = compilation.Emit(memoryStream);

        if (!emitResult.Success)
        {
            throw new InvalidOperationException($"Ошибка компиляции");
        }

        memoryStream.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(memoryStream.ToArray());
        var type = assembly.GetType("Calculator");

        if (type == null)
            throw new InvalidOperationException("Класс Calculator не найден.");
        return (ICalculator)Activator.CreateInstance(type)!;
    }
}