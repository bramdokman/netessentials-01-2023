# PowerShell script to run tests with coverage reporting
Write-Host "🧪 Running NetEssentials Test Suite with Coverage..." -ForegroundColor Green

# Create coverage output directory
if (!(Test-Path "TestResults/Coverage")) {
    New-Item -ItemType Directory -Path "TestResults/Coverage" -Force | Out-Null
}

# Run unit tests with coverage
Write-Host "📋 Running Unit Tests..." -ForegroundColor Yellow
dotnet test "Tests/NetEssentials.Tests/NetEssentials.Tests.csproj" `
    --configuration Release `
    --collect:"XPlat Code Coverage" `
    --results-directory TestResults/Coverage `
    --logger "console;verbosity=detailed"

# Run integration tests with coverage
Write-Host "🔗 Running Integration Tests..." -ForegroundColor Yellow
dotnet test "Tests/NetEssentials.IntegrationTests/NetEssentials.IntegrationTests.csproj" `
    --configuration Release `
    --collect:"XPlat Code Coverage" `
    --results-directory TestResults/Coverage `
    --logger "console;verbosity=detailed"

# Install reportgenerator tool if not already installed
Write-Host "📊 Installing/Updating ReportGenerator..." -ForegroundColor Yellow
$null = dotnet tool install -g dotnet-reportgenerator-globaltool 2>$null
if ($LASTEXITCODE -ne 0) {
    $null = dotnet tool update -g dotnet-reportgenerator-globaltool
}

# Generate HTML coverage report
Write-Host "📈 Generating Coverage Report..." -ForegroundColor Yellow
reportgenerator `
    -reports:"TestResults/Coverage/**/coverage.cobertura.xml" `
    -targetdir:"TestResults/Coverage/Reports" `
    -reporttypes:"Html;JsonSummary;TextSummary" `
    -title:"NetEssentials Test Coverage Report"

# Display coverage summary
Write-Host ""
Write-Host "📊 Coverage Summary:" -ForegroundColor Cyan
Write-Host "===================" -ForegroundColor Cyan
if (Test-Path "TestResults/Coverage/Reports/Summary.txt") {
    Get-Content "TestResults/Coverage/Reports/Summary.txt"
} else {
    Write-Host "Coverage summary not found. Check TestResults/Coverage/Reports/ for detailed reports." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "✅ Test execution completed!" -ForegroundColor Green
Write-Host "📁 Coverage reports available in: TestResults/Coverage/Reports/" -ForegroundColor Cyan
Write-Host "🌐 Open TestResults/Coverage/Reports/index.html in your browser to view detailed coverage" -ForegroundColor Cyan