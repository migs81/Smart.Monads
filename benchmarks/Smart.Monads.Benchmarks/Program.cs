using System;
using BenchmarkDotNet.Running;

namespace Smart.Monads.Benchmarks
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            _ = BenchmarkRunner.Run<EitherBenchmarks>();
            _ = BenchmarkRunner.Run<ResultBenchmarks>();
            _ = BenchmarkRunner.Run<OptionBenchmarks>();
            
            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}
