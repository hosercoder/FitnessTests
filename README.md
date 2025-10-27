# FitnessTests

A .NET 8 code quality analyzer that evaluates C# code against various fitness metrics using Roslyn syntax analysis.

## Overview

FitnessTests is a comprehensive static code analysis tool that measures code quality and complexity using multiple fitness tests. It leverages the Microsoft CodeAnalysis (Roslyn) library to parse and analyze C# syntax trees, providing insights into code maintainability, performance characteristics, and architectural quality.

## Features

The project implements four core fitness tests with configurable thresholds:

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

### 4. Fitness Analyzer
- **Purpose**: Convenient orchestration of all fitness tests
- **Features**:
  - Run all tests with a single method call
  - Custom test combinations
  - Comprehensive result summaries
  - Individual threshold configuration per test

## Project Structure

```
FitnessTests/
??? src/
?   ??? FitnessTests.Library/
?       ??? Interfaces/
?       ?   ??? IFitnessTest.cs           # Core interface for fitness tests
?       ??? Models/
?       ?   ??? FitnessResult.cs          # Test result data structure
?       ?   ??? BigOAnalysisResult.cs     # Detailed Big O analysis results
?       ??? Enums/
?       ?   ??? BigOComplexity.cs         # Big O notation enum
?       ??? CyclomaticComplexityTest.cs   # Cyclomatic complexity analyzer
?       ??? BigOTest.cs                   # Enhanced Big O complexity analyzer
?       ??? InheritanceTest.cs            # Inheritance depth analyzer
?       ??? FitnessAnalyzer.cs            # Orchestrates all tests
??? tests/
?   ??? FitnessTests.Tests/
?       ??? CyclomaticComplexityTestTests.cs
?       ??? BigOTestTests.cs              # 9 comprehensive test cases
?       ??? InheritanceTestTests.cs
?       ??? FitnessAnalyzerTests.cs
??? README.md
```

## Technical Requirements

- **.NET**: 8.0
- **Language**: C# 12.0
- **Testing Framework**: xUnit 2.5.3
- **Code Analysis**: Microsoft.CodeAnalysis.CSharp 4.14.0
- **Test Coverage**: 22 comprehensive test cases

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

## Usage

### Quick Start with FitnessAnalyzer

```csharp
using FitnessTests.CodeAnalysis;

// Analyze C# code with all fitness tests
var analyzer = new FitnessAnalyzer();
var results = analyzer.AnalyzeCode(@"
    class Test {
        void Run() {
            for(int i = 0; i < 10; i++) {
                Console.WriteLine(i);
            }
        }
    }");

// Get a formatted summary
var summary = FitnessAnalyzer.GetSummary(results);
Console.WriteLine(summary);
```

### Individual Fitness Tests

Each fitness test implements the `IFitnessTest` interface:

```csharp
// Parse C# code
var code = "your C# code here";
var tree = CSharpSyntaxTree.ParseText(code);
var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
var model = compilation.GetSemanticModel(tree);

// Run individual tests with default thresholds
var cyclomaticTest = new CyclomaticComplexityTest();
var bigOTest = new BigOTest();
var inheritanceTest = new InheritanceTest();

var result1 = cyclomaticTest.Run(tree, model);        // Default: complexity ? 10
var result2 = bigOTest.Run(tree, model);              // Default: O(n) or better
var result3 = inheritanceTest.Run(tree, model);       // Default: depth ? 3

// Run with custom thresholds
var customResult1 = cyclomaticTest.Run(tree, model, 15);                    // Allow complexity up to 15
var customResult2 = bigOTest.Run(tree, model, (int)BigOComplexity.ON2);     // Allow up to O(n²)
var customResult3 = inheritanceTest.Run(tree, model, 5);                    // Allow depth up to 5
```

### Enhanced Big O Analysis

```csharp
using FitnessTests.CodeAnalysis;

var bigOTest = new BigOTest();

// Different complexity thresholds
var strictThreshold = (int)BigOComplexity.O1;        // Only constant time
var normalThreshold = (int)BigOComplexity.ON;        // Up to linear time
var relaxedThreshold = (int)BigOComplexity.ON2;      // Up to quadratic time

var result = bigOTest.Run(tree, model, relaxedThreshold);

// Detailed analysis information
Console.WriteLine($"Test: {result.TestName}");
Console.WriteLine($"Passed: {result.Passed}");
Console.WriteLine($"Details: {result.Details}");

// Example output:
// Time Complexity: O(n²) (FAIL), Space Complexity: O(n) (PASS), 
// Threshold: O(n), Max Nesting Depth: 2, Total Loops: 2, 
// Nested Loops: 1, Has Recursion: False, Has Data Allocations: True
```

## API Reference

### IFitnessTest Interface

```csharp
public interface IFitnessTest
{
    FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null);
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

### FitnessResult Class

```csharp
public class FitnessResult
{
    public string TestName { get; set; }    // Name of the fitness test
    public bool Passed { get; set; }        // Whether the code passed the test
    public string Details { get; set; }     // Additional details about the result
}
```

### FitnessAnalyzer Class

```csharp
// Run all tests with default thresholds
var results = analyzer.AnalyzeCode(code);

// Run all tests with custom thresholds  
var results = analyzer.AnalyzeCode(code, 
    cyclomaticThreshold: 15, 
    inheritanceThreshold: 5);

// Get formatted summary
var summary = FitnessAnalyzer.GetSummary(results);
```

## Test Coverage

The project includes comprehensive unit tests with **22 test cases** covering:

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

### Fitness Analyzer Tests (3 tests)
- ? Run all tests on simple code
- ? Provide comprehensive summary
- ? Handle custom thresholds for multiple tests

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

# Run all tests (22 test cases)
dotnet test

# Run specific test category
dotnet test --filter "BigOTestTests"
dotnet test --filter "CyclomaticComplexityTestTests"  
dotnet test --filter "InheritanceTestTests"
dotnet test --filter "FitnessAnalyzerTests"

# Generate test coverage report
dotnet test --collect:"XPlat Code Coverage"
```

## Example Analyses

### Big O Complexity Examples

**O(1) - Constant Time (Passes)**:
```csharp
class Test {
    void Run() {
        Console.WriteLine("Hello World");
        var x = 5 + 3;
    }
}
```

**O(n) - Linear Time (Passes with default threshold)**:
```csharp
class Test {
    void Run(int[] array) {
        for(int i = 0; i < array.Length; i++) {
            Console.WriteLine(array[i]);
        }
    }
}
```

**O(n²) - Quadratic Time (Fails with default O(n) threshold)**:
```csharp
class Test {
    void Run(int[][] matrix) {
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
class Test {
    int Fibonacci(int n) {
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }
}
```

### Cyclomatic Complexity Example

**Complex Code (Fails with default threshold of 10)**:
```csharp
class Test {
    void Run() {
        if (true) {}                    // +1
        for (int i = 0; i < 11; i++) {} // +11 (loop iterations)
        while (false) {}                // +1
        switch (1) {                    // +2 (2 cases)
            case 1: break;
            case 2: break;
        }
        if (true && false || true) {}   // +3 (logical operators)
    }
    // Total complexity: ~18 (exceeds default threshold of 10)
}
```

## NuGet Package

The library is configured as a NuGet package:

- **Package ID**: `FitnessTests.CodeAnalysis`
- **Version**: 1.0.0
- **Author**: HoserCoder
- **Description**: A .NET 8 code quality analyzer for cyclomatic complexity, inheritance depth, and Big O complexity detection
- **Tags**: code-analysis, roslyn, cyclomatic-complexity, code-quality, static-analysis, fitness-tests, csharp

## Advanced Usage Examples

### Custom Test Combinations

```csharp
// Create analyzer with specific tests only
var customTests = new IFitnessTest[] {
    new CyclomaticComplexityTest(),
    new BigOTest()
};
var analyzer = new FitnessAnalyzer(customTests);

var results = analyzer.AnalyzeCode(code);
```

### Batch Analysis

```csharp
var codeFiles = new[] { "file1.cs", "file2.cs", "file3.cs" };
var analyzer = new FitnessAnalyzer();

foreach (var file in codeFiles) {
    var code = File.ReadAllText(file);
    var results = analyzer.AnalyzeCode(code);
    
    Console.WriteLine($"Analysis for {file}:");
    Console.WriteLine(FitnessAnalyzer.GetSummary(results));
    Console.WriteLine();
}
```

## Design Decisions

### Enhanced Big O Analysis
The Big O test has been significantly enhanced from a simple nested loop detector to a comprehensive algorithmic complexity analyzer:

- **Threshold System**: Uses `BigOComplexity` enum for standardized complexity levels
- **Dual Analysis**: Evaluates both time and space complexity
- **Comprehensive Detection**: Supports multiple loop types, recursion, and data structure allocations
- **Detailed Reporting**: Provides specific complexity information and analysis details

### Null-Safe Default Thresholds
We use `null` as the default for `thresholdDepth` because:
1. **Semantic Clarity**: `null` explicitly means "use the test's default behavior"
2. **Meaningful Defaults**: Each test defines sensible defaults (10 for complexity, O(n) for Big O, 3 for inheritance)
3. **Flexibility**: Tests that don't use thresholds can gracefully ignore the parameter

### Modular Architecture
- **Separation of Concerns**: Each test is independent and focused
- **Extensibility**: Easy to add new fitness tests by implementing `IFitnessTest`
- **Composition**: `FitnessAnalyzer` orchestrates tests without tight coupling

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/new-fitness-test`)
3. Write tests for your changes
4. Ensure all 22 tests pass (`dotnet test`)
5. Commit your changes (`git commit -am 'Add new fitness test'`)
6. Push to the branch (`git push origin feature/new-fitness-test`)
7. Create a Pull Request

## License

This project is licensed under the MIT License. See the repository for license details.

## Repository

- **GitHub**: https://github.com/hosercoder/FitnessTests
- **Branch**: master
- **Package**: FitnessTests.CodeAnalysis (NuGet)

---

*FitnessTests provides enterprise-grade code quality analysis with comprehensive algorithmic complexity detection, configurable thresholds, and detailed reporting for maintaining high-quality, performant C# codebases.*