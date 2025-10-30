using BenchmarkDotNet.Running;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Entry point for Toon benchmark suite
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
        }
    }
}
