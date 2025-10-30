using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks specifically focused on memory allocations
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class AllocationsBenchmark
    {
        private ToonSerializer serializer = null!;
        private ToonSerializer camelCaseSerializer = null!;
        
        private User singleUser = null!;
        private List<User> smallList = null!;
        private List<User> mediumList = null!;
        private List<User> largeList = null!;
        private int[] intArray = null!;
        private string[] stringArray = null!;
        private Order complexOrder = null!;

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            camelCaseSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                PropertyNamingPolicy = ToonNamingPolicy.CamelCase
            });

            singleUser = DataGenerator.GenerateUser(1);
            smallList = DataGenerator.GenerateUsers(10);
            mediumList = DataGenerator.GenerateUsers(100);
            largeList = DataGenerator.GenerateUsers(1000);
            intArray = DataGenerator.GenerateIntArray(100);
            stringArray = DataGenerator.GenerateStringArray(100);
            complexOrder = DataGenerator.GenerateOrder(1);
        }

        [Benchmark(Baseline = true)]
        public string Allocations_SingleUser() => serializer.Serialize(singleUser);

        [Benchmark]
        public string Allocations_SmallList() => serializer.Serialize(smallList);

        [Benchmark]
        public string Allocations_MediumList() => serializer.Serialize(mediumList);

        [Benchmark]
        public string Allocations_LargeList() => serializer.Serialize(largeList);

        [Benchmark]
        public string Allocations_IntArray() => serializer.Serialize(intArray);

        [Benchmark]
        public string Allocations_StringArray() => serializer.Serialize(stringArray);

        [Benchmark]
        public string Allocations_ComplexOrder() => serializer.Serialize(complexOrder);

        [Benchmark]
        public string Allocations_WithNamingPolicy() => camelCaseSerializer.Serialize(mediumList);

        [Benchmark]
        public string Allocations_SerializerCreation()
        {
            var newSerializer = new ToonSerializer();
            return newSerializer.Serialize(singleUser);
        }

        [Benchmark]
        public string Allocations_RepeatedSmallSerialization()
        {
            string result = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                result = serializer.Serialize(singleUser);
            }
            return result;
        }
    }
}
