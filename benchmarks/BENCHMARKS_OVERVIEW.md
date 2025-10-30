# Toon.NET Benchmark Suite Overview

## Executive Summary

This comprehensive benchmark suite evaluates the Toon.NET serialization library across 10 distinct benchmark categories, providing deep insights into performance, memory efficiency, and token optimization compared to industry-standard JSON serializers.

## Benchmark Coverage

### 1. **PrimitivesBenchmark** - Foundation Performance
- **Focus**: Basic type serialization
- **Tests**: 13 benchmarks
- **Parameterized**: Array sizes (10, 100, 1000)
- **Purpose**: Establish baseline performance metrics

**Key Scenarios**:
- Primitive arrays (int, string, double, bool)
- Mixed primitive arrays
- Single value serialization
- DateTime handling

### 2. **ObjectSerializationBenchmark** - Object Complexity
- **Focus**: Object serialization with varying complexity
- **Tests**: 6 benchmarks
- **Purpose**: Measure impact of object structure on performance

**Key Scenarios**:
- Simple objects (5 properties)
- Medium complexity (9 properties)
- Nested objects (3+ levels)
- Objects with large child collections

### 3. **ArraySerializationBenchmark** - Collection Performance
- **Focus**: Arrays and collections of objects
- **Tests**: 9 benchmarks
- **Purpose**: Test tabular format optimization

**Key Scenarios**:
- Small (10), medium (100), large (1000) arrays
- Various entity types
- Jagged and nested arrays
- Mixed type collections

### 4. **ComparisonBenchmark** - Industry Comparison
- **Focus**: Head-to-head with JSON serializers
- **Tests**: 18 benchmarks
- **Compared Against**: System.Text.Json, Newtonsoft.Json
- **Purpose**: Demonstrate competitive performance

**Key Scenarios**:
- Single objects (User, Product, Order)
- Arrays (Users, Products, Orders)
- Both indented and compact JSON formats

### 5. **SettingsBenchmark** - Configuration Impact
- **Focus**: ToonSerializerSettings variations
- **Tests**: 10 benchmarks
- **Purpose**: Quantify configuration overhead

**Key Scenarios**:
- Naming policies (default vs camelCase)
- Custom delimiters
- Length markers
- Indentation levels
- Combined settings

### 6. **LargeDatasetBenchmark** - Scalability
- **Focus**: Large-scale data serialization
- **Tests**: 7 benchmarks
- **Parameterized**: Dataset sizes (1K, 5K, 10K)
- **Purpose**: Validate scalability under load

**Key Scenarios**:
- Large arrays of various entities
- Memory pressure testing
- Performance degradation analysis

### 7. **NestedStructuresBenchmark** - Complex Hierarchies
- **Focus**: Deeply nested data structures
- **Tests**: 7 benchmarks
- **Purpose**: Test recursive serialization efficiency

**Key Scenarios**:
- Multi-level nesting (5+ levels)
- Complex nested objects
- Triple-nested lists
- Mixed nested types

### 8. **EdgeCasesBenchmark** - Robustness
- **Focus**: Edge cases and special scenarios
- **Tests**: 12 benchmarks
- **Purpose**: Ensure robust handling of unusual inputs

**Key Scenarios**:
- Empty structures
- Null values
- Special characters and Unicode
- String quoting requirements
- Numeric boundaries
- Extremely long strings
- Very deep nesting

### 9. **TokenEfficiencyBenchmark** - Output Size
- **Focus**: Character count comparison
- **Tests**: 12 benchmarks
- **Returns**: Character counts (not timing)
- **Purpose**: Demonstrate LLM token savings

**Key Scenarios**:
- Toon vs JSON (indented and compact)
- Multiple dataset types
- Real-world data structures

**Expected Results**:
- 30-50% reduction vs JSON indented
- 10-30% reduction vs JSON compact
- Direct correlation to LLM token savings

### 10. **AllocationsBenchmark** - Memory Efficiency
- **Focus**: Memory allocation patterns
- **Tests**: 10 benchmarks
- **Purpose**: Identify allocation hotspots

**Key Scenarios**:
- Single object allocations
- List allocations (small to large)
- Serializer instance creation
- Repeated serialization
- Impact of naming policies

## Total Coverage

- **Total Benchmarks**: ~105+ individual test cases
- **Parameterized Variations**: 3-5x multiplier for parameterized tests
- **Actual Test Runs**: 200+ individual measurements
- **Frameworks Tested**: .NET 8.0 and .NET 9.0

## Performance Metrics

### Collected Metrics
1. **Mean**: Average execution time (primary metric)
2. **Error**: Standard error of the mean
3. **StdDev**: Standard deviation (consistency)
4. **Gen0/Gen1/Gen2**: Garbage collection pressure
5. **Allocated**: Total memory allocated
6. **Rank**: Relative performance ranking

### Comparison Baselines
- **Internal**: Primitive benchmarks as baseline
- **External**: System.Text.Json and Newtonsoft.Json

## Expected Insights

### Performance Insights
1. Toon's performance relative to JSON serializers
2. Impact of configuration options on speed
3. Scalability characteristics
4. Memory allocation patterns
5. GC pressure under various scenarios

### Token Efficiency Insights
1. Character count reduction percentages
2. Best-case scenarios for Toon format
3. Worst-case scenarios (where JSON may be comparable)
4. Real-world data structure efficiency

### Optimization Opportunities
1. Allocation hotspots
2. Configuration trade-offs
3. Format selection guidance (tabular vs list)
4. Performance bottlenecks

## Running the Suite

### Quick Start
```bash
cd benchmarks/Toon.Benchmarks
dotnet run -c Release
```

### Selective Execution
```bash
# Run single benchmark
dotnet run -c Release -- --filter "*Primitives*"

# Run comparison benchmarks only
dotnet run -c Release -- --filter "*Comparison*"

# Run token efficiency analysis
dotnet run -c Release -- --filter "*TokenEfficiency*"
```

### Using Scripts
```bash
# Linux/Mac
./run-benchmarks.sh "*Primitives*"

# Windows
.\run-benchmarks.ps1 -Filter "*Primitives*"
```

## Interpreting Results

### Performance Benchmarks
- **Lower is better** for Mean, Error, StdDev
- **Lower is better** for Allocated memory
- **Rank 1** is fastest
- **Gen0/Gen1/Gen2** indicates GC pressure (lower is better)

### Token Efficiency Benchmarks
- **Returns character count** (not timing)
- **Lower count** = fewer LLM tokens
- Calculate savings: `(JSON - Toon) / JSON * 100%`

### Memory Benchmarks
- Focus on **Allocated** column
- Watch for **Gen0** collections (most common)
- **Gen1/Gen2** collections indicate memory pressure

## Benchmark Design Principles

1. **Realistic Data**: Models represent real-world entities
2. **Consistent Data**: Fixed random seed for reproducibility
3. **Comprehensive Coverage**: Primitives → Objects → Arrays → Nested → Edge Cases
4. **Comparative Analysis**: Direct comparison with JSON
5. **Parameterization**: Test various scales
6. **Memory Focus**: All benchmarks include memory diagnostics

## Data Models

All benchmarks use consistent models from `Models/BenchmarkModels.cs`:

- **User**: Simple entity (5 properties)
- **Product**: Medium complexity (9 properties)
- **Order**: Complex nested (Customer, Address, Items)
- **AnalyticsRecord**: Mixed types with dictionary
- **GitHubRepository**: Real-world structure
- **ComplexNested**: Maximum nesting complexity

Data generated via `Models/DataGenerator.cs` with fixed random seed (42) for reproducibility.

## Technology Stack

- **BenchmarkDotNet 0.14.0**: Industry-standard .NET benchmarking
- **System.Text.Json 9.0.0**: Microsoft's JSON serializer
- **Newtonsoft.Json 13.0.3**: Popular JSON.NET library
- **Toon.NET**: The library under test

## Output Artifacts

After running benchmarks, results are saved in `BenchmarkDotNet.Artifacts/`:

```
BenchmarkDotNet.Artifacts/
├── results/
│   ├── *.csv         # Raw data
│   ├── *.html        # HTML reports
│   └── *.md          # Markdown reports
└── logs/
    └── *.log         # Detailed execution logs
```

## CI/CD Integration

For automated testing:

```bash
# Quick run (shorter warmup)
dotnet run -c Release -- --job short

# Specific benchmark for PR validation
dotnet run -c Release -- --filter "*Comparison*" --job short
```

## Extending the Suite

To add new benchmarks:

1. Create new `*Benchmark.cs` file
2. Add `[MemoryDiagnoser]` attribute
3. Implement `[GlobalSetup]` for initialization
4. Add `[Benchmark]` methods
5. Use `DataGenerator` for consistent test data
6. Update this overview document

## Results Analysis Tools

BenchmarkDotNet provides several analysis tools:

```bash
# Export to multiple formats
dotnet run -c Release -- --exporters json html markdown

# Compare results
dotnet run -c Release -- --filter "*Comparison*" --join

# Statistical analysis
dotnet run -c Release -- --statistical-test

# Memory diagnoser only
dotnet run -c Release -- --memory
```

## Expected Performance Targets

Based on Toon format design goals:

| Metric | Target | Rationale |
|--------|--------|-----------|
| Token Efficiency | 30-50% vs JSON indented | Optimized format |
| Performance | Within 2x of JSON | Acceptable overhead |
| Memory | Similar to JSON | No excessive allocations |
| Scalability | Linear growth | No quadratic algorithms |

## Conclusion

This benchmark suite provides comprehensive, data-driven insights into Toon.NET's performance characteristics. With 200+ test variations across 10 categories, it covers everything from basic primitives to complex real-world scenarios, comparing directly with industry standards.

The results guide optimization efforts, validate design decisions, and demonstrate Toon's token efficiency advantage for LLM applications.

## References

- [BenchmarkDotNet Documentation](https://benchmarkdotnet.org/)
- [Toon Format Specification](https://github.com/johannschopplich/toon)
- [Original Toon Benchmarks](https://github.com/johannschopplich/toon/tree/main/benchmarks)
