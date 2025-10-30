using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Benchmarks for edge cases and special scenarios
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class EdgeCasesBenchmark
    {
        private ToonSerializer serializer = null!;
        private object emptyObject = null!;
        private List<object> emptyList = null!;
        private object objectWithNulls = null!;
        private object objectWithSpecialChars = null!;
        private object objectWithUnicode = null!;
        private string[] stringsRequiringQuoting = null!;
        private object?[] arrayWithNulls = null!;
        private Dictionary<string, object?> sparseData = null!;
        private object extremelyLongString = null!;
        private object veryDeepNesting = null!;

        [GlobalSetup]
        public void Setup()
        {
            serializer = new ToonSerializer();
            
            // Empty structures
            emptyObject = new { };
            emptyList = new List<object>();
            
            // Object with null values
            objectWithNulls = new
            {
                Name = "Test",
                Value = (string?)null,
                Number = (int?)null,
                Flag = (bool?)null
            };
            
            // Strings with special characters
            objectWithSpecialChars = new
            {
                WithComma = "value, with, commas",
                WithQuotes = "value \"with\" quotes",
                WithNewline = "value\nwith\nnewlines",
                WithTab = "value\twith\ttabs",
                WithBackslash = "value\\with\\backslashes",
                WithColon = "value: with: colons",
                WithBrackets = "value [with] brackets",
                WithBraces = "value {with} braces"
            };
            
            // Unicode characters
            objectWithUnicode = new
            {
                Emoji = "Hello 👋 World 🌍",
                Chinese = "你好世界",
                Arabic = "مرحبا بالعالم",
                Russian = "Привет мир",
                Mixed = "Test 测试 тест 🎉"
            };
            
            // Strings requiring quoting
            stringsRequiringQuoting = new[]
            {
                "true", "false", "null",
                "123", "3.14", "-42",
                "value with spaces",
                " leading space",
                "trailing space ",
                "",
                ":",
                "[",
                "]",
                "{",
                "}",
                "-"
            };
            
            // Array with nulls
            arrayWithNulls = new object?[]
            {
                1,
                null,
                "test",
                null,
                true,
                null
            };
            
            // Sparse data (dictionary-like)
            sparseData = new Dictionary<string, object?>
            {
                { "key1", "value1" },
                { "key2", null },
                { "key3", 123 },
                { "key4", null },
                { "key5", true }
            };
            
            // Extremely long string
            extremelyLongString = new
            {
                LongText = new string('a', 10000)
            };
            
            // Very deep nesting (10 levels)
            object current = new { Value = "Deep" };
            for (int i = 0; i < 9; i++)
            {
                current = new { Nested = current };
            }
            veryDeepNesting = current;
        }

        [Benchmark]
        public string Serialize_EmptyObject() => serializer.Serialize(emptyObject);

        [Benchmark]
        public string Serialize_EmptyList() => serializer.Serialize(emptyList);

        [Benchmark]
        public string Serialize_ObjectWithNulls() => serializer.Serialize(objectWithNulls);

        [Benchmark]
        public string Serialize_SpecialCharacters() => serializer.Serialize(objectWithSpecialChars);

        [Benchmark]
        public string Serialize_UnicodeCharacters() => serializer.Serialize(objectWithUnicode);

        [Benchmark]
        public string Serialize_StringsRequiringQuotes() => serializer.Serialize(stringsRequiringQuoting);

        [Benchmark]
        public string Serialize_ArrayWithNulls() => serializer.Serialize(arrayWithNulls);

        [Benchmark]
        public string Serialize_SparseData() => serializer.Serialize(sparseData);

        [Benchmark]
        public string Serialize_ExtremelyLongString() => serializer.Serialize(extremelyLongString);

        [Benchmark]
        public string Serialize_VeryDeepNesting() => serializer.Serialize(veryDeepNesting);

        [Benchmark]
        public string Serialize_DateTimeBoundary()
        {
            var data = new
            {
                MinValue = DateTime.MinValue,
                MaxValue = DateTime.MaxValue,
                Now = DateTime.UtcNow,
                Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };
            return serializer.Serialize(data);
        }

        [Benchmark]
        public string Serialize_NumericEdgeCases()
        {
            var data = new
            {
                IntMin = int.MinValue,
                IntMax = int.MaxValue,
                LongMin = long.MinValue,
                LongMax = long.MaxValue,
                DoubleMin = double.MinValue,
                DoubleMax = double.MaxValue,
                DoubleNaN = double.NaN,
                DoubleInfinity = double.PositiveInfinity,
                DecimalMin = decimal.MinValue,
                DecimalMax = decimal.MaxValue,
                Zero = 0,
                NegativeZero = -0.0
            };
            return serializer.Serialize(data);
        }
    }
}
