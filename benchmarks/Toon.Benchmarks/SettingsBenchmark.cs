using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Toon.Benchmarks.Models;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for different ToonSerializer settings
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class SettingsBenchmark
    {
        private ToonSerializer defaultSerializer = null!;
        private ToonSerializer camelCaseSerializer = null!;
        private ToonSerializer customDelimiterSerializer = null!;
        private ToonSerializer lengthMarkerSerializer = null!;
        private ToonSerializer customIndentSerializer = null!;
        private ToonSerializer allOptionsSerializer = null!;
        
        private List<User> userList = null!;
        private List<Product> productList = null!;
        private Order order = null!;

        [GlobalSetup]
        public void Setup()
        {
            // Default settings
            defaultSerializer = new ToonSerializer();

            // Camel case naming
            camelCaseSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                PropertyNamingPolicy = ToonNamingPolicy.CamelCase
            });

            // Custom delimiter (semicolon)
            customDelimiterSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                Delimiter = ';'
            });

            // Length marker
            lengthMarkerSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                LengthMarker = '#'
            });

            // Custom indentation
            customIndentSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                Indent = 4
            });

            // All options combined
            allOptionsSerializer = new ToonSerializer(new ToonSerializerSettings
            {
                PropertyNamingPolicy = ToonNamingPolicy.CamelCase,
                Delimiter = ';',
                LengthMarker = '#',
                Indent = 4
            });

            userList = DataGenerator.GenerateUsers(100);
            productList = DataGenerator.GenerateProducts(100);
            order = DataGenerator.GenerateOrder(1);
        }

        // Naming Policy Comparison
        [Benchmark(Baseline = true)]
        public string Default_Naming_UserArray() => defaultSerializer.Serialize(userList);

        [Benchmark]
        public string CamelCase_Naming_UserArray() => camelCaseSerializer.Serialize(userList);

        // Delimiter Comparison
        [Benchmark]
        public string Default_Delimiter_ProductArray() => defaultSerializer.Serialize(productList);

        [Benchmark]
        public string Semicolon_Delimiter_ProductArray() => customDelimiterSerializer.Serialize(productList);

        // Length Marker Comparison
        [Benchmark]
        public string No_LengthMarker_Order() => defaultSerializer.Serialize(order);

        [Benchmark]
        public string With_LengthMarker_Order() => lengthMarkerSerializer.Serialize(order);

        // Indentation Comparison
        [Benchmark]
        public string Indent_2Spaces_Order() => defaultSerializer.Serialize(order);

        [Benchmark]
        public string Indent_4Spaces_Order() => customIndentSerializer.Serialize(order);

        // All Options Combined
        [Benchmark]
        public string Default_Settings_UserArray() => defaultSerializer.Serialize(userList);

        [Benchmark]
        public string Custom_AllSettings_UserArray() => allOptionsSerializer.Serialize(userList);
    }
}
