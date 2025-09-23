# Testing Guide for netessentials-01-2023

## Overview

This project now includes comprehensive test coverage with unit tests, integration tests, and edge case testing. The testing framework uses xUnit, Moq for mocking, FluentAssertions for readable assertions, and Coverlet for code coverage reporting.

## Test Projects Created

### 1. Shapes.Tests (Exercise 1)
**Location:** `Exercises/Exercise 1/Solution/Drawing/Shapes.Tests/`

Tests for the Shapes library including:
- **ShapeTests.cs**: Base Shape class tests
- **CircleTests.cs**: Circle shape implementation tests
- **RectangleTests.cs**: Rectangle shape implementation tests
- **TriangleTests.cs**: Triangle shape implementation tests
- **PositionTests.cs**: Position struct tests
- **IntegrationTests/ShapeDrawingIntegrationTests.cs**: Integration tests for shape drawing scenarios
- **EdgeCaseTests/EdgeCaseTests.cs**: Edge cases and boundary condition tests

### 2. Shapes.Tests (Exercise 2)
**Location:** `Exercises/Exercise 2/Starter/Drawing/Shapes.Tests/`

Additional comprehensive tests for the Shapes library including:
- **ShapeTests.cs**: Full coverage of all shape types with unit, integration and edge case tests

### 3. WebApp.Tests
**Location:** `Demos/Live/Module 3/WebApp.Tests/`

Tests for the WebApp API including:
- **WeatherForecastTests.cs**: WeatherForecast model tests
- **WeatherForecastControllerTests.cs**: API controller tests

### 4. VuilnisMan.Tests
**Location:** `Demos/Live/Module 4/VuilnisMan.Tests/`

Tests for resource management including:
- **DbWriterTests.cs**: Database writer unit tests, integration tests, and edge cases

### 5. Cerials.Tests
**Location:** `Demos/Live/Module 1/Cerials.Tests/`

Tests for serialization including:
- **PersonTests.cs**: Person class tests with XML serialization, integration tests, and edge cases

### 6. Certificates.Tests
**Location:** `Demos/Module 6/Certificates.Tests/`

Tests for certificate and cryptography operations including:
- **CertificateHandlerTests.cs**: RSA encryption/decryption, certificate handling, integration tests, and edge cases

### 7. GarbageMan.Tests
**Location:** `Demos/Module 4/GarbageMan.Tests/`

Tests for unmanaged resource handling including:
- **UnmanagedResourceTests.cs**: Resource lifecycle tests, dispose pattern tests, and edge cases

## Running Tests

### Quick Start
```bash
# Run all tests with coverage
./run-tests.sh
```

### Individual Test Projects

#### Run Shapes.Tests
```bash
cd "Exercises/Exercise 1/Solution/Drawing"
dotnet test Shapes.Tests/Shapes.Tests.csproj
```

#### Run WebApp.Tests
```bash
cd "Demos/Live/Module 3"
dotnet test WebApp.Tests/WebApp.Tests.csproj
```

### With Coverage Report
```bash
# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura

# Generate HTML report (requires reportgenerator tool)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:TestResults/CoverageReport -reporttypes:Html
```

## Test Categories

### Unit Tests
- Test individual components in isolation
- Mock external dependencies
- Fast execution
- Cover all public methods and properties

### Integration Tests
- Test component interactions
- Verify system behavior with multiple components
- Test realistic scenarios

### Edge Case Tests
- Boundary value testing
- Null handling
- Extreme input values
- Performance under load
- Thread safety

## Coverage Goals

The project aims for the following coverage targets:
- **Line Coverage:** ≥ 80%
- **Branch Coverage:** ≥ 80%
- **Method Coverage:** ≥ 80%

## Test Patterns Used

### AAA Pattern (Arrange-Act-Assert)
All tests follow the AAA pattern for consistency:
```csharp
// Arrange
var shape = new Circle { Radius = 10 };

// Act
shape.Draw(mockDevice.Object);

// Assert
mockDevice.Verify(d => d.DrawCircle(shape), Times.Once);
```

### Mocking with Moq
External dependencies are mocked to isolate units under test:
```csharp
var mockDevice = new Mock<IDevice>();
mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
    .Callback<Circle>(c => capturedCircle = c);
```

### Fluent Assertions
Tests use FluentAssertions for readable test assertions:
```csharp
result.Should().NotBeNull();
result.Count().Should().Be(5);
shape.Color.Should().Be(Color.Black);
```

## Best Practices Implemented

1. **Test Isolation**: Each test is independent and can run in any order
2. **Descriptive Names**: Test methods clearly describe what they test
3. **Single Assertion Principle**: Each test focuses on one behavior
4. **Mock Verification**: Verify mock interactions to ensure correct behavior
5. **Theory Tests**: Use data-driven tests for multiple input scenarios
6. **Edge Case Coverage**: Test boundary conditions and error scenarios
7. **Integration Testing**: Test real-world usage patterns

## Continuous Integration

The project includes configuration for CI/CD pipelines:
- Coverage reports are generated in multiple formats (Cobertura, LCOV, OpenCover)
- Test results are logged with detailed output
- Failed tests cause build failures
- Coverage thresholds are enforced

## Adding New Tests

When adding new functionality:
1. Write tests first (TDD approach)
2. Ensure new code has ≥80% coverage
3. Include unit, integration, and edge case tests
4. Update this guide with new test information

## Troubleshooting

### Common Issues

**Tests not discovered:**
- Ensure test project references are correct
- Check that xUnit packages are installed
- Verify test method has `[Fact]` or `[Theory]` attribute

**Coverage not generated:**
- Install Coverlet.msbuild package
- Check Directory.Build.props is in root
- Ensure `/p:CollectCoverage=true` flag is used

**Mocking errors:**
- Verify mocked interfaces/classes are public
- Check Setup() matches actual method signatures
- Ensure virtual methods for class mocking

## Tools and Dependencies

### Test Frameworks
- **xUnit 2.4.2**: Test framework
- **Moq 4.18.4**: Mocking framework
- **FluentAssertions 6.11.0**: Assertion library

### Coverage Tools
- **Coverlet 3.1.2**: Code coverage collection
- **ReportGenerator**: HTML coverage report generation

### Additional Tools
- **Microsoft.AspNetCore.Mvc.Testing 6.0.11**: Integration testing for ASP.NET Core
- **Microsoft.NET.Test.Sdk 17.3.2**: Test SDK for .NET

## Future Improvements

Potential areas for test enhancement:
1. Add performance benchmarks
2. Implement mutation testing
3. Add contract testing for APIs
4. Create automated UI tests
5. Add load testing scenarios
6. Implement security testing