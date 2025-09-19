#!/bin/bash

# Script to run all tests with coverage reporting
echo "Running all tests with coverage reporting..."

# Navigate to tests directory
cd "$(dirname "$0")/../Tests" || exit 1

# Clean previous results
rm -rf TestResults/
rm -rf CoverageReports/

# Run tests with coverage collection
echo "Running tests with coverage collection..."
dotnet test Tests.sln \
    --configuration Release \
    --logger "trx;LogFileName=test-results.trx" \
    --collect:"XPlat Code Coverage" \
    --results-directory TestResults \
    --verbosity normal

# Check if tests passed
if [ $? -ne 0 ]; then
    echo "❌ Tests failed!"
    exit 1
fi

echo "✅ Tests completed successfully!"

# Check if coverage files exist
COVERAGE_FILE=$(find TestResults -name "coverage.cobertura.xml" | head -1)

if [ -z "$COVERAGE_FILE" ]; then
    echo "⚠️  No coverage file found. Installing reportgenerator tool..."
    dotnet tool install --global dotnet-reportgenerator-globaltool 2>/dev/null || echo "Reportgenerator already installed"

    # Try to find any coverage files
    COVERAGE_FILE=$(find TestResults -name "*.xml" | head -1)
fi

if [ -n "$COVERAGE_FILE" ]; then
    echo "📊 Generating coverage report from: $COVERAGE_FILE"

    # Create coverage reports directory
    mkdir -p CoverageReports

    # Generate HTML coverage report
    reportgenerator \
        "-reports:$COVERAGE_FILE" \
        "-targetdir:CoverageReports" \
        "-reporttypes:Html;HtmlSummary;Badges;TextSummary" \
        "-title:NetEssentials Test Coverage"

    if [ $? -eq 0 ]; then
        echo "✅ Coverage report generated at: CoverageReports/index.html"

        # Display summary
        if [ -f "CoverageReports/Summary.txt" ]; then
            echo ""
            echo "📈 Coverage Summary:"
            cat CoverageReports/Summary.txt
        fi
    else
        echo "⚠️  Failed to generate coverage report"
    fi
else
    echo "⚠️  No coverage data found"
fi

echo ""
echo "🎯 Test results available at: TestResults/"
echo "📊 Coverage report available at: CoverageReports/"
echo ""
echo "To view coverage report, open: TestResults/../CoverageReports/index.html"