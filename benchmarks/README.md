# Toon.NET Benchmarks

Comprehensive benchmark suite for Toon.NET serialization library using BenchmarkDotNet.

## Quick Start

```bash
# Run all benchmarks
dotnet run -c Release --project benchmarks/Toon.Benchmarks

# Run specific benchmark
dotnet run -c Release --project benchmarks/Toon.Benchmarks -- --filter "*PrimitivesBenchmark*"

# Run with specific framework
dotnet run -c Release --project benchmarks/Toon.Benchmarks -f net9.0
```

## Benchmark Suites

### 1. PrimitivesBenchmark
Tests serialization performance of primitive types and primitive arrays:
- Integer arrays (various sizes: 10, 100, 1000)
- String arrays
- Double arrays
- Boolean arrays
- Mixed primitive arrays
- Single primitives (int, string, double, bool, null)
- DateTime and DateTimeOffset

**Purpose**: Establishes baseline performance for the simplest serialization scenarios.

### 2. ObjectSerializationBenchmark
Measures serialization of objects with varying complexity:
- Simple objects (User with 5 properties)
- Medium complexity (Product with 9 properties)
- Complex nested objects (Order with Customer, Address, Items)
- Objects with many child items

**Purpose**: Evaluates performance across different object complexity levels.

### 3. ArraySerializationBenchmark
Benchmarks array and collection serialization:
- Small arrays (10 items)
- Medium arrays (100 items)
- Large arrays (1000 items)
- Different object types (Users, Products, Orders)
- Jagged arrays
- Nested lists
- Mixed type arrays

**Purpose**: Tests tabular format optimization and array handling efficiency.

### 4. ComparisonBenchmark
Head-to-head comparison with JSON serializers:
- Toon vs System.Text.Json
- Toon vs Newtonsoft.Json
- Various data types (simple objects, complex nested, arrays)
- Both indented and compact JSON formats

**Purpose**: Demonstrates performance relative to industry-standard serializers.

### 5. SettingsBenchmark
Tests impact of different ToonSerializerSettings:
- Default settings vs custom configurations
- Naming policies (default vs camelCase)
- Custom delimiters (comma vs semicolon)
- Length markers (with and without)
- Indentation levels (2 spaces vs 4 spaces)
- Combined settings

**Purpose**: Helps understand performance cost of configuration options.

### 6. LargeDatasetBenchmark
Stress tests with large datasets:
- Parameterized sizes: 1000, 5000, 10000 items
- Various entity types
- Large primitive arrays
- Memory pressure scenarios

**Purpose**: Evaluates scalability and performance under load.

### 7. NestedStructuresBenchmark
Tests deeply nested and complex data structures:
- Complex nested objects with multiple levels
- Triple-nested lists
- Orders with nested customers and items
- Mixed nested types
- Manual deep nesting (5+ levels)

**Purpose**: Validates performance with real-world complex data structures.

### 8. EdgeCasesBenchmark
Covers edge cases and special scenarios:
- Empty objects and lists
- Null values
- Special characters requiring quoting
- Unicode characters (emoji, international)
- Strings that look like keywords (true, false, null)
- Sparse data
- Extremely long strings
- Very deep nesting (10 levels)
- DateTime boundaries
- Numeric edge cases (min/max values, NaN, infinity)

**Purpose**: Ensures robust handling of unusual inputs.

### 9. TokenEfficiencyBenchmark
Measures output size (character count):
- Toon vs JSON (indented)
- Toon vs JSON (compact)
- Multiple datasets (Users, Products, Orders, Repositories)
- Returns character count for analysis

**Purpose**: Demonstrates token efficiency - smaller output means fewer LLM tokens.

### 10. AllocationsBenchmark
Focuses specifically on memory allocations:
- Single object allocations
- Small, medium, and large list allocations
- Array allocations
- Complex object allocations
- Serializer instance creation
- Repeated serialization

**Purpose**: Identifies memory allocation patterns and potential optimizations.

## Running Benchmarks

### Prerequisites

```bash
# Restore dependencies
dotnet restore

# Build in Release mode (required for accurate benchmarks)
dotnet build -c Release
```

### Run All Benchmarks

```bash
cd benchmarks/Toon.Benchmarks
dotnet run -c Release
```

### Run Specific Benchmark

```bash
# Run primitives benchmark only
dotnet run -c Release -- --filter "*PrimitivesBenchmark*"

# Run comparison benchmark only
dotnet run -c Release -- --filter "*ComparisonBenchmark*"

# Run specific method
dotnet run -c Release -- --filter "*Serialize_User*"
```

### Run with Specific Options

```bash
# Export to different formats
dotnet run -c Release -- --exporters json html markdown

# Run with specific job
dotnet run -c Release -- --job short

# Run with memory diagnoser only
dotnet run -c Release -- --memory

# List all available benchmarks
dotnet run -c Release -- --list flat
```

### Framework Selection

```bash
# Run on .NET 8.0 only
dotnet run -c Release -f net8.0

# Run on .NET 9.0 only
dotnet run -c Release -f net9.0
```

## Analyzing Results

BenchmarkDotNet generates results in the `BenchmarkDotNet.Artifacts` folder:

- **results/** - Benchmark results in various formats (CSV, HTML, Markdown)
- **logs/** - Detailed execution logs
- **reports/** - HTML reports with charts

### Key Metrics

- **Mean**: Average execution time
- **Error**: Standard error of the mean
- **StdDev**: Standard deviation
- **Gen0/Gen1/Gen2**: Garbage collection counts (per 1000 operations)
- **Allocated**: Total memory allocated
- **Rank**: Relative ranking (1 = fastest)

## Best Practices

1. **Always run in Release mode** - Debug builds have significant overhead
2. **Close other applications** - Minimize background processes
3. **Run on AC power** - Laptops may throttle on battery
4. **Use consistent hardware** - Compare results on same machine
5. **Multiple runs** - BenchmarkDotNet automatically does multiple iterations
6. **Check for outliers** - Review standard deviation for consistency

## Continuous Integration

To run benchmarks in CI/CD pipelines:

```bash
# Quick run (shorter warmup/iteration counts)
dotnet run -c Release -- --job short --filter "*ComparisonBenchmark*"

# Run without user prompt
dotnet run -c Release -- --filter "*" --join
```

## Interpreting Token Efficiency

The `TokenEfficiencyBenchmark` returns character counts. To estimate token savings:

1. Run the benchmark
2. Compare Toon output size vs JSON output size
3. Calculate percentage reduction: `(JSON_Size - Toon_Size) / JSON_Size * 100`

Example:
- JSON Indented: 50,000 characters
- Toon: 30,000 characters
- Savings: 40% fewer characters → ~40% fewer tokens for LLMs

## Contributing

When adding new benchmarks:

1. Follow existing naming conventions
2. Use `[MemoryDiagnoser]` for allocation tracking
3. Include `[GlobalSetup]` for data initialization
4. Add `[Params]` for parameterized tests when appropriate
5. Use `[Benchmark(Baseline = true)]` for baseline comparison
6. Document the benchmark's purpose in XML comments
7. Use DataGenerator for consistent test data

## Project Structure

```
benchmarks/
└── Toon.Benchmarks/
    ├── Models/
    │   ├── BenchmarkModels.cs        # Test data models
    │   └── DataGenerator.cs          # Test data generation
    ├── PrimitivesBenchmark.cs        # Primitive type tests
    ├── ObjectSerializationBenchmark.cs  # Object tests
    ├── ArraySerializationBenchmark.cs   # Array/collection tests
    ├── ComparisonBenchmark.cs        # vs JSON serializers
    ├── SettingsBenchmark.cs          # Configuration options
    ├── LargeDatasetBenchmark.cs      # Scalability tests
    ├── NestedStructuresBenchmark.cs  # Complex nesting
    ├── EdgeCasesBenchmark.cs         # Edge cases
    ├── TokenEfficiencyBenchmark.cs   # Output size comparison
    ├── AllocationsBenchmark.cs       # Memory allocations
    ├── Program.cs                    # Entry point
    └── Toon.Benchmarks.csproj        # Project file
```

## References

- [BenchmarkDotNet Documentation](https://benchmarkdotnet.org/)
- [Toon Specification](https://github.com/johannschopplich/toon)
- [Original Toon Benchmarks](https://github.com/johannschopplich/toon/tree/main/benchmarks)

## License

MIT - See LICENSE.md in root directory
