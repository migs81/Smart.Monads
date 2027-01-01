using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Smart.Monads.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class OptionBenchmarks
    {
        [Benchmark]
        public void Option_Some_Benchmark()
        {
            var result = Option<string>.Some("test");
        }
        
        [Benchmark]
        public void Option_None_Benchmark()
        {
            var result = Option<string>.None();
        }
    }
}
