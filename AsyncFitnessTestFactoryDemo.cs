using FitnessTests.CodeAnalysis;
using FitnessTests.Library.Interfaces;

namespace FitnessTests.Examples
{
    /// <summary>
    /// Console application demonstrating the AsyncFitnessTestFactory.
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("?? AsyncFitnessTestFactory Demo");
            Console.WriteLine("================================\n");

            // Example 1: Basic Usage
            await BasicUsageExample();

            // Example 2: Custom Configuration
            await CustomConfigurationExample();

            // Example 3: Batch Processing
            await BatchProcessingExample();

            // Example 4: Performance Comparison
            await PerformanceComparisonExample();

            Console.WriteLine("\n? Demo completed! Press any key to exit...");
            Console.ReadKey();
        }

        static async Task BasicUsageExample()
        {
            Console.WriteLine("?? Example 1: Basic Usage");
            Console.WriteLine("--------------------------");

            var simpleCode = @"
                class Calculator {
                    public int Add(int a, int b) {
                        return a + b;
                    }
                    
                    public int Multiply(int a, int b) {
                        return a * b;
                    }
                }";

            var factory = new AsyncFitnessTestFactory();
            var result = await factory.AnalyzeCodeAsync(simpleCode, "Simple Calculator");

            Console.WriteLine(AsyncFitnessTestFactory.GetSummary(result));
            Console.WriteLine(AsyncFitnessTestFactory.GetPerformanceSummary(result));
            Console.WriteLine();
        }

        static async Task CustomConfigurationExample()
        {
            Console.WriteLine("?? Example 2: Custom Configuration");
            Console.WriteLine("-----------------------------------");

            var complexCode = @"
                class ComplexCalculator {
                    public double ComplexCalculation(int[] numbers) {
                        double result = 0;
                        
                        // This has higher cyclomatic complexity
                        for (int i = 0; i < numbers.Length; i++) {
                            if (numbers[i] > 0) {
                                if (numbers[i] % 2 == 0) {
                                    result += Math.Sqrt(numbers[i]);
                                } else {
                                    result += Math.Pow(numbers[i], 2);
                                }
                            } else if (numbers[i] < 0) {
                                result -= Math.Abs(numbers[i]);
                            } else {
                                result += 1;
                            }
                        }
                        
                        return result;
                    }
                }";

            var options = new AsyncFitnessTestOptions
            {
                CyclomaticThreshold = 20, // Allow higher complexity
                MaxDegreeOfParallelism = 2,
                TestTimeout = TimeSpan.FromSeconds(10)
            };

            var factory = new AsyncFitnessTestFactory(options);
            var result = await factory.AnalyzeCodeAsync(complexCode, "Complex Calculator");

            Console.WriteLine(AsyncFitnessTestFactory.GetSummary(result));
            Console.WriteLine();
        }

        static async Task BatchProcessingExample()
        {
            Console.WriteLine("?? Example 3: Batch Processing");
            Console.WriteLine("-------------------------------");

            var codeSamples = new Dictionary<string, string>
            {
                ["Good Code"] = @"
                    class GoodExample {
                        public void SimpleMethod() {
                            Console.WriteLine(""Hello"");
                        }
                    }",
                
                ["Complex Code"] = @"
                    class ComplexExample {
                        public void ComplexMethod() {
                            if (true) {
                                for (int i = 0; i < 10; i++) {
                                    for (int j = 0; j < 10; j++) {
                                        if (i == j) {
                                            Console.WriteLine(i + j);
                                        }
                                        while (j > 0) {
                                            j--;
                                        }
                                    }
                                }
                            }
                        }
                    }",
                
                ["Deep Inheritance"] = @"
                    class A {}
                    class B : A {}
                    class C : B {}
                    class D : C {}
                    class E : D {
                        public void Method() { }
                    }"
            };

            var factory = new AsyncFitnessTestFactory();
            var startTime = DateTime.UtcNow;
            
            var results = await factory.AnalyzeMultipleCodeSamplesAsync(codeSamples);
            
            var totalTime = DateTime.UtcNow - startTime;

            Console.WriteLine($"?? Batch Analysis Results (Total time: {totalTime.TotalMilliseconds:F2}ms)");
            Console.WriteLine(new string('=', 60));

            foreach (var kvp in results)
            {
                Console.WriteLine($"\n?? {kvp.Key}:");
                var summary = AsyncFitnessTestFactory.GetSummary(kvp.Value);
                var lines = summary.Split('\n');
                
                // Show just the summary line and pass/fail status
                Console.WriteLine($"  {lines[0]}");
                var statusLines = lines.Where(l => l.Contains("PASS") || l.Contains("FAIL")).Take(3);
                foreach (var line in statusLines)
                {
                    Console.WriteLine($"  {line}");
                }
            }
            Console.WriteLine();
        }

        static async Task PerformanceComparisonExample()
        {
            Console.WriteLine("? Example 4: Performance Comparison");
            Console.WriteLine("-------------------------------------");

            var testCode = @"
                class PerformanceTest {
                    public void Method1() {
                        for (int i = 0; i < 100; i++) {
                            Console.WriteLine(i);
                        }
                    }
                    
                    public void Method2() {
                        if (true) {
                            Console.WriteLine(""Test"");
                        }
                    }
                }";

            // Test synchronous version
            Console.WriteLine("?? Running Synchronous FitnessAnalyzer...");
            var syncAnalyzer = new FitnessAnalyzer();
            var syncStart = DateTime.UtcNow;
            var syncResults = syncAnalyzer.AnalyzeCode(testCode);
            var syncTime = DateTime.UtcNow - syncStart;

            // Test asynchronous version
            Console.WriteLine("?? Running AsyncFitnessTestFactory...");
            var asyncFactory = new AsyncFitnessTestFactory();
            var asyncStart = DateTime.UtcNow;
            var asyncResult = await asyncFactory.AnalyzeCodeAsync(testCode, "Performance Test");
            var asyncTime = DateTime.UtcNow - asyncStart;

            // Compare results
            Console.WriteLine($"\n?? Performance Comparison:");
            Console.WriteLine($"  Synchronous: {syncTime.TotalMilliseconds:F2}ms");
            Console.WriteLine($"  Asynchronous: {asyncTime.TotalMilliseconds:F2}ms");
            Console.WriteLine($"  Speedup: {syncTime.TotalMilliseconds / asyncTime.TotalMilliseconds:F2}x");
            
            Console.WriteLine($"\n? Both approaches found {syncResults.Count()} tests");
            Console.WriteLine($"   Sync passed: {syncResults.Count(r => r.Passed)}/{syncResults.Count()}");
            Console.WriteLine($"   Async passed: {asyncResult.PassedCount}/{asyncResult.TotalCount}");
            Console.WriteLine();
        }
    }
}