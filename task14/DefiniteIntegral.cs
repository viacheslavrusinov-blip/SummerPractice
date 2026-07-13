using System;
using System.Threading;

namespace task14
{
    public class DefiniteIntegral
    {
        public static double Solve(double a, double b, Func<double, double> function, double step, int threadsnumber)
        {
            double sizeStep = (b - a) / threadsnumber;
            double integralResult = 0.0;
            Barrier barrier = new Barrier(threadsnumber + 1);
            
            for (int i = 0; i < threadsnumber; i++)
            {
                double localA = a + (i * sizeStep);
                double localB = (i == threadsnumber - 1) ? b : (localA + sizeStep);
                
                Thread thread = new Thread(() =>
                {
                    double localSum = 0.0;
                    for (double x = localA; x < localB; x += step)
                    {
                        double nextX = Math.Min(x + step, localB);
                        localSum += (function(x) + function(nextX)) / 2.0 * (nextX - x);
                    }
                    AddSafe(ref integralResult, localSum);
                    barrier.SignalAndWait();
                });
                thread.Start();
            }
            barrier.SignalAndWait();
            
            return integralResult;
        }

        public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
        {
            double sum = 0.0;
            for (double x = a; x < b; x += step)
        {
            double nextX = Math.Min(x + step, b);
            sum += (function(x) + function(nextX)) / 2.0 * (nextX - x);
        }
            return sum;
        }

        private static void AddSafe(ref double target, double value)
        {
            double initialValue, computedValue;
            do
            {
                initialValue = target;
                computedValue = initialValue + value;
            }
            while (initialValue != Interlocked.CompareExchange(ref target, computedValue, initialValue));
        }
    }
}