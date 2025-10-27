# Big O Complexity Test - Enhanced Version

## Overview

The `BigOTest` class has been enhanced to provide comprehensive Big O complexity analysis including both time and space complexity measurements. The test now uses a `BigOComplexity` enum for setting thresholds and provides detailed analysis results.

## Features

### 1. Big O Complexity Enum
The new `BigOComplexity` enum provides standardized complexity levels:
- `O1` - Constant time/space O(1)
- `OLogN` - Logarithmic O(log n)
- `ON` - Linear O(n)
- `ONLogN` - Linearithmic O(n log n)
- `ON2` - Quadratic O(n²)
- `ON3` - Cubic O(n³)
- `O2N` - Exponential O(2^n)
- `ONFactorial` - Factorial O(n!)

### 2. Comprehensive Analysis
The test now analyzes:
- **Loop nesting depth** - Detects nested loop structures
- **Total loop count** - Counts all loops in the code
- **Recursive patterns** - Identifies recursive method calls
- **Space allocations** - Detects data structure allocations (Arrays, Lists, etc.)
- **Time complexity** - Estimates based on loop nesting and recursion
- **Space complexity** - Estimates based on allocations and recursion

### 3. Threshold-Based Testing
The test accepts a threshold value as a `BigOComplexity` enum value:
- **Default threshold**: `O(n)` - maintains backward compatibility
- **Custom thresholds**: Can be set to any complexity level
- **Dual validation**: Both time and space complexity must pass

## Usage Examples

### Basic Usage (Default O(n) Threshold)
```csharp
var test = new BigOTest();
var result = test.Run(tree, model);
// Passes for O(1) and O(n) code, fails for O(n²) and above
```

### Custom Threshold
```csharp
var test = new BigOTest();
// Allow up to O(n²) complexity
var result = test.Run(tree, model, (int)BigOComplexity.ON2);
```

### Strict Threshold
```csharp
var test = new BigOTest();
// Only allow O(1) constant time
var result = test.Run(tree, model, (int)BigOComplexity.O1);
```

## Analysis Results

The test provides detailed information in the `Details` field:
- Time and Space complexity with pass/fail status
- Threshold used for comparison
- Maximum nesting depth found
- Total number of loops
- Number of nested loop structures
- Recursion detection
- Data structure allocation detection

### Example Output
```
Time Complexity: O(n²) (FAIL), Space Complexity: O(n) (PASS), Threshold: O(n), Max Nesting Depth: 2, Total Loops: 2, Nested Loops: 1, Has Recursion: False, Has Data Allocations: True
```

## Code Examples

### O(1) - Constant Time
```csharp
void SimpleOperation() {
    Console.WriteLine("Hello World");
}
```

### O(n) - Linear Time
```csharp
void LinearLoop(int[] array) {
    for(int i = 0; i < array.Length; i++) {
        Console.WriteLine(array[i]);
    }
}
```

### O(n²) - Quadratic Time (Fails default threshold)
```csharp
void NestedLoops(int[][] matrix) {
    for(int i = 0; i < matrix.Length; i++) {
        for(int j = 0; j < matrix[i].Length; j++) {
            Console.WriteLine(matrix[i][j]);
        }
    }
}
```

### O(2^n) - Exponential Time (Recursive)
```csharp
int Fibonacci(int n) {
    if (n <= 1) return n;
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}
```

## Backward Compatibility

The enhanced version maintains backward compatibility:
- The interface signature remains unchanged
- Default behavior is similar (fails on nested loops)
- Existing tests continue to work with the new implementation

## Testing

The test suite includes comprehensive scenarios:
- Simple loops (O(n))
- Nested loops (O(n²), O(n³))
- Independent loops
- Recursive functions
- Data structure allocations
- Custom threshold validation

Run tests with: `dotnet test --filter "BigOTestTests"`