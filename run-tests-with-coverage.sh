#!/bin/bash

# Script to run tests with coverage reporting
echo "🧪 Running NetEssentials Test Suite with Coverage..."

# Create coverage output directory
mkdir -p TestResults/Coverage

# Run unit tests with coverage
echo "📋 Running Unit Tests..."
dotnet test "Tests/NetEssentials.Tests/NetEssentials.Tests.csproj" \
    --configuration Release \
    --collect:"XPlat Code Coverage" \
    --results-directory TestResults/Coverage \
    --logger "console;verbosity=detailed"

# Run integration tests with coverage
echo "🔗 Running Integration Tests..."
dotnet test "Tests/NetEssentials.IntegrationTests/NetEssentials.IntegrationTests.csproj" \
    --configuration Release \
    --collect:"XPlat Code Coverage" \
    --results-directory TestResults/Coverage \
    --logger "console;verbosity=detailed"

# Install reportgenerator tool if not already installed
echo "📊 Installing/Updating ReportGenerator..."
dotnet tool install -g dotnet-reportgenerator-globaltool 2>/dev/null || dotnet tool update -g dotnet-reportgenerator-globaltool

# Generate HTML coverage report
echo "📈 Generating Coverage Report..."
reportgenerator \
    -reports:"TestResults/Coverage/**/coverage.cobertura.xml" \
    -targetdir:"TestResults/Coverage/Reports" \
    -reporttypes:"Html;JsonSummary;TextSummary" \
    -title:"NetEssentials Test Coverage Report"

# Display coverage summary
echo ""
echo "📊 Coverage Summary:"
echo "==================="
if [ -f "TestResults/Coverage/Reports/Summary.txt" ]; then
    cat "TestResults/Coverage/Reports/Summary.txt"
else
    echo "Coverage summary not found. Check TestResults/Coverage/Reports/ for detailed reports."
fi

echo ""
echo "✅ Test execution completed!"
echo "📁 Coverage reports available in: TestResults/Coverage/Reports/"
echo "🌐 Open TestResults/Coverage/Reports/index.html in your browser to view detailed coverage"