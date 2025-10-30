using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Order;

namespace Toon.Benchmarks
{
    /// <summary>
    /// Custom BenchmarkDotNet configuration for Toon benchmarks
    /// </summary>
    public class DefaultBenchmarkConfig : ManualConfig
    {
        public DefaultBenchmarkConfig()
        {
            // Add memory diagnoser for all benchmarks
            AddDiagnoser(MemoryDiagnoser.Default);
            
            // Add standard exporters
            AddExporter(CsvExporter.Default);
            AddExporter(MarkdownExporter.GitHub);
            AddExporter(HtmlExporter.Default);
            
            // Add console logger
            AddLogger(ConsoleLogger.Default);
            
            // Add columns
            AddColumn(StatisticColumn.Mean);
            AddColumn(StatisticColumn.Error);
            AddColumn(StatisticColumn.StdDev);
            AddColumn(RankColumn.Arabic);
            
            // Set orderer (fastest to slowest)
            WithOrderer(new DefaultOrderer(SummaryOrderPolicy.FastestToSlowest));
            
            // Summary style
            WithSummaryStyle(BenchmarkDotNet.Reports.SummaryStyle.Default
                .WithRatioStyle(RatioStyle.Trend));
        }
    }

    /// <summary>
    /// Quick benchmark configuration for faster iteration during development
    /// </summary>
    public class QuickBenchmarkConfig : ManualConfig
    {
        public QuickBenchmarkConfig()
        {
            AddJob(Job.Default
                .WithWarmupCount(1)
                .WithIterationCount(3));
            
            AddDiagnoser(MemoryDiagnoser.Default);
            AddExporter(MarkdownExporter.Console);
            AddLogger(ConsoleLogger.Default);
        }
    }
}
