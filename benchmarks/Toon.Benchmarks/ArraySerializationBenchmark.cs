using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for array and collection serialization
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class ArraySerializationBenchmark
    {
        private ToonSerializer serializer = null!;
        private List<User> smallUserList = null!;
        private List<User> mediumUserList = null!;
        private List<User> largeUserList = null!;
        private List<Product> productList = null!;
        private List<Order> orderList = null!;
        private List<GitHubRepository> repoList = null!;
        private int[][] jaggedIntArray = null!;
        private List<List<string>> nestedStringList = null!;

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            smallUserList = DataGenerator.GenerateUsers(10);
            mediumUserList = DataGenerator.GenerateUsers(100);
            largeUserList = DataGenerator.GenerateUsers(1000);
            productList = DataGenerator.GenerateProducts(50);
            orderList = DataGenerator.GenerateOrders(25);
            repoList = DataGenerator.GenerateGitHubRepositories(100);

            // Jagged array
            jaggedIntArray = new int[10][];
            for (int i = 0; i < 10; i++)
            {
                jaggedIntArray[i] = DataGenerator.GenerateIntArray(i + 5);
            }

            // Nested string lists
            nestedStringList = new List<List<string>>();
            for (int i = 0; i < 10; i++)
            {
                nestedStringList.Add(new List<string>(DataGenerator.GenerateStringArray(5)));
            }
        }

        [Benchmark(Baseline = true)]
        public string Serialize_SmallArray_10Users() => serializer.Serialize(smallUserList);

        [Benchmark]
        public string Serialize_MediumArray_100Users() => serializer.Serialize(mediumUserList);

        [Benchmark]
        public string Serialize_LargeArray_1000Users() => serializer.Serialize(largeUserList);

        [Benchmark]
        public string Serialize_Array_50Products() => serializer.Serialize(productList);

        [Benchmark]
        public string Serialize_Array_25Orders() => serializer.Serialize(orderList);

        [Benchmark]
        public string Serialize_Array_100GitHubRepos() => serializer.Serialize(repoList);

        [Benchmark]
        public string Serialize_JaggedArray_Ints() => serializer.Serialize(jaggedIntArray);

        [Benchmark]
        public string Serialize_NestedList_Strings() => serializer.Serialize(nestedStringList);

        [Benchmark]
        public string Serialize_ArrayOfArrays_Mixed()
        {
            var mixed = new object[]
            {
                DataGenerator.GenerateIntArray(5),
                DataGenerator.GenerateStringArray(5),
                DataGenerator.GenerateDoubleArray(5)
            };
            return serializer.Serialize(mixed);
        }
    }
}
