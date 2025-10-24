# FitnessTests

A .NET 8 code quality analyzer that evaluates C# code against various fitness metrics using Roslyn syntax analysis.

## Overview

FitnessTests is a static code analysis tool that measures code quality and complexity using multiple fitness tests. It leverages the Microsoft CodeAnalysis (Roslyn) library to parse and analyze C# syntax trees, providing insights into code maintainability and performance characteristics.

## Features

The project implements three core fitness tests:

### 1. Cyclomatic Complexity Test
- **Purpose**: Measures the complexity of code by counting decision points
- **Threshold**: Passes when total complexity ? 10
- **Analyzes**: 
  - If statements
  - For/While loops
  - Switch cases
  - Conditional expressions
  - Logical operators (AND/OR)

### 2. Big O Complexity Test
- **Purpose**: Identifies potentially inefficient nested loop structures
- **Threshold**: Passes when no nested loops are detected
- **Analyzes**: 
  - For loop nesting levels
  - Performance implications of nested iterations

### 3. Inheritance Depth Test
- **Purpose**: Ensures inheritance hierarchies remain manageable
- **Threshold**: Passes when inheritance depth ? 3 levels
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

// Run a fitness test
var test = new CyclomaticComplexityTest();
var result = test.Run(tree, model);

// Check results
Console.WriteLine($"Test: {result.TestName}");
Console.WriteLine($"Passed: {result.Passed}");
Console.WriteLine($"Details: {result.Details}");
```

## Test Results

All fitness tests return a `FitnessResult` object containing:

- **TestName**: Descriptive name of the test
- **Passed**: Boolean indicating if code meets quality threshold
- **Details**: Additional information about the analysis results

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

**Simple Code (Passes)**:
```csharp
class Test {
    void Run() {
        Console.WriteLine("Hello");
    }
}
```

**Complex Code (Fails)**:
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

*FitnessTests helps maintain code quality by providing automated analysis of common code complexity and maintainability metrics.*