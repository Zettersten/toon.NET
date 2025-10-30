using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for object serialization with varying complexity
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class ObjectSerializationBenchmark
    {
        private ToonSerializer serializer = null!;
        private User user = null!;
        private Product product = null!;
        private Order order = null!;
        private Order complexOrder = null!;

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            user = DataGenerator.GenerateUser(1);
            product = DataGenerator.GenerateProduct(1);
            order = DataGenerator.GenerateOrder(1);
            
            // Generate a complex order with many items
            complexOrder = DataGenerator.GenerateOrder(1);
            complexOrder.Items = DataGenerator.GenerateOrders(1)[0].Items;
            for (int i = 0; i < 20; i++)
            {
                complexOrder.Items.Add(new OrderItem
                {
                    ProductId = i,
                    ProductName = $"Product {i}",
                    Quantity = i + 1,
                    UnitPrice = (decimal)(i * 10.5),
                    TotalPrice = (decimal)(i * 10.5 * (i + 1))
                });
            }
        }

        [Benchmark(Baseline = true)]
        public string Serialize_SimpleObject_User() => serializer.Serialize(user);

        [Benchmark]
        public string Serialize_MediumObject_Product() => serializer.Serialize(product);

        [Benchmark]
        public string Serialize_ComplexObject_Order() => serializer.Serialize(order);

        [Benchmark]
        public string Serialize_ComplexObject_OrderWithManyItems() => serializer.Serialize(complexOrder);

        [Benchmark]
        public string Serialize_NestedObject_Customer() => serializer.Serialize(order.Customer);

        [Benchmark]
        public string Serialize_DeeplyNestedObject_Address() => serializer.Serialize(order.Customer.Address);
    }
}
