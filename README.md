# FitnessTests

A .NET 8 code quality analyzer that evaluates C# code against various fitness metrics using Roslyn syntax analysis.

## Overview

FitnessTests is a static code analysis tool that measures code quality and complexity using multiple fitness tests. It leverages the Microsoft CodeAnalysis (Roslyn) library to parse and analyze C# syntax trees, providing insights into code maintainability and performance characteristics.

## Features

The project implements three core fitness tests with configurable thresholds:

### 1. Cyclomatic Complexity Test
- **Purpose**: Measures the complexity of code by counting decision points
- **Default Threshold**: 10 (configurable)
- **Analyzes**: 
  - If statements
  - For/While loops
  - Switch cases
  - Conditional expressions
  - Logical operators (AND/OR)

### 2. Big O Complexity Test
- **Purpose**: Identifies potentially inefficient nested loop structures
- **Threshold**: No nested loops allowed (not configurable)
- **Analyzes**: 
  - For loop nesting levels
  - Performance implications of nested iterations

### 3. Inheritance Depth Test
- **Purpose**: Ensures inheritance hierarchies remain manageable
- **Default Threshold**: 3 levels (configurable)
- **Analyzes**: 
  - Class inheritance chains
  - Deep inheritance anti-patterns

## Project Structure

```
FitnessTests/
??? FitnessClasses/
?   ??? IFitnessTest.cs          # Core interface for fitness tests
?   ??? FitnessResult.cs         # Test result data structure
?   ??? CyclomaticComplexityTest.cs
?   ??? BigOTest.cs
?   ??? InheritanceTest.cs
??? FitnessTests/
?   ??? CyclomaticComplexityTestTests.cs
?   ??? BigOTestTests.cs
?   ??? InheritanceTestTests.cs
??? FitnessTests.csproj
```

## Technical Requirements

- **.NET**: 8.0
- **Language**: C# 12.0
- **Testing Framework**: xUnit 2.5.3
- **Code Analysis**: Microsoft.CodeAnalysis.CSharp 4.14.0

## Dependencies

```xml
<PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.14.0" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
<PackageReference Include="xunit" Version="2.5.3" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.5.3" />
<PackageReference Include="coverlet.collector" Version="6.0.0" />
```

## Usage

Each fitness test implements the `IFitnessTest` interface and can be used as follows:

```csharp
// Parse C# code
var code = "your C# code here";
var tree = CSharpSyntaxTree.ParseText(code);
var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
var model = compilation.GetSemanticModel(tree);

// Run a fitness test with default threshold (recommended)
var test = new CyclomaticComplexityTest();
var result = test.Run(tree, model);

// Run a fitness test with custom threshold
var resultCustom = test.Run(tree, model, thresholdDepth: 15);

// Check results
Console.WriteLine($"Test: {result.TestName}");
Console.WriteLine($"Passed: {result.Passed}");
Console.WriteLine($"Details: {result.Details}");
```

## API Reference

### IFitnessTest Interface

```csharp
public interface IFitnessTest
{
    FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null);
}
```

**Parameters:**
- `tree`: The C# syntax tree to analyze
- `model`: The semantic model for the syntax tree
- `thresholdDepth`: Optional threshold value (uses sensible default if not specified)

**Default Thresholds:**
- `CyclomaticComplexityTest`: 10
- `InheritanceTest`: 3
- `BigOTest`: N/A (threshold not applicable)

### FitnessResult Class

```csharp
public class FitnessResult
{
    public string TestName { get; set; }    // Name of the fitness test
    public bool Passed { get; set; }        // Whether the code passed the test
    public string Details { get; set; }     // Additional details about the result
}
```

## Test Coverage

The project includes comprehensive unit tests with 14 test cases covering:

### Cyclomatic Complexity Tests (4 tests)
- Simple code (should pass)
- Complex code (should fail with default threshold)
- Complex code with higher custom threshold (should pass)
- Simple code with very low threshold (should fail)

### Big O Complexity Tests (4 tests)
- Single loop (should pass)
- Nested loops (should fail)
- Multiple independent loops (should pass)
- No loops (should pass)

### Inheritance Depth Tests (6 tests)
- Low inheritance depth (should pass)
- High inheritance depth (should fail with default threshold)
- High depth with custom higher threshold (should pass)
- Low depth with custom lower threshold (should fail)
- No inheritance (should pass)
- Single level inheritance (should pass)

## Building and Running Tests

```bash
# Clone the repository
git clone https://github.com/hosercoder/FitnessTests

# Navigate to project directory
cd FitnessTests

# Build the project
dotnet build

# Run all tests
dotnet test
```

## Example Test Cases

### Cyclomatic Complexity

**Simple Code (Passes with default threshold)**:
```csharp
class Test {
    void Run() {
        Console.WriteLine("Hello");
    }
}
```

**Complex Code (Fails with default threshold of 10)**:
```csharp
class Test {
    void Run() {
        if (true) {}
        for (int i = 0; i < 11; i++) {}
        while (false) {}
        switch (1) {
            case 1: break;
            case 2: break;
        }
        if (true && false || true) {}
        if (true && false || true) {}
    }
}
```

### API Usage Examples

```csharp
// Use default thresholds (recommended for most cases)
var result1 = test.Run(tree, model);

// Use custom threshold with named parameter
var result2 = test.Run(tree, model, thresholdDepth: 15);

// All tests use the same interface
var cyclomaticTest = new CyclomaticComplexityTest();
var inheritanceTest = new InheritanceTest();
var bigOTest = new BigOTest();

var results = new[] {
    cyclomaticTest.Run(tree, model),        // Uses default threshold of 10
    inheritanceTest.Run(tree, model),       // Uses default threshold of 3
    bigOTest.Run(tree, model)               // Threshold not used
};
```

## Design Decisions

### Why Null Instead of 0 for Default Threshold?

We chose `null` as the default value for `thresholdDepth` rather than `0` because:

1. **Semantic Clarity**: `null` explicitly means "use the test's default behavior"
2. **Meaningful Defaults**: Each test can define its own sensible default (e.g., 10 for complexity, 3 for inheritance)
3. **Flexibility**: Tests that don't use thresholds (like BigOTest) can ignore the parameter
4. **Avoiding Invalid States**: A threshold of `0` would make most tests always fail inappropriately

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/new-fitness-test`)
3. Commit your changes (`git commit -am 'Add new fitness test'`)
4. Push to the branch (`git push origin feature/new-fitness-test`)
5. Create a Pull Request

## License

This project is open source. See the repository for license details.

## Repository

- **GitHub**: https://github.com/hosercoder/FitnessTests
- **Branch**: master

---

*FitnessTests helps maintain code quality by providing automated analysis of common code complexity and maintainability metrics with configurable thresholds for different project requirements.*