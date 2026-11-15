using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart.Monads.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class ResultBenchmarks
    {
        [Benchmark]
        public void New()
        {
            var result = GetNumber();
        }

        private static Result<int> GetNumber()
        {
            return 10;
        }
    }
}
