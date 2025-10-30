using System;
using System.Collections.Generic;
using System.Linq;

namespace Toon.Benchmarks.Models
{
    /// <summary>
    /// Generates test data for benchmarks
    /// </summary>
    public static class DataGenerator
    {
        private static readonly Random Random = new Random(42); // Fixed seed for reproducibility

        /// <summary>
        /// Generates a single user
        /// </summary>
        public static User GenerateUser(int id = 1) => new User
        {
            Id = id,
            Name = $"User {id}",
            Email = $"user{id}@example.com",
            IsActive = id % 2 == 0,
            CreatedAt = DateTime.UtcNow.AddDays(-Random.Next(1, 365))
        };

        /// <summary>
        /// Generates a collection of users
        /// </summary>
        public static List<User> GenerateUsers(int count) =>
            Enumerable.Range(1, count).Select(GenerateUser).ToList();

        /// <summary>
        /// Generates a single product
        /// </summary>
        public static Product GenerateProduct(int id = 1) => new Product
        {
            Id = id,
            Name = $"Product {id}",
            Description = $"This is a detailed description for product {id} with various features and benefits.",
            Price = (decimal)(Random.NextDouble() * 1000),
            StockQuantity = Random.Next(0, 1000),
            Category = $"Category {id % 10}",
            Rating = Random.NextDouble() * 5.0,
            CreatedAt = DateTime.UtcNow.AddDays(-Random.Next(1, 365)),
            UpdatedAt = Random.Next(0, 2) == 0 ? DateTime.UtcNow.AddDays(-Random.Next(1, 30)) : null
        };

        /// <summary>
        /// Generates a collection of products
        /// </summary>
        public static List<Product> GenerateProducts(int count) =>
            Enumerable.Range(1, count).Select(GenerateProduct).ToList();

        /// <summary>
        /// Generates a single order with nested items
        /// </summary>
        public static Order GenerateOrder(int id = 1) => new Order
        {
            Id = id,
            OrderNumber = $"ORD-{id:D6}",
            OrderDate = DateTime.UtcNow.AddDays(-Random.Next(1, 90)),
            TotalAmount = (decimal)(Random.NextDouble() * 5000),
            Status = new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" }[Random.Next(5)],
            Customer = new Customer
            {
                Id = Random.Next(1, 1000),
                Name = $"Customer {id}",
                Email = $"customer{id}@example.com",
                Address = new Address
                {
                    Street = $"{Random.Next(1, 9999)} Main St",
                    City = $"City {Random.Next(1, 100)}",
                    State = $"ST{Random.Next(1, 50)}",
                    ZipCode = $"{Random.Next(10000, 99999)}",
                    Country = "USA"
                }
            },
            Items = Enumerable.Range(1, Random.Next(1, 10)).Select(i => new OrderItem
            {
                ProductId = Random.Next(1, 1000),
                ProductName = $"Product {i}",
                Quantity = Random.Next(1, 10),
                UnitPrice = (decimal)(Random.NextDouble() * 100),
                TotalPrice = (decimal)(Random.NextDouble() * 1000)
            }).ToList()
        };

        /// <summary>
        /// Generates a collection of orders
        /// </summary>
        public static List<Order> GenerateOrders(int count) =>
            Enumerable.Range(1, count).Select(GenerateOrder).ToList();

        /// <summary>
        /// Generates a single analytics record
        /// </summary>
        public static AnalyticsRecord GenerateAnalyticsRecord(int id = 1) => new AnalyticsRecord
        {
            Timestamp = DateTime.UtcNow.AddMinutes(-Random.Next(1, 10000)),
            EventName = new[] { "page_view", "click", "purchase", "signup", "logout" }[Random.Next(5)],
            UserId = $"user_{Random.Next(1, 10000)}",
            SessionId = Guid.NewGuid().ToString(),
            Duration = Random.Next(1, 3600),
            PageUrl = $"/page/{Random.Next(1, 100)}",
            Referrer = Random.Next(0, 2) == 0 ? $"https://example.com/ref/{Random.Next(1, 50)}" : "",
            Browser = new[] { "Chrome", "Firefox", "Safari", "Edge" }[Random.Next(4)],
            Device = new[] { "Desktop", "Mobile", "Tablet" }[Random.Next(3)],
            Properties = new Dictionary<string, object>
            {
                { "prop1", Random.Next(1, 100) },
                { "prop2", $"value_{Random.Next(1, 50)}" },
                { "prop3", Random.NextDouble() > 0.5 }
            }
        };

        /// <summary>
        /// Generates a collection of analytics records
        /// </summary>
        public static List<AnalyticsRecord> GenerateAnalyticsRecords(int count) =>
            Enumerable.Range(1, count).Select(GenerateAnalyticsRecord).ToList();

        /// <summary>
        /// Generates a single GitHub repository
        /// </summary>
        public static GitHubRepository GenerateGitHubRepository(int id = 1) => new GitHubRepository
        {
            Id = id,
            Name = $"repo-{id}",
            FullName = $"org/repo-{id}",
            Description = $"This is a sample repository description for repo-{id} with various features.",
            Stars = Random.Next(0, 100000),
            Forks = Random.Next(0, 10000),
            OpenIssues = Random.Next(0, 1000),
            Language = new[] { "C#", "TypeScript", "JavaScript", "Python", "Go", "Rust" }[Random.Next(6)],
            CreatedAt = DateTime.UtcNow.AddDays(-Random.Next(365, 3650)),
            UpdatedAt = DateTime.UtcNow.AddDays(-Random.Next(1, 30)),
            Url = $"https://github.com/org/repo-{id}",
            Homepage = Random.Next(0, 2) == 0 ? $"https://repo-{id}.example.com" : "",
            Topics = Enumerable.Range(1, Random.Next(3, 8)).Select(i => $"topic-{i}").ToList()
        };

        /// <summary>
        /// Generates a collection of GitHub repositories
        /// </summary>
        public static List<GitHubRepository> GenerateGitHubRepositories(int count) =>
            Enumerable.Range(1, count).Select(GenerateGitHubRepository).ToList();

        /// <summary>
        /// Generates a complex nested structure
        /// </summary>
        public static ComplexNested GenerateComplexNested(int id = 1) => new ComplexNested
        {
            Id = id,
            Name = $"Complex {id}",
            Numbers = Enumerable.Range(1, 10).ToList(),
            Tags = Enumerable.Range(1, 5).Select(i => $"tag-{i}").ToList(),
            Items = Enumerable.Range(1, 5).Select(i => new SubItem
            {
                Id = i,
                Value = $"Value {i}",
                Metrics = Enumerable.Range(1, 3).Select(_ => Random.NextDouble() * 100).ToList()
            }).ToList(),
            Metadata = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" },
                { "key3", "value3" }
            }
        };

        /// <summary>
        /// Generates a collection of complex nested structures
        /// </summary>
        public static List<ComplexNested> GenerateComplexNestedList(int count) =>
            Enumerable.Range(1, count).Select(GenerateComplexNested).ToList();

        /// <summary>
        /// Generates primitive arrays
        /// </summary>
        public static int[] GenerateIntArray(int count) =>
            Enumerable.Range(1, count).ToArray();

        public static string[] GenerateStringArray(int count) =>
            Enumerable.Range(1, count).Select(i => $"String {i}").ToArray();

        public static double[] GenerateDoubleArray(int count) =>
            Enumerable.Range(1, count).Select(i => Random.NextDouble() * 1000).ToArray();

        public static bool[] GenerateBoolArray(int count) =>
            Enumerable.Range(1, count).Select(i => i % 2 == 0).ToArray();
    }
}
