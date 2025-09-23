#!/bin/bash

# Test Coverage Script for netessentials-01-2023
# This script runs all tests and generates coverage reports

echo "========================================="
echo "Running Tests with Coverage Report"
echo "========================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Create coverage directory if it doesn't exist
mkdir -p TestResults/Coverage

# Function to run tests for a project
run_tests() {
    local project_path=$1
    local project_name=$2

    echo ""
    echo -e "${YELLOW}Testing: $project_name${NC}"
    echo "----------------------------------------"

    if [ -f "$project_path" ]; then
        dotnet test "$project_path" \
            --logger "console;verbosity=normal" \
            --collect:"XPlat Code Coverage" \
            /p:CollectCoverage=true \
            /p:CoverletOutputFormat=cobertura \
            /p:CoverletOutput=./TestResults/Coverage/ \
            /p:Exclude="[xunit.*]*%2c[*.Tests]*" \
            /p:ExcludeByAttribute="Obsolete%2cGeneratedCodeAttribute%2cCompilerGeneratedAttribute" \
            /p:SkipAutoProps=true

        if [ $? -eq 0 ]; then
            echo -e "${GREEN}✓ Tests passed for $project_name${NC}"
        else
            echo -e "${RED}✗ Tests failed for $project_name${NC}"
            exit 1
        fi
    else
        echo -e "${YELLOW}⚠ Test project not found: $project_path${NC}"
    fi
}

# Run tests for all test projects
echo "Finding and running all test projects..."

# Shapes.Tests
run_tests "Exercises/Exercise 1/Solution/Drawing/Shapes.Tests/Shapes.Tests.csproj" "Shapes.Tests"

# WebApp.Tests
run_tests "Demos/Live/Module 3/WebApp.Tests/WebApp.Tests.csproj" "WebApp.Tests"

# VuilnisMan.Tests
run_tests "Demos/Live/Module 4/VuilnisMan.Tests/VuilnisMan.Tests.csproj" "VuilnisMan.Tests"

# Cerials.Tests
run_tests "Demos/Live/Module 1/Cerials.Tests/Cerials.Tests.csproj" "Cerials.Tests"

# Certificates.Tests
run_tests "Demos/Module 6/Certificates.Tests/Certificates.Tests.csproj" "Certificates.Tests"

# GarbageMan.Tests
run_tests "Demos/Module 4/GarbageMan.Tests/GarbageMan.Tests.csproj" "GarbageMan.Tests"

# Generate summary report
echo ""
echo "========================================="
echo -e "${GREEN}All Tests Completed!${NC}"
echo "========================================="
echo ""
echo "Coverage reports generated in: TestResults/Coverage/"
echo ""
echo "To view detailed coverage report, run:"
echo "  dotnet tool install -g dotnet-reportgenerator-globaltool"
echo "  reportgenerator -reports:**/coverage.cobertura.xml -targetdir:TestResults/CoverageReport -reporttypes:Html"
echo "  Then open TestResults/CoverageReport/index.html in your browser"
echo ""

# Count total tests
total_tests=$(find . -name "*.Tests.csproj" -type f | wc -l)
echo -e "${GREEN}Total test projects: $total_tests${NC}"

# List all test files
echo ""
echo "Test files created:"
find . -name "*Tests.cs" -type f | while read file; do
    echo "  - $file"
done

exit 0