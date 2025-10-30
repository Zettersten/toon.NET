using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;
using STJ = System.Text.Json;
using NJ = Newtonsoft.Json;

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
        private STJ.JsonSerializerOptions systemJsonOptions = null!;
        private NJ.JsonSerializerSettings newtonsoftSettings = null!;
        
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
            systemJsonOptions = new STJ.JsonSerializerOptions { WriteIndented = true };
            newtonsoftSettings = new NJ.JsonSerializerSettings { Formatting = NJ.Formatting.Indented };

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
        public string SystemTextJson_Serialize_User() => STJ.JsonSerializer.Serialize(user, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_User() => NJ.JsonConvert.SerializeObject(user, newtonsoftSettings);

        // Single Product Object Comparison
        [Benchmark]
        public string Toon_Serialize_Product() => toonSerializer.Serialize(product);

        [Benchmark]
        public string SystemTextJson_Serialize_Product() => STJ.JsonSerializer.Serialize(product, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_Product() => NJ.JsonConvert.SerializeObject(product, newtonsoftSettings);

        // Single Order Object (Nested) Comparison
        [Benchmark]
        public string Toon_Serialize_Order() => toonSerializer.Serialize(order);

        [Benchmark]
        public string SystemTextJson_Serialize_Order() => STJ.JsonSerializer.Serialize(order, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_Order() => NJ.JsonConvert.SerializeObject(order, newtonsoftSettings);

        // Array of Users Comparison
        [Benchmark]
        public string Toon_Serialize_UserArray() => toonSerializer.Serialize(userList);

        [Benchmark]
        public string SystemTextJson_Serialize_UserArray() => STJ.JsonSerializer.Serialize(userList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_UserArray() => NJ.JsonConvert.SerializeObject(userList, newtonsoftSettings);

        // Array of Products Comparison
        [Benchmark]
        public string Toon_Serialize_ProductArray() => toonSerializer.Serialize(productList);

        [Benchmark]
        public string SystemTextJson_Serialize_ProductArray() => STJ.JsonSerializer.Serialize(productList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_ProductArray() => NJ.JsonConvert.SerializeObject(productList, newtonsoftSettings);

        // Array of Orders (Complex Nested) Comparison
        [Benchmark]
        public string Toon_Serialize_OrderArray() => toonSerializer.Serialize(orderList);

        [Benchmark]
        public string SystemTextJson_Serialize_OrderArray() => STJ.JsonSerializer.Serialize(orderList, systemJsonOptions);

        [Benchmark]
        public string NewtonsoftJson_Serialize_OrderArray() => NJ.JsonConvert.SerializeObject(orderList, newtonsoftSettings);
    }
}
