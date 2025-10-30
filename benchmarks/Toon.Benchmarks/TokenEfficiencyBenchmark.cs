using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Newtonsoft.Json;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks comparing serialized output size (token efficiency)
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class TokenEfficiencyBenchmark
    {
        private ToonSerializer toonSerializer = null!;
        private JsonSerializerOptions systemJsonIndented = null!;
        private JsonSerializerOptions systemJsonCompact = null!;
        private JsonSerializerSettings newtonsoftIndented = null!;
        private JsonSerializerSettings newtonsoftCompact = null!;
        
        private List<User> users = null!;
        private List<Product> products = null!;
        private List<Order> orders = null!;
        private List<GitHubRepository> repositories = null!;

        [GlobalSetup]
        public void Setup()
        {
            toonSerializer = new ToonSerializer();
            systemJsonIndented = new JsonSerializerOptions { WriteIndented = true };
            systemJsonCompact = new JsonSerializerOptions { WriteIndented = false };
            newtonsoftIndented = new JsonSerializerSettings { Formatting = Formatting.Indented };
            newtonsoftCompact = new JsonSerializerSettings { Formatting = Formatting.None };

            users = DataGenerator.GenerateUsers(100);
            products = DataGenerator.GenerateProducts(100);
            orders = DataGenerator.GenerateOrders(50);
            repositories = DataGenerator.GenerateGitHubRepositories(100);
        }

        // Users dataset - Size comparison
        [Benchmark]
        public int OutputSize_Toon_Users()
        {
            var output = toonSerializer.Serialize(users);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonIndented_Users()
        {
            var output = JsonSerializer.Serialize(users, systemJsonIndented);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonCompact_Users()
        {
            var output = JsonSerializer.Serialize(users, systemJsonCompact);
            return output.Length;
        }

        // Products dataset - Size comparison
        [Benchmark]
        public int OutputSize_Toon_Products()
        {
            var output = toonSerializer.Serialize(products);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonIndented_Products()
        {
            var output = JsonSerializer.Serialize(products, systemJsonIndented);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonCompact_Products()
        {
            var output = JsonSerializer.Serialize(products, systemJsonCompact);
            return output.Length;
        }

        // Orders dataset (nested) - Size comparison
        [Benchmark]
        public int OutputSize_Toon_Orders()
        {
            var output = toonSerializer.Serialize(orders);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonIndented_Orders()
        {
            var output = JsonSerializer.Serialize(orders, systemJsonIndented);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonCompact_Orders()
        {
            var output = JsonSerializer.Serialize(orders, systemJsonCompact);
            return output.Length;
        }

        // GitHub Repositories - Size comparison
        [Benchmark]
        public int OutputSize_Toon_Repositories()
        {
            var output = toonSerializer.Serialize(repositories);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonIndented_Repositories()
        {
            var output = JsonSerializer.Serialize(repositories, systemJsonIndented);
            return output.Length;
        }

        [Benchmark]
        public int OutputSize_JsonCompact_Repositories()
        {
            var output = JsonSerializer.Serialize(repositories, systemJsonCompact);
            return output.Length;
        }
    }
}
