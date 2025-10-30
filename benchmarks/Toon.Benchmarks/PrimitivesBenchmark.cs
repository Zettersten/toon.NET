using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for primitive type serialization
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class PrimitivesBenchmark
    {
        private ToonSerializer serializer = null!;
        private int[] intArray = null!;
        private string[] stringArray = null!;
        private double[] doubleArray = null!;
        private bool[] boolArray = null!;
        private object[] mixedArray = null!;

        [Params(10, 100, 1000)]
        public int ArraySize { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            intArray = new int[ArraySize];
            stringArray = new string[ArraySize];
            doubleArray = new double[ArraySize];
            boolArray = new bool[ArraySize];
            mixedArray = new object[ArraySize];

            var random = new Random(42);
            for (int i = 0; i < ArraySize; i++)
            {
                intArray[i] = random.Next(1, 10000);
                stringArray[i] = $"String_{i}_{random.Next(1000)}";
                doubleArray[i] = random.NextDouble() * 1000;
                boolArray[i] = i % 2 == 0;
                
                var remainder = i % 4;
                mixedArray[i] = remainder switch
                {
                    0 => (object)random.Next(1000),
                    1 => (object)$"String_{i}",
                    2 => (object)random.NextDouble(),
                    _ => (object)(i % 2 == 0)
                };
            }
        }

        [Benchmark]
        public string Serialize_IntArray() => serializer.Serialize(intArray);

        [Benchmark]
        public string Serialize_StringArray() => serializer.Serialize(stringArray);

        [Benchmark]
        public string Serialize_DoubleArray() => serializer.Serialize(doubleArray);

        [Benchmark]
        public string Serialize_BoolArray() => serializer.Serialize(boolArray);

        [Benchmark]
        public string Serialize_MixedPrimitiveArray() => serializer.Serialize(mixedArray);

        [Benchmark]
        public string Serialize_SingleInt() => serializer.Serialize(42);

        [Benchmark]
        public string Serialize_SingleString() => serializer.Serialize("Hello, World!");

        [Benchmark]
        public string Serialize_SingleDouble() => serializer.Serialize(3.14159);

        [Benchmark]
        public string Serialize_SingleBool() => serializer.Serialize(true);

        [Benchmark]
        public string Serialize_SingleNull() => serializer.Serialize(null!);

        [Benchmark]
        public string Serialize_DateTime() => serializer.Serialize(DateTime.UtcNow);

        [Benchmark]
        public string Serialize_DateTimeOffset() => serializer.Serialize(DateTimeOffset.UtcNow);
    }
}
