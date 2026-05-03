using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83,
            21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109,
            105, 183, 110
        };

        Array.Sort(data);
        int n = data.Length;
        double mean = data.Average();
        double median = GetPercentile(data, 50);
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;
        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;
        double stdDev = Math.Sqrt(variance);
        double p20 = GetPercentile(data, 20);
        double p50 = median;
        double q1 = GetPercentile(data, 25);
        double q2 = median;
        double q3 = GetPercentile(data, 75);
        double range = data.Max() - data.Min();
        double iqr = q3 - q1;
        double sum = data.Sum();
        double lowerBound = q1 - 1.5 * iqr;
        double upperBound = q3 + 1.5 * iqr;

        List<double> outliers = data.Where(x => x < lowerBound || x > upperBound).ToList();
        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("P20 = " + p20);
        Console.WriteLine("P50 = " + p50);
        Console.WriteLine("Q1 = " + q1);
        Console.WriteLine("Q2 = " + q2);
        Console.WriteLine("Q3 = " + q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("IQR = " + iqr);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("Sum = " + sum);

        Console.WriteLine("\nOutliers:");
        foreach (var o in outliers)
        {
            Console.WriteLine(o);
        }
    }
    static double GetPercentile(double[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length + 1);

        if (position < 1) return sortedData[0];
        if (position >= sortedData.Length) return sortedData[sortedData.Length - 1];

        int lowerIndex = (int)position - 1;
        double fraction = position - Math.Floor(position);

        return sortedData[lowerIndex] +
               fraction * (sortedData[lowerIndex + 1] - sortedData[lowerIndex]);
    }
}