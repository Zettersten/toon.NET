using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for deeply nested and complex structures
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class NestedStructuresBenchmark
    {
        private ToonSerializer serializer = null!;
        private ComplexNested singleComplex = null!;
        private List<ComplexNested> complexList = null!;
        private Order orderWithNestedData = null!;
        private List<Order> nestedOrders = null!;
        private object deeplyNested = null!;
        private List<List<List<int>>> tripleNestedList = null!;

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            
            // Single complex nested structure
            singleComplex = DataGenerator.GenerateComplexNested(1);
            
            // List of complex structures
            complexList = DataGenerator.GenerateComplexNestedList(50);
            
            // Order with deeply nested customer data
            orderWithNestedData = DataGenerator.GenerateOrder(1);
            
            // List of orders with nested items
            nestedOrders = DataGenerator.GenerateOrders(25);
            
            // Create deeply nested structure manually
            deeplyNested = new
            {
                Level1 = new
                {
                    Level2 = new
                    {
                        Level3 = new
                        {
                            Level4 = new
                            {
                                Level5 = new
                                {
                                    Data = "Deep nested data",
                                    Values = new[] { 1, 2, 3, 4, 5 }
                                }
                            }
                        }
                    }
                }
            };
            
            // Triple nested list
            tripleNestedList = new List<List<List<int>>>();
            for (int i = 0; i < 5; i++)
            {
                var level2 = new List<List<int>>();
                for (int j = 0; j < 5; j++)
                {
                    var level3 = new List<int>();
                    for (int k = 0; k < 10; k++)
                    {
                        level3.Add(k);
                    }
                    level2.Add(level3);
                }
                tripleNestedList.Add(level2);
            }
        }

        [Benchmark(Baseline = true)]
        public string Serialize_SingleComplexNested() => serializer.Serialize(singleComplex);

        [Benchmark]
        public string Serialize_ComplexNestedList() => serializer.Serialize(complexList);

        [Benchmark]
        public string Serialize_OrderWithNestedCustomer() => serializer.Serialize(orderWithNestedData);

        [Benchmark]
        public string Serialize_MultipleNestedOrders() => serializer.Serialize(nestedOrders);

        [Benchmark]
        public string Serialize_DeeplyNestedObject() => serializer.Serialize(deeplyNested);

        [Benchmark]
        public string Serialize_TripleNestedList() => serializer.Serialize(tripleNestedList);

        [Benchmark]
        public string Serialize_NestedWithMixedTypes()
        {
            var mixed = new
            {
                Strings = DataGenerator.GenerateStringArray(10),
                Numbers = DataGenerator.GenerateIntArray(10),
                Objects = DataGenerator.GenerateUsers(5),
                Nested = new
                {
                    SubArrays = new[] 
                    {
                        DataGenerator.GenerateDoubleArray(5),
                        DataGenerator.GenerateDoubleArray(5),
                        DataGenerator.GenerateDoubleArray(5)
                    }
                }
            };
            return serializer.Serialize(mixed);
        }
    }
}
