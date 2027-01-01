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
        public void Either_Left_Benchmark()
        {
            Either<int, string>.Left(0);
        }
        
        [Benchmark]
        public void Either_Right_Benchmark()
        {
            Either<int, string>.Right("test");
        }
    }
}
