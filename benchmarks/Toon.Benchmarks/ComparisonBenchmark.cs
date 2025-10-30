using System.Collections.Generic;
using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Newtonsoft.Json;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks comparing Toon with JSON serializers
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class ComparisonBenchmark
    {
        private ToonSerializer toonSerializer = null!;
        private JsonSerializerOptions systemJsonOptions = null!;
        private JsonSerializerSettings newtonsoftSettings = null!;
        
        private User user = null!;
        private Product product = null!;
        private Order order = null!;
        private List<User> userList = null!;
        private List<Product> productList = null!;
        private List<Order> orderList = null!;

        [GlobalSetup]
        public void Setup()
        {
            toonSerializer = new ToonSerializer();
            systemJsonOptions = new JsonSerializerOptions { WriteIndented = true };
            newtonsoftSettings = new JsonSerializerSettings { Formatting = Formatting.Indented };

            user = DataGenerator.GenerateUser(1);
            product = DataGenerator.GenerateProduct(1);
            order = DataGenerator.GenerateOrder(1);
            userList = DataGenerator.GenerateUsers(100);
            productList = DataGenerator.GenerateProducts(100);
            orderList = DataGenerator.GenerateOrders(50);
        }

        // Single User Object Comparison
        [Benchmark]
        public string Toon_Serialize_User() => toonSerializer.Serialize(user);

        [Benchmark]
        public string SystemTextJson_Serialize_User() => JsonSerializer.Serialize(user, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_User() => JsonConvert.SerializeObject(user, newtonsoftSettings);

        // Single Product Object Comparison
        [Benchmark]
        public string Toon_Serialize_Product() => toonSerializer.Serialize(product);

        [Benchmark]
        public string SystemTextJson_Serialize_Product() => JsonSerializer.Serialize(product, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_Product() => JsonConvert.SerializeObject(product, newtonsoftSettings);

        // Single Order Object (Nested) Comparison
        [Benchmark]
        public string Toon_Serialize_Order() => toonSerializer.Serialize(order);

        [Benchmark]
        public string SystemTextJson_Serialize_Order() => JsonSerializer.Serialize(order, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_Order() => JsonConvert.SerializeObject(order, newtonsoftSettings);

        // Array of Users Comparison
        [Benchmark]
        public string Toon_Serialize_UserArray() => toonSerializer.Serialize(userList);

        [Benchmark]
        public string SystemTextJson_Serialize_UserArray() => JsonSerializer.Serialize(userList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_UserArray() => JsonConvert.SerializeObject(userList, newtonsoftSettings);

        // Array of Products Comparison
        [Benchmark]
        public string Toon_Serialize_ProductArray() => toonSerializer.Serialize(productList);

        [Benchmark]
        public string SystemTextJson_Serialize_ProductArray() => JsonSerializer.Serialize(productList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_ProductArray() => JsonConvert.SerializeObject(productList, newtonsoftSettings);

        // Array of Orders (Complex Nested) Comparison
        [Benchmark]
        public string Toon_Serialize_OrderArray() => toonSerializer.Serialize(orderList);

        [Benchmark]
        public string SystemTextJson_Serialize_OrderArray() => JsonSerializer.Serialize(orderList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_OrderArray() => JsonConvert.SerializeObject(orderList, newtonsoftSettings);
    }
}
