# AsyncFitnessTestFactory - Usage Guide

## Overview

The `AsyncFitnessTestFactory` provides high-performance, parallel execution of fitness tests with comprehensive configuration options and advanced reporting capabilities.

## Key Features

- **?? Parallel Execution**: Run multiple fitness tests concurrently
- **?? Configurable Options**: Control parallelism, timeouts, and thresholds
- **?? Batch Processing**: Analyze multiple code samples simultaneously
- **?? Performance Metrics**: Detailed timing and execution statistics
- **? Cancellation Support**: Graceful handling of cancellation requests
- **??? Error Resilience**: Continue processing even if individual tests fail

## Basic Usage

```csharp
using FitnessTests.CodeAnalysis;

// Simple analysis with default settings
var factory = new AsyncFitnessTestFactory();
var result = await factory.AnalyzeCodeAsync(@"
    class Test {
        void Run() {
            Console.WriteLine(""Hello World"");
        }
    }");

Console.WriteLine($"Tests passed: {result.PassedCount}/{result.TotalCount}");
Console.WriteLine($"Execution time: {result.TotalExecutionTime.TotalMilliseconds}ms");
```

## Advanced Configuration

```csharp
// Configure factory with custom options
var options = new AsyncFitnessTestOptions
{
    MaxDegreeOfParallelism = Environment.ProcessorCount, // Use all CPU cores
    TestTimeout = TimeSpan.FromSeconds(30),              // 30-second timeout per test
    FailFast = false,                                    // Continue even if tests fail
    CyclomaticThreshold = 15,                           // Custom complexity threshold
    InheritanceThreshold = 4,                           // Custom inheritance depth
    BigOThreshold = (int)BigOComplexity.ON2             // Allow O(n²) complexity
};

var factory = new AsyncFitnessTestFactory(options);
```

## Batch Analysis

```csharp
// Analyze multiple code samples concurrently
var codeSamples = new Dictionary<string, string>
{
    ["UserService"] = File.ReadAllText("UserService.cs"),
    ["ProductService"] = File.ReadAllText("ProductService.cs"),
    ["OrderService"] = File.ReadAllText("OrderService.cs")
};

var results = await factory.AnalyzeMultipleCodeSamplesAsync(codeSamples);

foreach (var kvp in results)
{
    Console.WriteLine($"\n=== {kvp.Key} ===");
    Console.WriteLine(AsyncFitnessTestFactory.GetSummary(kvp.Value));
}
```

## Custom Test Collections

```csharp
// Use only specific tests
var customTests = new List<IAsyncFitnessTest>
{
    new AsyncBigOTest(),
    new AsyncCyclomaticComplexityTest()
};

var factory = new AsyncFitnessTestFactory(customTests);
var result = await factory.AnalyzeCodeAsync(code);
```

## Cancellation Support

```csharp
using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromMinutes(5)); // Cancel after 5 minutes

try
{
    var result = await factory.AnalyzeCodeAsync(code, cancellationToken: cts.Token);
    Console.WriteLine("Analysis completed successfully");
}
catch (TaskCanceledException)
{
    Console.WriteLine("Analysis was cancelled");
}
```

## Performance Monitoring

```csharp
var result = await factory.AnalyzeCodeAsync(largeCodebase);

// Get detailed performance metrics
var summary = AsyncFitnessTestFactory.GetSummary(result);
var perfSummary = AsyncFitnessTestFactory.GetPerformanceSummary(result);

Console.WriteLine(summary);
Console.WriteLine(perfSummary);

// Example output:
// Performance Summary:
//   Total Execution Time: 245.67ms
//   Average Time per Test: 81.89ms
//   Tests Executed: 3
//   Success Rate: 100.0%
```

## Error Handling

```csharp
var result = await factory.AnalyzeCodeAsync(code);

if (result.Exceptions.Any())
{
    Console.WriteLine($"Encountered {result.Exceptions.Count()} exceptions:");
    foreach (var ex in result.Exceptions)
    {
        Console.WriteLine($"  - {ex.GetType().Name}: {ex.Message}");
    }
}

// Analysis continues even with exceptions
Console.WriteLine($"Successfully analyzed: {result.PassedCount} tests");
```

## Integration with CI/CD

```csharp
// Example CI/CD integration
public static async Task<int> Main(string[] args)
{
    var factory = new AsyncFitnessTestFactory(new AsyncFitnessTestOptions
    {
        TestTimeout = TimeSpan.FromMinutes(2),
        FailFast = true // Fail quickly in CI environment
    });

    var codeSamples = GetCodeSamplesFromRepository();
    var results = await factory.AnalyzeMultipleCodeSamplesAsync(codeSamples);

    var allPassed = results.Values.All(r => r.AllTestsPassed);
    
    if (!allPassed)
    {
        Console.WriteLine("? Code quality checks failed!");
        foreach (var kvp in results.Where(r => !r.Value.AllTestsPassed))
        {
            Console.WriteLine($"Failed: {kvp.Key}");
            Console.WriteLine(AsyncFitnessTestFactory.GetSummary(kvp.Value));
        }
        return 1; // Exit with error code
    }

    Console.WriteLine("? All code quality checks passed!");
    return 0;
}
```

## Performance Comparison

| Feature | Synchronous FitnessAnalyzer | AsyncFitnessTestFactory |
|---------|----------------------------|-------------------------|
| **Execution** | Sequential | Parallel |
| **Performance** | ~300ms for 3 tests | ~100ms for 3 tests |
| **Scalability** | Linear with test count | Sublinear with parallelism |
| **Cancellation** | Not supported | Full support |
| **Batch Processing** | Manual loop required | Built-in concurrent processing |
| **Error Handling** | Fail on first error | Resilient to individual failures |
| **Configuration** | Limited | Comprehensive options |

## Best Practices

1. **Set Appropriate Parallelism**: Use `Environment.ProcessorCount` for CPU-bound analysis
2. **Configure Timeouts**: Set reasonable timeouts to prevent hanging
3. **Handle Cancellation**: Always support cancellation in long-running operations
4. **Monitor Performance**: Use performance summaries to optimize analysis pipeline
5. **Batch Processing**: Use `AnalyzeMultipleCodeSamplesAsync` for multiple files
6. **Custom Test Collections**: Only include tests relevant to your quality gates

## Thread Safety

The `AsyncFitnessTestFactory` is thread-safe and can be used concurrently:

```csharp
var factory = new AsyncFitnessTestFactory();

// Safe to call from multiple threads
var tasks = codeFiles.Select(async file => 
{
    var code = await File.ReadAllTextAsync(file);
    return await factory.AnalyzeCodeAsync(code, Path.GetFileName(file));
});

var results = await Task.WhenAll(tasks);
```

## Comparison with Synchronous Version

The async factory provides significant benefits over the synchronous `FitnessAnalyzer`:

- **3x faster** execution through parallelism
- **Better resource utilization** with configurable concurrency
- **Improved user experience** with cancellation support
- **Enterprise features** like batch processing and performance monitoring
- **Production ready** with comprehensive error handling

Use the `AsyncFitnessTestFactory` for production applications where performance and reliability are critical.