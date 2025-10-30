# Toon.NET Benchmark Suite - Quick Index

## 📁 Project Files

### Main Benchmark Files
- **Program.cs** - Entry point with BenchmarkSwitcher
- **BenchmarkConfig.cs** - Custom BenchmarkDotNet configurations
- **Toon.Benchmarks.csproj** - Project file with dependencies

### Benchmark Classes (10 Categories)

1. **PrimitivesBenchmark.cs** - Primitive type serialization
   - 13 benchmarks | Parameterized (10, 100, 1000 items)
   - Tests: int[], string[], double[], bool[], mixed[], single values, DateTime

2. **ObjectSerializationBenchmark.cs** - Object complexity
   - 6 benchmarks | Simple → Complex
   - Tests: User, Product, Order, nested objects

3. **ArraySerializationBenchmark.cs** - Array handling
   - 9 benchmarks | Various sizes
   - Tests: Small/medium/large arrays, jagged arrays, nested lists

4. **ComparisonBenchmark.cs** - vs JSON serializers
   - 18 benchmarks | Toon vs System.Text.Json vs Newtonsoft.Json
   - Tests: Objects and arrays with different serializers

5. **SettingsBenchmark.cs** - Configuration impact
   - 10 benchmarks | Different ToonSerializerSettings
   - Tests: Naming policies, delimiters, length markers, indentation

6. **LargeDatasetBenchmark.cs** - Scalability
   - 7 benchmarks | Parameterized (1K, 5K, 10K items)
   - Tests: Large arrays of various entities

7. **NestedStructuresBenchmark.cs** - Deep nesting
   - 7 benchmarks | Complex hierarchies
   - Tests: Multi-level nesting, triple-nested lists

8. **EdgeCasesBenchmark.cs** - Robustness
   - 12 benchmarks | Special scenarios
   - Tests: Empty structures, nulls, special chars, Unicode, boundaries

9. **TokenEfficiencyBenchmark.cs** - Output size
   - 12 benchmarks | Character count comparison
   - Tests: Toon vs JSON (indented/compact) across datasets

10. **AllocationsBenchmark.cs** - Memory efficiency
    - 10 benchmarks | Allocation patterns
    - Tests: Various data sizes and configurations

### Model Files

- **Models/BenchmarkModels.cs** - 11 test data models
  - User, Product, Order, Customer, Address, OrderItem
  - AnalyticsRecord, GitHubRepository, ComplexNested, SubItem

- **Models/DataGenerator.cs** - Test data generation
  - Fixed seed (42) for reproducibility
  - Generates realistic test data for all models

## 📚 Documentation Files

### Getting Started
1. **QUICKSTART.md** - Start here! Step-by-step guide
2. **README.md** - Comprehensive documentation
3. **BENCHMARKS_OVERVIEW.md** - In-depth analysis guide
4. **SUMMARY.md** - Project summary and statistics
5. **INDEX.md** - This file

### Configuration & Scripts
- **run-benchmarks.sh** - Linux/Mac runner script
- **run-benchmarks.ps1** - Windows PowerShell script
- **.gitignore** - Excludes BenchmarkDotNet artifacts
- **.github-workflows-example.yml** - CI/CD workflow example
- **FIXES.md** - Compilation fixes applied

## 🎯 Quick Access

### Run Commands

```bash
# Quick validation (30 seconds)
dotnet run -c Release -- --filter "*Serialize_SingleInt*" --job short

# Single category (3-5 minutes)
dotnet run -c Release -- --filter "*PrimitivesBenchmark*"

# Token efficiency (5-10 minutes)
dotnet run -c Release -- --filter "*TokenEfficiency*"

# Comparison with JSON (10-15 minutes)
dotnet run -c Release -- --filter "*Comparison*"

# Full suite (30-60 minutes)
dotnet run -c Release
```

### Using Scripts

```bash
# Linux/Mac
cd /workspace/benchmarks
./run-benchmarks.sh "*Primitives*"

# Windows
cd \workspace\benchmarks
.\run-benchmarks.ps1 -Filter "*Primitives*"
```

## 📊 Statistics

- **Total Files**: 22
- **C# Source Files**: 13
- **Benchmark Classes**: 10
- **Test Models**: 11
- **Individual Benchmarks**: 104+
- **Test Variations**: 200+ (with parameterization)
- **Lines of Code**: ~1,450
- **Lines of Documentation**: ~1,600
- **Target Frameworks**: .NET 8.0, .NET 9.0

## 🔍 Find What You Need

### Need to...

**Run benchmarks?**
→ Start with **QUICKSTART.md**

**Understand what's being tested?**
→ Read **BENCHMARKS_OVERVIEW.md**

**Learn usage and best practices?**
→ Check **README.md**

**See project statistics?**
→ Review **SUMMARY.md**

**Quick reference?**
→ Use **INDEX.md** (this file)

**Set up CI/CD?**
→ Copy **.github-workflows-example.yml**

**Add custom test data?**
→ Edit **Models/DataGenerator.cs**

**Create new benchmark?**
→ Follow pattern in existing *Benchmark.cs files

## 🏆 Key Features

✅ **Comprehensive**: 10 categories, 200+ test variations  
✅ **Production-Ready**: Follows best practices, fully documented  
✅ **Comparative**: Direct comparison with System.Text.Json & Newtonsoft.Json  
✅ **Token-Focused**: Dedicated efficiency benchmarks for LLM optimization  
✅ **Memory-Aware**: All benchmarks track allocations and GC pressure  
✅ **Cross-Platform**: Scripts for Linux, Mac, and Windows  
✅ **CI/CD Ready**: Example GitHub Actions workflow included  
✅ **Developer-Friendly**: Extensive docs, quick start guides, examples  

## 🚀 Getting Started (3 Steps)

1. **Navigate**: `cd /workspace/benchmarks/Toon.Benchmarks`
2. **Run**: `dotnet run -c Release -- --filter "*Primitives*" --job short`
3. **Review**: Open `BenchmarkDotNet.Artifacts/results/*.html`

That's it! 🎉

## 📖 Documentation Quick Links

| Document | Purpose | Time to Read |
|----------|---------|--------------|
| QUICKSTART.md | Get started fast | 5 min |
| README.md | Complete guide | 15 min |
| BENCHMARKS_OVERVIEW.md | Deep dive | 20 min |
| SUMMARY.md | Project stats | 10 min |
| INDEX.md | Quick reference | 2 min |

## 🎓 Learning Path

1. Read **INDEX.md** (you are here!)
2. Follow **QUICKSTART.md** and run first benchmark
3. Review results in HTML format
4. Read **README.md** for detailed usage
5. Explore **BENCHMARKS_OVERVIEW.md** for insights
6. Review **SUMMARY.md** for context
7. Run full suite and analyze results
8. Share findings with team

---

**Need Help?** Check QUICKSTART.md → Troubleshooting section  
**Ready to Run?** `cd Toon.Benchmarks && dotnet run -c Release`  
**Want Details?** Open BENCHMARKS_OVERVIEW.md  

**Happy Benchmarking! 🚀**
