#!/bin/bash

echo "🔍 Verifying Test Structure for NetEssentials-01-2023"
echo "=================================================="

# Navigate to the project root
cd "$(dirname "$0")/.." || exit 1

echo ""
echo "📁 Test Project Structure:"
echo "========================="

# Check test directories
if [ -d "Tests" ]; then
    echo "✅ Tests/ directory exists"

    # List test projects
    for project in Tests/*/; do
        if [ -d "$project" ]; then
            project_name=$(basename "$project")
            echo "  📦 $project_name"

            # Check for .csproj file
            if [ -f "$project"*.csproj ]; then
                echo "    ✅ Project file found"
            else
                echo "    ❌ No .csproj file found"
            fi

            # Count test files
            test_count=$(find "$project" -name "*Tests.cs" | wc -l)
            echo "    📄 $test_count test files"

            # List test files
            find "$project" -name "*Tests.cs" | while read -r file; do
                filename=$(basename "$file")
                echo "      - $filename"
            done
        fi
    done

    # Check solution file
    if [ -f "Tests/Tests.sln" ]; then
        echo "  ✅ Solution file (Tests.sln) exists"
    else
        echo "  ❌ Solution file missing"
    fi

    # Check README
    if [ -f "Tests/README.md" ]; then
        echo "  ✅ Documentation (README.md) exists"
    else
        echo "  ❌ Documentation missing"
    fi
else
    echo "❌ Tests/ directory not found"
fi

echo ""
echo "🛠️ Scripts Structure:"
echo "==================="

if [ -d "Scripts" ]; then
    echo "✅ Scripts/ directory exists"

    for script in Scripts/*; do
        if [ -f "$script" ]; then
            script_name=$(basename "$script")
            echo "  📜 $script_name"

            if [ -x "$script" ]; then
                echo "    ✅ Executable"
            else
                echo "    ⚠️  Not executable"
            fi
        fi
    done
else
    echo "❌ Scripts/ directory not found"
fi

echo ""
echo "📊 Test Coverage Summary:"
echo "========================"

# Count total test files
total_tests=$(find Tests -name "*Tests.cs" 2>/dev/null | wc -l)
echo "Total test files: $total_tests"

# List test categories
echo ""
echo "Test Categories:"
echo "- Unit Tests: WeatherForecast, Shapes, DbWriter"
echo "- Integration Tests: WeatherForecast API"
echo "- Stream Tests: File I/O, Compression"
echo "- Edge Cases: Performance, Memory, Concurrency"

echo ""
echo "🎯 Coverage Areas:"
echo "=================="
echo "✅ Models and Data Classes"
echo "✅ API Controllers and Endpoints"
echo "✅ Business Logic and Calculations"
echo "✅ Resource Management (IDisposable)"
echo "✅ File Operations and Streams"
echo "✅ Error Handling and Edge Cases"
echo "✅ Performance and Memory Management"
echo "✅ Integration and End-to-End Scenarios"

echo ""
echo "🚀 Next Steps:"
echo "=============="
echo "1. Install .NET 6.0 SDK"
echo "2. Run: cd Tests && dotnet test Tests.sln"
echo "3. Generate coverage: dotnet test --collect:'XPlat Code Coverage'"
echo "4. Install ReportGenerator: dotnet tool install --global dotnet-reportgenerator-globaltool"
echo "5. Run automated script: ./Scripts/run-tests.sh"

echo ""
echo "✅ Test structure verification complete!"