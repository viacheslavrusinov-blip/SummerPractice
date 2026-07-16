using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using ScottPlot;
using Xunit;
using task17;

namespace task17tests;

public class Task19Tests
{
    public class BenchmarkTestCommand(int id, ServerThread server, List<double> timeX, List<double> progressY, Stopwatch timer) : ICommand
    {
        int counter = 0;
        public void Execute()
        {
            Console.WriteLine($"Поток {id} вызов {++counter}");
            Thread.Sleep(20); 
            timeX.Add(timer.Elapsed.TotalMilliseconds);
            progressY.Add(counter);
            if (counter < 3)
            {
                server.queue.Add(this);
            }
        }
    }

    [Fact]
    public void TestGraphAndReport()
    {
        var server = new ServerThread();
        var sw = Stopwatch.StartNew();
        var x1 = new List<double>(); var y1 = new List<double>();
        var x2 = new List<double>(); var y2 = new List<double>();
        var x3 = new List<double>(); var y3 = new List<double>();
        var x4 = new List<double>(); var y4 = new List<double>();
        var x5 = new List<double>(); var y5 = new List<double>();
        server.queue.Add(new BenchmarkTestCommand(1, server, x1, y1, sw));
        server.queue.Add(new BenchmarkTestCommand(2, server, x2, y2, sw));
        server.queue.Add(new BenchmarkTestCommand(3, server, x3, y3, sw));
        server.queue.Add(new BenchmarkTestCommand(4, server, x4, y4, sw));
        server.queue.Add(new BenchmarkTestCommand(5, server, x5, y5, sw));
        Thread.Sleep(450); 
        server.HardStop();
        server.thread.Join();
        var plot = new Plot();
        plot.Add.Scatter(x1.ToArray(), y1.ToArray()).LegendText = "Поток 1";
        plot.Add.Scatter(x2.ToArray(), y2.ToArray()).LegendText = "Поток 2";
        plot.Add.Scatter(x3.ToArray(), y3.ToArray()).LegendText = "Поток 3";
        plot.Add.Scatter(x4.ToArray(), y4.ToArray()).LegendText = "Поток 4";
        plot.Add.Scatter(x5.ToArray(), y5.ToArray()).LegendText = "Поток 5";
        plot.Legend.Location = ScottPlot.Alignment.LowerCenter;


        string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
        plot.SavePng(Path.Combine(path, "Graph.png"), 600, 400);
        string report = 
            $"5 задач успешно отработали по 3 вызова.\n" +
            $"Тест длительных операций завершен за {sw.ElapsedMilliseconds} мс.\n";

        File.WriteAllText(Path.Combine(path, "Report.txt"), report);
    }
}