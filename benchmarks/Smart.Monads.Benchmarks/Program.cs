using BenchmarkDotNet.Running;
using System;

namespace Smart.Monads.Benchmarks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //_ = BenchmarkRunner.Run<ResultBenchmarks>();
            //_ = BenchmarkRunner.Run<EitherBenchmarks>();

            //var x = Test();
            //Console.WriteLine(x.Match(result => result.ToString(), error => error));

            Run();

            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private static int Run()
        {
            int i = -1;

            Result<int> getNumber = GetNumber();
            //getNumber.On(
            //    success: result => i = result,
            //    error: exception => Console.WriteLine(exception.GetBaseException().Message)
            //    );

            if (getNumber.Value is int number)
                Console.WriteLine(number.ToString());
            // else
            //     Console.WriteLine(((Exception)getNumber.Value).GetBaseException().Message);

            return i;
        }

        private static Either<int, string> Test()
        {
            if (((int)DateTime.Now.TimeOfDay.TotalSeconds & 1) == 0)
                return 10;
            else
                return "text";
        }

        private static Result<int> GetNumber()
        {
            if (((int)DateTime.Now.TimeOfDay.TotalSeconds & 1) == 0)
                return 10;
            else
                return new InvalidOperationException("hi");
        }
    }
}
