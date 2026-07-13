using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Xunit;
using task14;
using ScottPlot;

namespace task14tests
{
    public class BenchmarkTests
    {
        [Fact]
        public void PreparesEffectivenessReport()
        {
            Func<double, double> SIN = Math.Sin;
            double a = -100;
            double b = 100;
            double expectedIntegral = 0.0;
            double requiredAccuracy = 1e-4;

            double[] testSteps = { 1e-3, 1e-4, 1e-5, 1e-6 };
            double optimalStep = testSteps.Last(); 

            foreach (var step in testSteps)
            {
                double result = DefiniteIntegral.SolveSingleThread(a, b, SIN, step);
                if (Math.Abs(result - expectedIntegral) <= requiredAccuracy)
                {
                    optimalStep = step;
                    Console.WriteLine($"Определен оптимальный шаг: {optimalStep}");
                    break;
                }
            }
            int[] threadsList = { 1, 2, 4, 6, 8, 10, 12, 14, 16 };
            double[] multiThreadTimes = new double[threadsList.Length];
            int runsPerTest = 5;
            for (int i = 0; i < threadsList.Length; i++)
            {
                long totalMs = 0;
                for (int r = 0; r < runsPerTest; r++)
                {
                    var sw = Stopwatch.StartNew();
                    DefiniteIntegral.Solve(a, b, SIN, optimalStep, threadsList[i]);
                    sw.Stop();
                    totalMs += sw.ElapsedMilliseconds;
                }
                multiThreadTimes[i] = totalMs / (double)runsPerTest;
            }

            long singleTotalTime = 0;
            for (int r = 0; r < runsPerTest; r++)
            {
                var sw = Stopwatch.StartNew();
                DefiniteIntegral.SolveSingleThread(a, b, SIN, optimalStep);
                sw.Stop();
                singleTotalTime += sw.ElapsedMilliseconds;
            }
            double singleThreadTime = singleTotalTime / (double)runsPerTest;

            string projectRoot = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string graphPath = Path.Combine(projectRoot, "PerformanceGraph.png");
            string reportPath = Path.Combine(projectRoot, "Report.txt");

            var plt = new Plot();
            double[] xTimes = multiThreadTimes;
            double[] yThreads = threadsList.Select(t => (double)t).ToArray();
            
            var scatter = plt.Add.Scatter(xTimes, yThreads);
            scatter.LineWidth = 2;
            scatter.MarkerSize = 8;
            
            plt.XLabel("Время выполнения (мс)");
            plt.YLabel("Количество потоков");
            plt.Title($"Эффективность многопоточного вычисления (Шаг: {optimalStep})");
            plt.SavePng(graphPath, 800, 600);

            int bestIndex = Array.IndexOf(multiThreadTimes, multiThreadTimes.Min());
            int optimalThreads = threadsList[bestIndex];
            double bestMultiTime = multiThreadTimes[bestIndex];
            double speedupPercent = (singleThreadTime - bestMultiTime) / singleThreadTime * 100.0;

            string reportContent =$"Отчет: \nВыбранный размер шага: {optimalStep} \nОптимальное количество потоков: {optimalThreads} \nСкорость вычислений:\n\tОднопоточный вариант: {singleThreadTime:F2} мс\n\tМногопоточный вариант: {bestMultiTime:F2} мс (выполнено на {optimalThreads} потоках)\nРазница в производительности: {speedupPercent:F2}%";
            File.WriteAllText(reportPath, reportContent);
            Assert.True(speedupPercent >= 15.0, $"Прирост составил лишь {speedupPercent:F2}%, что меньше требуемых 15%.");
        }
    }
}