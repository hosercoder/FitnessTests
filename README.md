# FitnessTests

A .NET 8 code quality analyzer that evaluates C# code against various fitness metrics using Roslyn syntax analysis with automatic test discovery and high-performance async execution.

## Overview

FitnessTests is a comprehensive static code analysis tool that measures code quality and complexity using multiple fitness tests. It leverages the Microsoft CodeAnalysis (Roslyn) library to parse and analyze C# syntax trees, providing insights into code maintainability, performance characteristics, and architectural quality.

**Key Features:**
- ?? **Automatic Test Discovery** - Dynamically finds all fitness tests using reflection
- ? **Async Parallel Execution** - High-performance concurrent test execution
- ?? **Comprehensive Analysis** - Time/space complexity, inheritance depth, cyclomatic complexity
- ??? **Extensible Architecture** - Easy to add custom fitness tests
- ?? **Enterprise Ready** - Robust error handling, performance monitoring, cancellation support

## Core Fitness Tests

The project includes four comprehensive fitness tests with configurable thresholds:

### 1. Cyclomatic Complexity Test
- **Purpose**: Measures the complexity of code by counting decision points
- **Default Threshold**: 10 (configurable)
- **Analyzes**: 
  - If statements and conditional expressions
  - For/While/Foreach loops
  - Switch cases and pattern matching
  - Logical operators (AND/OR)
  - Exception handling (try/catch blocks)

### 2. Enhanced Big O Complexity Test
- **Purpose**: Comprehensive algorithmic complexity analysis including time and space complexity
- **Default Threshold**: O(n) - Linear complexity (configurable using BigOComplexity enum)
- **Analyzes**: 
  - **Time Complexity**: Loop nesting patterns, recursion detection
  - **Space Complexity**: Data structure allocations, recursive call stack usage
  - **Supported Complexities**: O(1), O(log n), O(n), O(n log n), O(n²), O(n³), O(2^n), O(n!)
  - **Advanced Features**: 
    - Recursive pattern detection (exponential complexity)
    - Data structure allocation analysis
    - Multiple loop type support (for, while, foreach, do-while)
    - Maximum nesting depth calculation

### 3. Inheritance Depth Test
- **Purpose**: Ensures inheritance hierarchies remain manageable
- **Default Threshold**: 3 levels (configurable)
- **Analyzes**: 
  - Class inheritance chains
  - Deep inheritance anti-patterns
  - Interface implementation depth

### 4. Automatic Test Discovery System
- **Purpose**: Dynamically discovers all fitness tests using reflection
- **Features**:
  - Zero-configuration test registration
  - Robust error handling with fallback mechanisms
  - Extensible plugin-like architecture
  - Consistent test name formatting

## Analysis Tools

### ?? Synchronous FitnessAnalyzer
Perfect for simple analysis scenarios with automatic test discovery:

```csharp
// Automatically discovers all IFitnessTest implementations
var analyzer = new FitnessAnalyzer();
var results = analyzer.AnalyzeCode(code);

// Inspect discovered tests
Console.WriteLine($"Found {analyzer.GetAllTests().Count()} fitness tests:");
foreach (var testName in analyzer.GetTestNames())
{
    Console.WriteLine($"  ? {testName}");
}
```

### ? AsyncFitnessTestFactory
High-performance parallel execution for enterprise scenarios:

```csharp
// Configure for high-performance analysis
var options = new AsyncFitnessTestOptions
{
    MaxDegreeOfParallelism = Environment.ProcessorCount,
    TestTimeout = TimeSpan.FromSeconds(30),
    CyclomaticThreshold = 15,
    BigOThreshold = (int)BigOComplexity.ON2
};

var factory = new AsyncFitnessTestFactory(options);

// Analyze single code sample
var result = await factory.AnalyzeCodeAsync(code);
Console.WriteLine($"Completed in {result.TotalExecutionTime.TotalMilliseconds}ms");

// Batch process multiple files
var codeSamples = new Dictionary<string, string>
{
    ["Service1"] = File.ReadAllText("Service1.cs"),
    ["Service2"] = File.ReadAllText("Service2.cs")
};
var batchResults = await factory.AnalyzeMultipleCodeSamplesAsync(codeSamples);
```

## Project Structure

```
FitnessTests/
??? src/
?   ??? FitnessTests.Library/
?       ??? Interfaces/
?       ?   ??? IFitnessTest.cs                     # Core fitness test interface
?       ?   ??? IAsyncFitnessTest.cs                # Async fitness test interface
?       ??? Models/
?       ?   ??? FitnessResult.cs                    # Test result data structure
?       ?   ??? BigOAnalysisResult.cs               # Detailed Big O analysis results
?       ??? Enums/
?       ?   ??? BigOComplexity.cs                   # Big O notation enum
?       ??? CyclomaticComplexityTest.cs             # Cyclomatic complexity analyzer
?       ??? BigOTest.cs                             # Enhanced Big O complexity analyzer
?       ??? InheritanceTest.cs                      # Inheritance depth analyzer
?       ??? FitnessAnalyzer.cs                      # Auto-discovery orchestrator
?       ??? AsyncFitnessTestWrappers.cs             # Async test wrappers
?       ??? AsyncFitnessTestFactory.cs              # High-performance async factory
??? tests/
?   ??? FitnessTests.Tests/
?       ??? CyclomaticComplexityTestTests.cs        # 4 test cases
?       ??? BigOTestTests.cs                        # 9 comprehensive test cases
?       ??? InheritanceTestTests.cs                 # 6 test cases
?       ??? FitnessAnalyzerTests.cs                 # 7 test cases (includes auto-discovery)
?       ??? AsyncFitnessTestFactoryTests.cs         # 9 async test cases
??? docs/
?   ??? FitnessAnalyzer_Auto_Discovery_Guide.md    # Auto-discovery documentation
?   ??? AsyncFitnessTestFactory_Usage_Guide.md     # Async factory guide
??? README.md
```

## Technical Requirements

- **.NET**: 8.0
- **Language**: C# 12.0
- **Testing Framework**: xUnit 2.5.3
- **Code Analysis**: Microsoft.CodeAnalysis.CSharp 4.14.0
- **Test Coverage**: **35 comprehensive test cases**

## Dependencies

### Library Project
```xml
<PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.14.0" />
```

### Test Project
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
<PackageReference Include="xunit" Version="2.5.3" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.5.3" />
<PackageReference Include="coverlet.collector" Version="6.0.0" />
<PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.14.0" />
```

## Usage Examples

### Quick Start with Auto-Discovery

```csharp
using FitnessTests.CodeAnalysis;

// Automatic test discovery - zero configuration
var analyzer = new FitnessAnalyzer();
var results = analyzer.AnalyzeCode(@"
    class Calculator {
        public int Add(int a, int b) {
            return a + b;
        }
    }");

// Comprehensive summary
var summary = FitnessAnalyzer.GetSummary(results);
Console.WriteLine(summary);

// Discover available tests
Console.WriteLine($"Available tests: {string.Join(", ", analyzer.GetTestNames())}");
```

### High-Performance Async Analysis

```csharp
using FitnessTests.CodeAnalysis;

// Configure for enterprise scenarios
var options = new AsyncFitnessTestOptions
{
    MaxDegreeOfParallelism = Environment.ProcessorCount,
    TestTimeout = TimeSpan.FromMinutes(2),
    CyclomaticThreshold = 20,
    InheritanceThreshold = 5,
    BigOThreshold = (int)BigOComplexity.ON2
};

var factory = new AsyncFitnessTestFactory(options);

// Concurrent analysis with cancellation support
using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));

var result = await factory.AnalyzeCodeAsync(complexCode, cancellationToken: cts.Token);

// Performance metrics
Console.WriteLine(AsyncFitnessTestFactory.GetPerformanceSummary(result));
```

### Custom Fitness Tests

```csharp
// Create your own fitness test
public class ApiDocumentationTest : IFitnessTest
{
    public FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
    {
        // Your custom analysis logic
        var publicMethods = tree.GetRoot()
            .DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .Where(m => m.Modifiers.Any(mod => mod.IsKind(SyntaxKind.PublicKeyword)));

        var undocumentedMethods = publicMethods
            .Where(m => m.GetLeadingTrivia()
                .All(t => !t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)))
            .Count();

        return new FitnessResult
        {
            TestName = testName ?? "API Documentation",
            Passed = undocumentedMethods == 0,
            Details = $"Undocumented public methods: {undocumentedMethods}"
        };
    }
}

// Automatically discovered and included!
var analyzer = new FitnessAnalyzer();
var results = analyzer.AnalyzeCode(code); // Now includes ApiDocumentationTest
```

## API Reference

### Enhanced FitnessAnalyzer

```csharp
public class FitnessAnalyzer
{
    // Auto-discovery constructor
    public FitnessAnalyzer()

    // Custom tests constructor  
    public FitnessAnalyzer(IEnumerable<IFitnessTest> tests)

    // Analysis methods
    public IEnumerable<FitnessResult> AnalyzeCode(string code, int? cyclomaticThreshold = null, int? inheritanceThreshold = null)
    public IEnumerable<FitnessResult> AnalyzeSyntaxTree(SyntaxTree tree, SemanticModel model, int? cyclomaticThreshold = null, int? inheritanceThreshold = null)

    // Discovery methods
    public IEnumerable<IFitnessTest> GetAllTests()
    public IEnumerable<string> GetTestNames()

    // Static utilities
    public static string GetSummary(IEnumerable<FitnessResult> results)
}
```

### AsyncFitnessTestFactory

```csharp
public class AsyncFitnessTestFactory
{
    // Constructors
    public AsyncFitnessTestFactory(AsyncFitnessTestOptions? options = null)
    public AsyncFitnessTestFactory(IEnumerable<IAsyncFitnessTest> tests, AsyncFitnessTestOptions? options = null)

    // Async analysis methods
    public async Task<AsyncFitnessTestResult> AnalyzeCodeAsync(string code, string testNamePrefix = "Analysis", CancellationToken cancellationToken = default)
    public async Task<AsyncFitnessTestResult> AnalyzeSyntaxTreeAsync(SyntaxTree tree, SemanticModel model, string testNamePrefix = "Analysis", CancellationToken cancellationToken = default)
    public async Task<Dictionary<string, AsyncFitnessTestResult>> AnalyzeMultipleCodeSamplesAsync(Dictionary<string, string> codeSamples, CancellationToken cancellationToken = default)

    // Static utilities
    public static string GetSummary(AsyncFitnessTestResult result)
    public static string GetPerformanceSummary(AsyncFitnessTestResult result)
}
```

### BigOComplexity Enum

```csharp
public enum BigOComplexity
{
    O1 = 1,           // O(1) - Constant
    OLogN = 2,        // O(log n) - Logarithmic  
    ON = 3,           // O(n) - Linear
    ONLogN = 4,       // O(n log n) - Linearithmic
    ON2 = 5,          // O(n²) - Quadratic
    ON3 = 6,          // O(n³) - Cubic
    O2N = 7,          // O(2^n) - Exponential
    ONFactorial = 8   // O(n!) - Factorial
}
```

### Default Thresholds

- **CyclomaticComplexityTest**: 10 (complexity points)
- **BigOTest**: O(n) - Linear complexity
- **InheritanceTest**: 3 (inheritance levels)

## Test Coverage

The project includes **35 comprehensive test cases** covering:

### FitnessAnalyzer Tests (7 tests)
- ? Auto-discovery functionality
- ? Custom test collections
- ? Test name formatting
- ? Graceful error handling
- ? Reflection-based discovery verification

### Big O Complexity Tests (9 tests)
- ? Single loops (O(n) - should pass with default)
- ? Nested loops (O(n²) - should fail with default O(n) threshold)  
- ? Multiple independent loops (O(n) - should pass)
- ? No loops (O(1) - should pass)
- ? Custom threshold validation
- ? Recursive functions (O(2^n) - should fail)
- ? Triple nested loops (O(n³) - should fail)
- ? Space complexity with data structures
- ? Higher thresholds for quadratic complexity

### AsyncFitnessTestFactory Tests (9 tests)
- ? Parallel execution verification
- ? Cancellation handling
- ? Batch processing
- ? Performance monitoring
- ? Timeout handling
- ? Custom configuration
- ? Error resilience

### Cyclomatic Complexity Tests (4 tests)
- ? Simple code (complexity ? 10)
- ? Complex code (complexity > 10)
- ? Complex code with higher custom threshold
- ? Simple code with very low custom threshold

### Inheritance Depth Tests (6 tests)
- ? Low inheritance depth (? 3 levels)
- ? High inheritance depth (> 3 levels)
- ? High depth with custom higher threshold
- ? Low depth with custom lower threshold
- ? No inheritance (0 levels)
- ? Single level inheritance (1 level)

## Building and Running Tests

```bash
# Clone the repository
git clone https://github.com/hosercoder/FitnessTests

# Navigate to project directory
cd FitnessTests

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run all tests (35 test cases)
dotnet test

# Run specific test categories
dotnet test --filter "FitnessAnalyzerTests"      # Auto-discovery tests
dotnet test --filter "AsyncFitnessTestFactory"   # Async performance tests  
dotnet test --filter "BigOTestTests"             # Big O complexity tests
dotnet test --filter "CyclomaticComplexity"      # Cyclomatic complexity tests
dotnet test --filter "InheritanceTestTests"      # Inheritance tests

# Generate test coverage report
dotnet test --collect:"XPlat Code Coverage"
```

## Performance Comparison

| Feature | FitnessAnalyzer | AsyncFitnessTestFactory |
|---------|-----------------|-------------------------|
| **Execution Model** | Sequential | Parallel (configurable) |
| **Performance** | ~300ms for 3 tests | ~100ms for 3 tests (3x faster) |
| **Scalability** | Linear with test count | Sublinear with parallelism |
| **Cancellation** | Not supported | Full CancellationToken support |
| **Batch Processing** | Manual loop required | Built-in concurrent processing |
| **Error Handling** | Fail on first error | Resilient to individual failures |
| **Configuration** | Basic thresholds | Comprehensive options |
| **Use Case** | Simple analysis | Enterprise/production workloads |

## Example Analyses

### Big O Complexity Examples

**O(1) - Constant Time (Passes)**:
```csharp
class Calculator {
    public int Add(int a, int b) {
        return a + b;  // Simple operation
    }
}
```

**O(n) - Linear Time (Passes with default threshold)**:
```csharp
class ArrayProcessor {
    public void ProcessArray(int[] array) {
        for(int i = 0; i < array.Length; i++) {
            Console.WriteLine(array[i]);
        }
    }
}
```

**O(n²) - Quadratic Time (Fails with default O(n) threshold)**:
```csharp
class MatrixProcessor {
    public void ProcessMatrix(int[][] matrix) {
        for(int i = 0; i < matrix.Length; i++) {
            for(int j = 0; j < matrix[i].Length; j++) {
                Console.WriteLine(matrix[i][j]);
            }
        }
    }
}
```

**O(2^n) - Exponential Time (Recursive - Always fails)**:
```csharp
class RecursiveCalculator {
    int Fibonacci(int n) {
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }
}
```

### Cyclomatic Complexity Example

**Complex Code (Fails with default threshold of 10)**:
```csharp
class ComplexProcessor {
    void ProcessData(int value) {
        if (value > 0) {                    // +1
            for (int i = 0; i < 10; i++) {  // +1
                if (i % 2 == 0) {           // +1
                    switch (i) {            // +1
                        case 0: break;      // +1
                        case 2: break;      // +1
                        case 4: break;      // +1
                    }
                }
                while (value > 0) {         // +1
                    value--;
                    if (value == 5) {       // +1
                        break;
                    }
                }
            }
        } else if (value < 0) {             // +1
            // Handle negative case
        }
        // Total complexity: ~11 (exceeds default threshold of 10)
    }
}
```

## NuGet Package

The library is configured as a NuGet package:

- **Package ID**: `FitnessTests.CodeAnalysis`
- **Version**: 1.0.1
- **Author**: HoserCoder
- **Description**: A .NET 8 code quality analyzer with automatic test discovery, async execution, and comprehensive complexity analysis
- **Tags**: code-analysis, roslyn, cyclomatic-complexity, code-quality, static-analysis, fitness-tests, csharp, async, performance, auto-discovery

## CI/CD Integration

### GitHub Actions Example

```yaml
name: Code Quality Analysis

on: [push, pull_request]

jobs:
  quality-check:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v3
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Install FitnessTests
      run: dotnet add package FitnessTests.CodeAnalysis
    
    - name: Run Quality Analysis
      run: |
        dotnet run -- analyze-quality \
          --cyclomatic-threshold 15 \
          --inheritance-threshold 4 \
          --bigo-threshold 5 \
          --parallel \
          --timeout 300
```

### Azure DevOps Pipeline

```yaml
trigger:
- main

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'

steps:
- task: DotNetCoreCLI@2
  displayName: 'Run Fitness Tests'
  inputs:
    command: 'run'
    arguments: '--configuration $(buildConfiguration) -- --batch-analyze src/**/*.cs --fail-on-violations'
```

## Advanced Usage Examples

### Enterprise Batch Processing

```csharp
// Analyze entire solution concurrently
var solutionFiles = Directory.GetFiles("./src", "*.cs", SearchOption.AllDirectories)
    .ToDictionary(file => Path.GetRelativePath("./src", file), File.ReadAllText);

var options = new AsyncFitnessTestOptions
{
    MaxDegreeOfParallelism = Environment.ProcessorCount,
    TestTimeout = TimeSpan.FromMinutes(2),
    CyclomaticThreshold = 20,    // Higher threshold for large projects
    InheritanceThreshold = 5,
    BigOThreshold = (int)BigOComplexity.ON2
};

var factory = new AsyncFitnessTestFactory(options);
var results = await factory.AnalyzeMultipleCodeSamplesAsync(solutionFiles);

// Generate quality report
var qualityReport = GenerateQualityReport(results);
await File.WriteAllTextAsync("quality-report.html", qualityReport);
```

### Custom Quality Gates

```csharp
public class QualityGate
{
    private readonly AsyncFitnessTestFactory _factory;
    
    public QualityGate()
    {
        var options = new AsyncFitnessTestOptions
        {
            CyclomaticThreshold = 15,
            InheritanceThreshold = 4,
            BigOThreshold = (int)BigOComplexity.ON2,
            FailFast = true  // Stop on first failure
        };
        _factory = new AsyncFitnessTestFactory(options);
    }
    
    public async Task<bool> ValidateCodeQuality(Dictionary<string, string> codeFiles)
    {
        var results = await _factory.AnalyzeMultipleCodeSamplesAsync(codeFiles);
        
        var violationCount = results.Values
            .SelectMany(r => r.TestResults)
            .Count(tr => !tr.Passed);
            
        var overallQuality = (double)results.Values
            .SelectMany(r => r.TestResults)
            .Count(tr => tr.Passed) / results.Values
            .SelectMany(r => r.TestResults)
            .Count();
        
        Console.WriteLine($"Quality Score: {overallQuality:P1}");
        Console.WriteLine($"Violations: {violationCount}");
        
        return overallQuality >= 0.95; // 95% quality threshold
    }
}
```

## Design Decisions

### Automatic Test Discovery
The FitnessAnalyzer uses reflection-based discovery to automatically find and instantiate all `IFitnessTest` implementations:

- **Zero Configuration**: No manual test registration required
- **Extensible**: Add new tests by implementing the interface
- **Robust**: Graceful error handling with fallback mechanisms
- **Consistent**: Automatic name formatting and ordering

### Enhanced Big O Analysis
The Big O test provides comprehensive algorithmic complexity analysis:

- **Dual Analysis**: Both time and space complexity evaluation
- **Precise Classification**: 8 distinct complexity levels with enum-based thresholds
- **Advanced Detection**: Recursion patterns, data structure allocations, nested structures
- **Detailed Reporting**: Comprehensive analysis with actionable insights

### High-Performance Async Architecture
The AsyncFitnessTestFactory enables enterprise-scale analysis:

- **Parallel Execution**: Configurable concurrency for optimal performance
- **Cancellation Support**: Graceful shutdown and timeout handling
- **Batch Processing**: Concurrent analysis of multiple code samples
- **Performance Monitoring**: Detailed timing and execution metrics

### Null-Safe Default Thresholds
Strategic use of nullable parameters for flexible configuration:

1. **Semantic Clarity**: `null` means "use test's default behavior"
2. **Meaningful Defaults**: Each test defines sensible defaults
3. **Flexibility**: Tests can ignore thresholds when not applicable

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/new-fitness-test`)
3. Write comprehensive tests for your changes
4. Ensure all 35 tests pass (`dotnet test`)
5. Update documentation as needed
6. Commit your changes (`git commit -am 'Add new fitness test'`)
7. Push to the branch (`git push origin feature/new-fitness-test`)
8. Create a Pull Request

### Adding New Fitness Tests

```csharp
// 1. Implement IFitnessTest
public class YourCustomTest : IFitnessTest
{
    public FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
    {
        // Your analysis logic here
        return new FitnessResult
        {
            TestName = testName ?? "Your Custom Test",
            Passed = /* your condition */,
            Details = "Analysis details"
        };
    }
}

// 2. Test is automatically discovered!
var analyzer = new FitnessAnalyzer();
var tests = analyzer.GetAllTests(); // Includes YourCustomTest
```

## License

This project is licensed under the MIT License. See the repository for license details.

## Repository

- **GitHub**: https://github.com/hosercoder/FitnessTests
- **Branch**: master
- **Package**: FitnessTests.CodeAnalysis (NuGet)
- **Documentation**: [Auto-Discovery Guide](FitnessAnalyzer_Auto_Discovery_Guide.md) | [Async Factory Guide](AsyncFitnessTestFactory_Usage_Guide.md)

---

*FitnessTests provides enterprise-grade code quality analysis with automatic test discovery, high-performance async execution, and comprehensive complexity detection for maintaining high-quality, performant C# codebases at scale.*