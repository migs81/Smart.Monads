using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Smart.Monads.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class ResultBenchmarks
    {
        [Benchmark]
        public void Result_Operator_Value_Benchmark()
        {
            Result<int> result = 10;
        }
        
        [Benchmark]
        public void Result_Operator_Exception_Benchmark()
        {
            Result<int> result = new InvalidOperationException("test");
        }
    }
}
