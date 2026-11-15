using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Smart.Monads.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class EitherBenchmarks
    {
        [Benchmark]
        public void New()
        {
            Either<int, string> result = 0;
            var x = result.Match(result => result.ToString(), error => error);
        }
    }
}
