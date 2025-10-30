# Quick Start Guide - Toon.NET Benchmarks

## Installation

No additional installation required beyond the Toon.NET solution. The benchmark project is already configured with all dependencies.

## Run Your First Benchmark

### Option 1: Run All Benchmarks (Full Suite)

```bash
cd /workspace/benchmarks/Toon.Benchmarks
dotnet run -c Release
```

⏱️ **Estimated Time**: 30-60 minutes for complete suite

### Option 2: Run a Single Benchmark (Recommended for First Run)

```bash
cd /workspace/benchmarks/Toon.Benchmarks
dotnet run -c Release -- --filter "*PrimitivesBenchmark*"
```

⏱️ **Estimated Time**: 3-5 minutes

### Option 3: Quick Test (Validation)

```bash
cd /workspace/benchmarks/Toon.Benchmarks
dotnet run -c Release -- --filter "*ObjectSerializationBenchmark.Serialize_SimpleObject_User*" --job short
```

⏱️ **Estimated Time**: 30 seconds

## Using Helper Scripts

### Linux/macOS

```bash
# Make script executable (first time only)
chmod +x /workspace/benchmarks/run-benchmarks.sh

# Run all benchmarks
./run-benchmarks.sh

# Run specific benchmark
./run-benchmarks.sh "*Primitives*"

# Run with custom options
./run-benchmarks.sh "*Comparison*" --job short
```

### Windows PowerShell

```powershell
# Run all benchmarks
.\run-benchmarks.ps1

# Run specific benchmark
.\run-benchmarks.ps1 -Filter "*Primitives*"

# Run with custom options
.\run-benchmarks.ps1 -Filter "*Comparison*"

# Get help
.\run-benchmarks.ps1 -Help
```

## Recommended Benchmark Order

For first-time users, run benchmarks in this order:

### 1. Start Simple
```bash
dotnet run -c Release -- --filter "*PrimitivesBenchmark.Serialize_SingleInt*" --job short
```

### 2. Object Serialization
```bash
dotnet run -c Release -- --filter "*ObjectSerializationBenchmark*" --job short
```

### 3. Comparison with JSON
```bash
dotnet run -c Release -- --filter "*ComparisonBenchmark*" --job short
```

### 4. Token Efficiency (Key Metric)
```bash
dotnet run -c Release -- --filter "*TokenEfficiencyBenchmark*"
```

### 5. Full Suite
```bash
dotnet run -c Release
```

## Understanding Output

### Console Output Example

```
// * Summary *

BenchmarkDotNet=v0.13.12, OS=ubuntu 22.04
Intel Core i7-9700K CPU 3.60GHz (Coffee Lake), 1 CPU, 8 logical and 8 physical cores

| Method                  | Mean       | Error    | StdDev   | Rank | Gen0   | Allocated |
|------------------------ |-----------:|---------:|---------:|-----:|-------:|----------:|
| Serialize_SingleInt     |   123.4 ns |  2.1 ns |  1.9 ns |    1 | 0.0076 |      64 B |
| Serialize_SingleString  |   234.5 ns |  3.2 ns |  2.8 ns |    2 | 0.0114 |      96 B |
```

### Key Metrics Explained

- **Mean**: Average execution time (lower is better)
- **Error**: Margin of error
- **StdDev**: Consistency (lower is better)
- **Rank**: Performance ranking (1 = fastest)
- **Gen0**: Garbage collections per 1000 ops (lower is better)
- **Allocated**: Memory allocated (lower is better)

## Results Location

After running benchmarks, find results here:

```
benchmarks/Toon.Benchmarks/BenchmarkDotNet.Artifacts/
├── results/
│   ├── Toon.Benchmarks.PrimitivesBenchmark-report.csv
│   ├── Toon.Benchmarks.PrimitivesBenchmark-report.html    ← Open this!
│   └── Toon.Benchmarks.PrimitivesBenchmark-report.md
└── logs/
    └── *.log
```

**Tip**: Open the `.html` files in your browser for interactive results!

## Common Commands Cheat Sheet

### Running Benchmarks

```bash
# All benchmarks
dotnet run -c Release

# Specific benchmark class
dotnet run -c Release -- --filter "*Primitives*"

# Specific method
dotnet run -c Release -- --filter "*Serialize_User*"

# Multiple patterns (OR)
dotnet run -c Release -- --filter "*Primitives* *Object*"

# Quick run (shorter iterations)
dotnet run -c Release -- --job short

# Dry run (validate benchmarks)
dotnet run -c Release -- --list flat
```

### Export Formats

```bash
# Export to multiple formats
dotnet run -c Release -- --exporters json html markdown

# HTML only (great for sharing)
dotnet run -c Release -- --exporters html

# CSV only (for spreadsheets)
dotnet run -c Release -- --exporters csv
```

### Framework Selection

```bash
# .NET 8.0 only
dotnet run -c Release -f net8.0

# .NET 9.0 only
dotnet run -c Release -f net9.0
```

### Memory Focus

```bash
# Memory diagnoser only
dotnet run -c Release -- --filter "*Allocations*" --memory
```

## Top 5 Most Useful Benchmarks

### 1. Token Efficiency (Primary Goal)
```bash
dotnet run -c Release -- --filter "*TokenEfficiency*"
```
**Why**: Shows character count savings vs JSON

### 2. Performance Comparison
```bash
dotnet run -c Release -- --filter "*ComparisonBenchmark*"
```
**Why**: Direct comparison with System.Text.Json and Newtonsoft.Json

### 3. Real-World Performance
```bash
dotnet run -c Release -- --filter "*ObjectSerialization*"
```
**Why**: Tests with realistic data structures

### 4. Memory Efficiency
```bash
dotnet run -c Release -- --filter "*Allocations*"
```
**Why**: Identifies memory pressure points

### 5. Edge Cases
```bash
dotnet run -c Release -- --filter "*EdgeCases*"
```
**Why**: Validates robustness with unusual inputs

## Troubleshooting

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet build -c Release
```

### "Process is using file" Error

```bash
# Close any open result files or IDE instances
# Delete artifacts folder
rm -rf BenchmarkDotNet.Artifacts
```

### Long Running Time

```bash
# Use --job short for faster runs
dotnet run -c Release -- --job short

# Or filter to specific benchmarks
dotnet run -c Release -- --filter "*Serialize_SingleInt*"
```

### Out of Memory

```bash
# Run benchmarks individually
dotnet run -c Release -- --filter "*PrimitivesBenchmark*"
dotnet run -c Release -- --filter "*ObjectSerializationBenchmark*"
# ... etc
```

## Best Practices

### 1. Always Use Release Mode
```bash
# ✅ Correct
dotnet run -c Release

# ❌ Wrong (10x slower!)
dotnet run
```

### 2. Close Background Applications
- Close browsers, IDEs, and other heavy applications
- Minimize system load for consistent results

### 3. Run on AC Power
- Laptops may throttle CPU on battery
- Disable power saving modes

### 4. Multiple Runs for Validation
- BenchmarkDotNet automatically runs multiple iterations
- If results seem odd, run again to confirm

### 5. Compare Relative Performance
- Focus on relative differences (2x faster)
- Absolute times vary by hardware

## Next Steps

1. ✅ Run a simple benchmark (Primitives)
2. ✅ Review HTML results
3. ✅ Run comparison benchmarks
4. ✅ Analyze token efficiency
5. ✅ Run full suite
6. 📊 Share results
7. 🔍 Identify optimization opportunities

## Getting Help

- **BenchmarkDotNet Docs**: https://benchmarkdotnet.org/
- **List all benchmarks**: `dotnet run -c Release -- --list flat`
- **Get help**: `dotnet run -c Release -- --help`
- **Review logs**: Check `BenchmarkDotNet.Artifacts/logs/`

## Example Workflow

```bash
# 1. Navigate to project
cd /workspace/benchmarks/Toon.Benchmarks

# 2. Quick validation
dotnet run -c Release -- --filter "*Serialize_SingleInt*" --job short

# 3. Review results in BenchmarkDotNet.Artifacts/results/

# 4. Run comparison benchmarks
dotnet run -c Release -- --filter "*ComparisonBenchmark*"

# 5. Check token efficiency
dotnet run -c Release -- --filter "*TokenEfficiency*"

# 6. Open HTML results in browser
# 7. Analyze and share findings
```

## Tips for Success

💡 **Start small**: Run one benchmark first to validate setup  
💡 **Use filters**: Target specific benchmarks to save time  
💡 **Review HTML**: Much easier to read than console output  
💡 **Watch Gen0**: Low GC pressure = better performance  
💡 **Compare ranks**: Rank 1 is fastest, regardless of absolute time  
💡 **Focus on token efficiency**: This is Toon's key advantage  

Happy benchmarking! 🚀
