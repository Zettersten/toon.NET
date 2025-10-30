using System;
using System.Collections.Generic;

namespace Toon.Benchmarks.Models
{
    /// <summary>
    /// Simple user model for benchmarking
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Product model with various data types
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    /// <summary>
    /// Order model with nested objects
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public Customer Customer { get; set; } = new Customer();
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    /// <summary>
    /// Customer model for nested order data
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Address Address { get; set; } = new Address();
    }

    /// <summary>
    /// Address model for deeply nested data
    /// </summary>
    public class Address
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    /// <summary>
    /// Order item for array of objects
    /// </summary>
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    /// <summary>
    /// Analytics data model with mixed types
    /// </summary>
    public class AnalyticsRecord
    {
        public DateTime Timestamp { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string PageUrl { get; set; } = string.Empty;
        public string Referrer { get; set; } = string.Empty;
        public string Browser { get; set; } = string.Empty;
        public string Device { get; set; } = string.Empty;
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// GitHub repository model (from reference benchmark)
    /// </summary>
    public class GitHubRepository
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Stars { get; set; }
        public int Forks { get; set; }
        public int OpenIssues { get; set; }
        public string Language { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Homepage { get; set; } = string.Empty;
        public List<string> Topics { get; set; } = new List<string>();
    }

    /// <summary>
    /// Complex nested structure for stress testing
    /// </summary>
    public class ComplexNested
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<int> Numbers { get; set; } = new List<int>();
        public List<string> Tags { get; set; } = new List<string>();
        public List<SubItem> Items { get; set; } = new List<SubItem>();
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// Sub-item for complex nested structures
    /// </summary>
    public class SubItem
    {
        public int Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public List<double> Metrics { get; set; } = new List<double>();
    }
}
