using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using ScottPlot;
using Xunit;
using task17;

namespace task17tests;

public class BenchmarkTests
{
    private class SimpleTask : ILongCommand
    {
        public int Step = 0;
        public int Total;
        public List<double> TimeX, ProgressY;
        public Stopwatch Timer;

        public bool IsCompleted => Step >= Total;

        public SimpleTask(int total, List<double> x, List<double> y, Stopwatch sw)
        {
            Total = total; 
            TimeX = x; 
            ProgressY = y; 
            Timer = sw;
        }

        public void Execute()
        {
            Step++;
            Thread.Sleep(20);
            TimeX.Add(Timer.Elapsed.TotalMilliseconds);
            ProgressY.Add((double)Step / Total * 100);
        }
    }

    [Fact]
    public void TestGraphAndReport()
    {
        var server = new ServerThread();
        var sw = Stopwatch.StartNew();
        var x1 = new List<double>(); 
        var y1 = new List<double>();
        var x2 = new List<double>();
        var y2 = new List<double>();
        var x3 = new List<double>();
        var y3 = new List<double>();


        server.queue.Add(new SimpleTask(4, x1, y1, sw));
        server.queue.Add(new SimpleTask(6, x2, y2, sw));
        server.queue.Add(new SimpleTask(3, x3, y3, sw));

        server.SoftStop();
        server.thread.Join();
        var plot = new Plot();
        plot.Add.Scatter(x1.ToArray(), y1.ToArray()).LegendText = "Задача 1";
        plot.Add.Scatter(x2.ToArray(), y2.ToArray()).LegendText = "Задача 2";
        plot.Add.Scatter(x3.ToArray(), y3.ToArray()).LegendText = "Задача 3";
        plot.ShowLegend();
        string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
        plot.SavePng(Path.Combine(path, "Graph.png"), 600, 400);
        File.WriteAllText(Path.Combine(path, "Report.txt"), $"Тест многозадачности завершен за {sw.ElapsedMilliseconds} мс.");
    }
}