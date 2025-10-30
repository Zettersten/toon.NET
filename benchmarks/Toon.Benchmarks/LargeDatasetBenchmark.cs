using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for large dataset serialization (stress testing)
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class LargeDatasetBenchmark
    {
        private ToonSerializer serializer = null!;
        private List<User> users = null!;
        private List<Product> products = null!;
        private List<Order> orders = null!;
        private List<AnalyticsRecord> analytics = null!;
        private List<GitHubRepository> repositories = null!;
        private int[] largeIntArray = null!;
        private string[] largeStringArray = null!;

        [Params(1000, 5000, 10000)]
        public int DatasetSize { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            users = DataGenerator.GenerateUsers(DatasetSize);
            products = DataGenerator.GenerateProducts(DatasetSize);
            orders = DataGenerator.GenerateOrders(DatasetSize / 10); // Orders are more complex
            analytics = DataGenerator.GenerateAnalyticsRecords(DatasetSize);
            repositories = DataGenerator.GenerateGitHubRepositories(DatasetSize / 10);
            largeIntArray = DataGenerator.GenerateIntArray(DatasetSize);
            largeStringArray = DataGenerator.GenerateStringArray(DatasetSize);
        }

        [Benchmark]
        public string Serialize_LargeUserDataset() => serializer.Serialize(users);

        [Benchmark]
        public string Serialize_LargeProductDataset() => serializer.Serialize(products);

        [Benchmark]
        public string Serialize_LargeOrderDataset() => serializer.Serialize(orders);

        [Benchmark]
        public string Serialize_LargeAnalyticsDataset() => serializer.Serialize(analytics);

        [Benchmark]
        public string Serialize_LargeRepositoryDataset() => serializer.Serialize(repositories);

        [Benchmark]
        public string Serialize_LargeIntArray() => serializer.Serialize(largeIntArray);

        [Benchmark]
        public string Serialize_LargeStringArray() => serializer.Serialize(largeStringArray);
    }
}
