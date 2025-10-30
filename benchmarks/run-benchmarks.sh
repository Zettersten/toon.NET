#!/bin/bash

# Toon.NET Benchmark Runner Script
# Usage: ./run-benchmarks.sh [filter] [options]

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$SCRIPT_DIR/Toon.Benchmarks"

echo "======================================"
echo "   Toon.NET Benchmark Suite Runner   "
echo "======================================"
echo ""

# Check if running in Release mode
CONFIG="Release"

# Default filter (run all)
FILTER="*"

# Parse arguments
if [ $# -gt 0 ]; then
    FILTER="$1"
    shift
fi

echo "Configuration: $CONFIG"
echo "Filter: $FILTER"
echo ""

# Build the project
echo "Building benchmark project..."
dotnet build "$PROJECT_DIR" -c $CONFIG --nologo

echo ""
echo "Starting benchmarks..."
echo "======================================"
echo ""

# Run benchmarks
cd "$PROJECT_DIR"
dotnet run -c $CONFIG --no-build -- --filter "$FILTER" "$@"

echo ""
echo "======================================"
echo "Benchmarks complete!"
echo "Results saved to: $PROJECT_DIR/BenchmarkDotNet.Artifacts"
echo ""
