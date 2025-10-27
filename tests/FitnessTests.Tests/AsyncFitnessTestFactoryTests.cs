using FitnessTests.CodeAnalysis;
using FitnessTests.Library.Interfaces;
using Microsoft.CodeAnalysis.CSharp;

namespace FitnessTests.Tests
{
    public class AsyncFitnessTestFactoryTests
    {
        [Fact]
        public async Task AsyncFactory_Should_Run_All_Tests_On_Simple_Code()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var factory = new AsyncFitnessTestFactory();

            // Act
            var result = await factory.AnalyzeCodeAsync(code);

            // Assert
            Assert.Equal(3, result.TotalCount);
            Assert.Equal(3, result.PassedCount);
            Assert.True(result.AllTestsPassed);
            Assert.Empty(result.Exceptions);
            Assert.True(result.TotalExecutionTime > TimeSpan.Zero);
        }

        [Fact]
        public async Task AsyncFactory_Should_Handle_Complex_Code_With_Failures()
        {
            // Arrange
            var code = @"
        class A {}
        class B : A {}
        class C : B {}
        class D : C {}
        class E : D {} // Deep inheritance
        
        class ComplexTest {
            void ComplexMethod() {
                if (true) {
                    for (int i = 0; i < 10; i++) {
                        for (int j = 0; j < 10; j++) { // Nested loops
                            if (i == j) {
                                Console.WriteLine(i + j);
                            }
                        }
                    }
                }
            }
        }";

            var factory = new AsyncFitnessTestFactory();

            // Act
            var result = await factory.AnalyzeCodeAsync(code);

            // Assert
            Assert.Equal(3, result.TotalCount);
            Assert.False(result.AllTestsPassed); // Should have failures
            Assert.True(result.PassedCount < result.TotalCount);
            Assert.Empty(result.Exceptions);
        }

        [Fact]
        public async Task AsyncFactory_Should_Respect_Custom_Options()
        {
            // Arrange
            var code = @"
        class Test {
            void ComplexMethod() {
                if (true) {}
                for (int i = 0; i < 10; i++) {}
                while (false) {}
                switch (1) {
                    case 1: break;
                    case 2: break;
                }
            }
        }";

            var options = new AsyncFitnessTestOptions
            {
                CyclomaticThreshold = 20, // High threshold
                MaxDegreeOfParallelism = 1,
                TestTimeout = TimeSpan.FromSeconds(5)
            };

            var factory = new AsyncFitnessTestFactory(options);

            // Act
            var result = await factory.AnalyzeCodeAsync(code);

            // Assert
            Assert.True(result.AllTestsPassed); // Should pass with higher threshold
            Assert.True(result.TotalExecutionTime < TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task AsyncFactory_Should_Handle_Cancellation()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var factory = new AsyncFitnessTestFactory();
            using var cts = new CancellationTokenSource();

            // Act & Assert
            cts.Cancel(); // Cancel immediately
            await Assert.ThrowsAsync<TaskCanceledException>(
                async () => await factory.AnalyzeCodeAsync(code, cancellationToken: cts.Token));
        }

        [Fact]
        public async Task AsyncFactory_Should_Analyze_Multiple_Code_Samples()
        {
            // Arrange
            var codeSamples = new Dictionary<string, string>
            {
                ["Simple"] = @"class Test { void Run() { Console.WriteLine(""Hello""); } }",
                ["Complex"] = @"
                    class Test {
                        void Run() {
                            for(int i = 0; i < 10; i++) {
                                for(int j = 0; j < 10; j++) {
                                    Console.WriteLine(i + j);
                                }
                            }
                        }
                    }",
                ["Inheritance"] = @"
                    class A {}
                    class B : A {}
                    class C : B {}"
            };

            var factory = new AsyncFitnessTestFactory();

            // Act
            var results = await factory.AnalyzeMultipleCodeSamplesAsync(codeSamples);

            // Assert
            Assert.Equal(3, results.Count);
            Assert.True(results.ContainsKey("Simple"));
            Assert.True(results.ContainsKey("Complex"));
            Assert.True(results.ContainsKey("Inheritance"));

            // Simple code should pass all tests
            Assert.True(results["Simple"].AllTestsPassed);

            // Complex code should have some failures (Big O)
            Assert.False(results["Complex"].AllTestsPassed);

            // Inheritance code should pass (within limits)
            Assert.True(results["Inheritance"].AllTestsPassed);
        }

        [Fact]
        public async Task AsyncFactory_Should_Provide_Performance_Summary()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var factory = new AsyncFitnessTestFactory();

            // Act
            var result = await factory.AnalyzeCodeAsync(code);
            var summary = AsyncFitnessTestFactory.GetSummary(result);
            var perfSummary = AsyncFitnessTestFactory.GetPerformanceSummary(result);

            // Assert
            Assert.Contains("3/3 tests passed", summary);
            Assert.Contains("PASS", summary); // Look for PASS text instead of specific emoji
            Assert.Contains("Total Execution Time:", summary);

            Assert.Contains("Performance Summary:", perfSummary);
            Assert.Contains("Total Execution Time:", perfSummary);
            Assert.Contains("Average Time per Test:", perfSummary);
            Assert.Contains("Success Rate: 100.0%", perfSummary);
        }

        [Fact]
        public async Task AsyncFactory_Should_Handle_Timeout_Gracefully()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var options = new AsyncFitnessTestOptions
            {
                TestTimeout = TimeSpan.FromMilliseconds(1) // Very short timeout
            };

            var factory = new AsyncFitnessTestFactory(options);

            // Act
            var result = await factory.AnalyzeCodeAsync(code);

            // Assert
            // Some tests might timeout and be captured as exceptions
            // But the factory should still return a result
            Assert.NotNull(result);
            Assert.True(result.TotalExecutionTime > TimeSpan.Zero);
        }

        [Fact]
        public async Task AsyncFactory_Should_Execute_Tests_In_Parallel()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var options = new AsyncFitnessTestOptions
            {
                MaxDegreeOfParallelism = 3 // Allow full parallelism
            };

            var factory = new AsyncFitnessTestFactory(options);

            // Act
            var startTime = DateTime.UtcNow;
            var result = await factory.AnalyzeCodeAsync(code);
            var endTime = DateTime.UtcNow;

            // Assert
            Assert.Equal(3, result.TotalCount);
            Assert.True(result.AllTestsPassed);
            
            // Parallel execution should be relatively fast
            var actualDuration = endTime - startTime;
            Assert.True(actualDuration < TimeSpan.FromSeconds(2)); // Should be much faster than 2 seconds
        }

        [Fact]
        public async Task AsyncFactory_Should_Handle_Custom_Test_Collection()
        {
            // Arrange
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            // Use only Big O and Cyclomatic tests
            var customTests = new List<IAsyncFitnessTest>
            {
                new AsyncBigOTest(),
                new AsyncCyclomaticComplexityTest()
            };

            var factory = new AsyncFitnessTestFactory(customTests);

            // Act
            var result = await factory.AnalyzeCodeAsync(code);

            // Assert
            Assert.Equal(2, result.TotalCount); // Only 2 tests
            Assert.True(result.AllTestsPassed);
            Assert.Empty(result.Exceptions);
        }
    }
}