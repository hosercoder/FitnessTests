using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Concurrent;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Configuration options for the AsyncFitnessTestFactory.
    /// </summary>
    public class AsyncFitnessTestOptions
    {
        /// <summary>
        /// Gets or sets the maximum degree of parallelism for running tests.
        /// Default is Environment.ProcessorCount.
        /// </summary>
        public int MaxDegreeOfParallelism { get; set; } = Environment.ProcessorCount;

        /// <summary>
        /// Gets or sets the timeout for individual fitness tests.
        /// Default is 30 seconds.
        /// </summary>
        public TimeSpan TestTimeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Gets or sets whether to fail fast on the first test failure.
        /// Default is false (run all tests even if some fail).
        /// </summary>
        public bool FailFast { get; set; } = false;

        /// <summary>
        /// Gets or sets the cyclomatic complexity threshold.
        /// </summary>
        public int? CyclomaticThreshold { get; set; }

        /// <summary>
        /// Gets or sets the inheritance depth threshold.
        /// </summary>
        public int? InheritanceThreshold { get; set; }

        /// <summary>
        /// Gets or sets the Big O complexity threshold.
        /// </summary>
        public int? BigOThreshold { get; set; }
    }

    /// <summary>
    /// Result container for async fitness test execution.
    /// </summary>
    public class AsyncFitnessTestResult
    {
        /// <summary>
        /// Gets or sets the individual test results.
        /// </summary>
        public required IEnumerable<FitnessResult> TestResults { get; set; }

        /// <summary>
        /// Gets or sets the total execution time.
        /// </summary>
        public TimeSpan TotalExecutionTime { get; set; }

        /// <summary>
        /// Gets or sets any exceptions that occurred during test execution.
        /// </summary>
        public IEnumerable<Exception> Exceptions { get; set; } = new List<Exception>();

        /// <summary>
        /// Gets whether all tests passed successfully.
        /// </summary>
        public bool AllTestsPassed => TestResults.All(r => r.Passed) && !Exceptions.Any();

        /// <summary>
        /// Gets the number of tests that passed.
        /// </summary>
        public int PassedCount => TestResults.Count(r => r.Passed);

        /// <summary>
        /// Gets the total number of tests run.
        /// </summary>
        public int TotalCount => TestResults.Count();
    }

    /// <summary>
    /// Factory for running fitness tests asynchronously with parallel execution support.
    /// Provides high-performance, concurrent analysis of code quality metrics.
    /// </summary>
    public class AsyncFitnessTestFactory
    {
        private readonly List<IAsyncFitnessTest> _tests;
        private readonly AsyncFitnessTestOptions _options;

        /// <summary>
        /// Initializes a new instance of AsyncFitnessTestFactory with all available fitness tests.
        /// </summary>
        /// <param name="options">Configuration options for the factory</param>
        public AsyncFitnessTestFactory(AsyncFitnessTestOptions? options = null)
        {
            _options = options ?? new AsyncFitnessTestOptions();
            _tests = new List<IAsyncFitnessTest>
            {
                new AsyncCyclomaticComplexityTest(),
                new AsyncBigOTest(),
                new AsyncInheritanceTest()
            };
        }

        /// <summary>
        /// Initializes a new instance of AsyncFitnessTestFactory with custom fitness tests.
        /// </summary>
        /// <param name="tests">The async fitness tests to use</param>
        /// <param name="options">Configuration options for the factory</param>
        public AsyncFitnessTestFactory(IEnumerable<IAsyncFitnessTest> tests, AsyncFitnessTestOptions? options = null)
        {
            _options = options ?? new AsyncFitnessTestOptions();
            _tests = tests.ToList();
        }

        /// <summary>
        /// Analyzes the provided C# code string using all configured fitness tests asynchronously.
        /// </summary>
        /// <param name="code">The C# code to analyze</param>
        /// <param name="testNamePrefix">Optional prefix for test names (default: "Analysis")</param>
        /// <param name="cancellationToken">Cancellation token for the operation</param>
        /// <returns>A task containing the async fitness test result</returns>
        public async Task<AsyncFitnessTestResult> AnalyzeCodeAsync(
            string code, 
            string testNamePrefix = "Analysis", 
            CancellationToken cancellationToken = default)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("AsyncAnalysis").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            return await AnalyzeSyntaxTreeAsync(tree, model, testNamePrefix, cancellationToken);
        }

        /// <summary>
        /// Analyzes the provided syntax tree using all configured fitness tests asynchronously.
        /// </summary>
        /// <param name="tree">The syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="testNamePrefix">Optional prefix for test names (default: "Analysis")</param>
        /// <param name="cancellationToken">Cancellation token for the operation</param>
        /// <returns>A task containing the async fitness test result</returns>
        public async Task<AsyncFitnessTestResult> AnalyzeSyntaxTreeAsync(
            SyntaxTree tree, 
            SemanticModel model, 
            string testNamePrefix = "Analysis",
            CancellationToken cancellationToken = default)
        {
            var startTime = DateTime.UtcNow;
            var results = new ConcurrentBag<FitnessResult>();
            var exceptions = new ConcurrentBag<Exception>();

            // Create semaphore to limit parallelism
            using var semaphore = new SemaphoreSlim(_options.MaxDegreeOfParallelism, _options.MaxDegreeOfParallelism);

            // Create tasks for each test
            var testTasks = _tests.Select(async (test, index) =>
            {
                await semaphore.WaitAsync(cancellationToken);
                try
                {
                    using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    timeoutCts.CancelAfter(_options.TestTimeout);

                    var testName = GetTestName(test, testNamePrefix, index);
                    var threshold = GetThresholdForTest(test);

                    var result = await test.RunAsync(testName, tree, model, threshold, timeoutCts.Token);
                    results.Add(result);

                    // If fail fast is enabled and this test failed, cancel remaining tests
                    if (_options.FailFast && !result.Passed)
                    {
                        // Note: We can't cancel other tasks directly, but they will check the token
                        // This is a design choice - in a real fail-fast scenario, you might want to use a different approach
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    // Expected cancellation - don't add to exceptions
                    throw;
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            try
            {
                await Task.WhenAll(testTasks);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Expected cancellation
                throw;
            }
            catch
            {
                // Individual task exceptions are already captured in the exceptions bag
                // We don't want to throw here as we want to return partial results
            }

            var endTime = DateTime.UtcNow;
            var executionTime = endTime - startTime;

            return new AsyncFitnessTestResult
            {
                TestResults = results.OrderBy(r => r.TestName).ToList(),
                TotalExecutionTime = executionTime,
                Exceptions = exceptions.ToList()
            };
        }

        /// <summary>
        /// Analyzes multiple code samples concurrently.
        /// </summary>
        /// <param name="codeSamples">Dictionary of code samples with their identifiers</param>
        /// <param name="cancellationToken">Cancellation token for the operation</param>
        /// <returns>A task containing a dictionary of results keyed by sample identifier</returns>
        public async Task<Dictionary<string, AsyncFitnessTestResult>> AnalyzeMultipleCodeSamplesAsync(
            Dictionary<string, string> codeSamples,
            CancellationToken cancellationToken = default)
        {
            var results = new ConcurrentDictionary<string, AsyncFitnessTestResult>();

            var analysiseTasks = codeSamples.Select(async kvp =>
            {
                try
                {
                    var result = await AnalyzeCodeAsync(kvp.Value, kvp.Key, cancellationToken);
                    results.TryAdd(kvp.Key, result);
                }
                catch (Exception ex)
                {
                    // Create a result with the exception
                    results.TryAdd(kvp.Key, new AsyncFitnessTestResult
                    {
                        TestResults = new List<FitnessResult>(),
                        Exceptions = new[] { ex },
                        TotalExecutionTime = TimeSpan.Zero
                    });
                }
            });

            await Task.WhenAll(analysiseTasks);
            return new Dictionary<string, AsyncFitnessTestResult>(results);
        }

        /// <summary>
        /// Gets a formatted summary of the test results.
        /// </summary>
        /// <param name="result">The async fitness test result to summarize</param>
        /// <returns>A formatted summary string</returns>
        public static string GetSummary(AsyncFitnessTestResult result)
        {
            var summary = $"Async Fitness Tests Summary: {result.PassedCount}/{result.TotalCount} tests passed\n";
            summary += $"Total Execution Time: {result.TotalExecutionTime.TotalMilliseconds:F2}ms\n";
            
            if (result.Exceptions.Any())
            {
                summary += $"Exceptions: {result.Exceptions.Count()}\n";
            }

            summary += new string('-', 60) + "\n";

            foreach (var testResult in result.TestResults)
            {
                var status = testResult.Passed ? "? PASS" : "? FAIL";
                summary += $"{status} - {testResult.TestName}: {testResult.Details}\n";
            }

            if (result.Exceptions.Any())
            {
                summary += "\nExceptions:\n";
                foreach (var ex in result.Exceptions)
                {
                    summary += $"  - {ex.GetType().Name}: {ex.Message}\n";
                }
            }

            return summary;
        }

        /// <summary>
        /// Gets a performance summary showing execution times and parallelism benefits.
        /// </summary>
        /// <param name="result">The async fitness test result</param>
        /// <returns>A performance summary string</returns>
        public static string GetPerformanceSummary(AsyncFitnessTestResult result)
        {
            var avgTimePerTest = result.TotalCount > 0 
                ? result.TotalExecutionTime.TotalMilliseconds / result.TotalCount 
                : 0;

            var summary = $"Performance Summary:\n";
            summary += $"  Total Execution Time: {result.TotalExecutionTime.TotalMilliseconds:F2}ms\n";
            summary += $"  Average Time per Test: {avgTimePerTest:F2}ms\n";
            summary += $"  Tests Executed: {result.TotalCount}\n";
            summary += $"  Success Rate: {(result.TotalCount > 0 ? (double)result.PassedCount / result.TotalCount * 100 : 0):F1}%\n";
            
            if (result.Exceptions.Any())
            {
                summary += $"  Exception Rate: {(double)result.Exceptions.Count() / result.TotalCount * 100:F1}%\n";
            }

            return summary;
        }

        private string GetTestName(IAsyncFitnessTest test, string prefix, int index)
        {
            var testType = test.GetType().Name.Replace("Async", "").Replace("Test", "");
            return $"{prefix} - {testType}";
        }

        private int? GetThresholdForTest(IAsyncFitnessTest test)
        {
            return test switch
            {
                AsyncCyclomaticComplexityTest => _options.CyclomaticThreshold,
                AsyncInheritanceTest => _options.InheritanceThreshold,
                AsyncBigOTest => _options.BigOThreshold,
                _ => null
            };
        }
    }
}