#!/bin/bash

echo "Running tests with coverage for netessentials-01-2023..."
echo "============================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Create coverage directory
mkdir -p TestResults

# Function to run tests for a project
run_tests() {
    local project_path=$1
    local project_name=$(basename $(dirname "$project_path"))

    echo -e "${YELLOW}Testing $project_name...${NC}"

    dotnet test "$project_path" \
        --collect:"XPlat Code Coverage" \
        --settings:./coverlet.runsettings \
        --results-directory:./TestResults \
        --logger:"console;verbosity=minimal" \
        /p:CollectCoverage=true \
        /p:CoverletOutputFormat=cobertura \
        /p:CoverletOutput=./TestResults/

    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ $project_name tests passed${NC}"
    else
        echo -e "${RED}✗ $project_name tests failed${NC}"
        return 1
    fi
}

# Track overall status
overall_status=0

# Exercise 1 Tests
if [ -f "./Exercises/Exercise 1/Solution/Drawing/Shapes.Tests/Shapes.Tests.csproj" ]; then
    run_tests "./Exercises/Exercise 1/Solution/Drawing/Shapes.Tests/Shapes.Tests.csproj"
    [ $? -ne 0 ] && overall_status=1
fi

# Exercise 2 Tests
if [ -f "./Exercises/Exercise 2/Solution/Drawing/Shapes.Tests/Shapes.Tests.csproj" ]; then
    run_tests "./Exercises/Exercise 2/Solution/Drawing/Shapes.Tests/Shapes.Tests.csproj"
    [ $? -ne 0 ] && overall_status=1
fi

# Exercise 3 Tests
if [ -f "./Exercises/Exercise 3/Solution/RssSolution/Feeds.Tests/Feeds.Tests.csproj" ]; then
    run_tests "./Exercises/Exercise 3/Solution/RssSolution/Feeds.Tests/Feeds.Tests.csproj"
    [ $? -ne 0 ] && overall_status=1
fi

# Exercise 4 Tests
if [ -f "./Exercises/Exercise 4/Solution/Calculator.Tests/Calculator.Tests.csproj" ]; then
    run_tests "./Exercises/Exercise 4/Solution/Calculator.Tests/Calculator.Tests.csproj"
    [ $? -ne 0 ] && overall_status=1
fi

# Demo Tests (if any)
if [ -f "./Demos/Live/Module 3/WebApp.Tests/WebApp.Tests.csproj" ]; then
    run_tests "./Demos/Live/Module 3/WebApp.Tests/WebApp.Tests.csproj"
    [ $? -ne 0 ] && overall_status=1
fi

echo "============================================="

# Generate coverage report summary
if [ -d "./TestResults" ]; then
    echo -e "${YELLOW}Coverage Report Summary:${NC}"

    # Find all coverage files
    coverage_files=$(find ./TestResults -name "coverage.cobertura.xml" 2>/dev/null)

    if [ -n "$coverage_files" ]; then
        echo "Coverage files generated:"
        for file in $coverage_files; do
            echo "  - $file"
        done

        # Install ReportGenerator if not present
        if ! command -v reportgenerator &> /dev/null; then
            echo "Installing ReportGenerator..."
            dotnet tool install -g dotnet-reportgenerator-globaltool
        fi

        # Generate HTML report
        if command -v reportgenerator &> /dev/null; then
            echo "Generating HTML coverage report..."
            reportgenerator \
                -reports:"./TestResults/**/coverage.cobertura.xml" \
                -targetdir:"./TestResults/CoverageReport" \
                -reporttypes:"Html;TextSummary" \
                -verbosity:"Warning"

            if [ -f "./TestResults/CoverageReport/Summary.txt" ]; then
                echo -e "${GREEN}Coverage Summary:${NC}"
                cat "./TestResults/CoverageReport/Summary.txt"
            fi

            echo -e "${GREEN}HTML report generated at: ./TestResults/CoverageReport/index.html${NC}"
        fi
    else
        echo -e "${YELLOW}No coverage files found. Tests may not have run successfully.${NC}"
    fi
fi

echo "============================================="

if [ $overall_status -eq 0 ]; then
    echo -e "${GREEN}All tests passed successfully!${NC}"
else
    echo -e "${RED}Some tests failed. Please review the output above.${NC}"
fi

exit $overall_status