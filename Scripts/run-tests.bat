@echo off
REM Script to run all tests with coverage reporting on Windows

echo Running all tests with coverage reporting...

REM Navigate to tests directory
cd /d "%~dp0..\Tests"

REM Clean previous results
if exist TestResults rmdir /s /q TestResults
if exist CoverageReports rmdir /s /q CoverageReports

REM Run tests with coverage collection
echo Running tests with coverage collection...
dotnet test Tests.sln ^
    --configuration Release ^
    --logger "trx;LogFileName=test-results.trx" ^
    --collect:"XPlat Code Coverage" ^
    --results-directory TestResults ^
    --verbosity normal

if %ERRORLEVEL% neq 0 (
    echo ❌ Tests failed!
    exit /b 1
)

echo ✅ Tests completed successfully!

REM Find coverage file
for /r TestResults %%i in (coverage.cobertura.xml) do set COVERAGE_FILE=%%i

if "%COVERAGE_FILE%"=="" (
    echo ⚠️  No coverage file found. Installing reportgenerator tool...
    dotnet tool install --global dotnet-reportgenerator-globaltool >nul 2>&1

    REM Try to find any coverage files
    for /r TestResults %%i in (*.xml) do set COVERAGE_FILE=%%i
)

if not "%COVERAGE_FILE%"=="" (
    echo 📊 Generating coverage report from: %COVERAGE_FILE%

    REM Create coverage reports directory
    mkdir CoverageReports 2>nul

    REM Generate HTML coverage report
    reportgenerator ^
        "-reports:%COVERAGE_FILE%" ^
        "-targetdir:CoverageReports" ^
        "-reporttypes:Html;HtmlSummary;Badges;TextSummary" ^
        "-title:NetEssentials Test Coverage"

    if %ERRORLEVEL% equ 0 (
        echo ✅ Coverage report generated at: CoverageReports\index.html

        REM Display summary
        if exist "CoverageReports\Summary.txt" (
            echo.
            echo 📈 Coverage Summary:
            type CoverageReports\Summary.txt
        )
    ) else (
        echo ⚠️  Failed to generate coverage report
    )
) else (
    echo ⚠️  No coverage data found
)

echo.
echo 🎯 Test results available at: TestResults\
echo 📊 Coverage report available at: CoverageReports\
echo.
echo To view coverage report, open: CoverageReports\index.html