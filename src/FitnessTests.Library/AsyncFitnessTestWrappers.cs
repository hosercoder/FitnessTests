using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Asynchronous wrapper for CyclomaticComplexityTest that implements IAsyncFitnessTest.
    /// </summary>
    public class AsyncCyclomaticComplexityTest : IAsyncFitnessTest
    {
        private readonly CyclomaticComplexityTest _test;

        public AsyncCyclomaticComplexityTest()
        {
            _test = new CyclomaticComplexityTest();
        }

        /// <summary>
        /// Runs the cyclomatic complexity test asynchronously.
        /// </summary>
        public async Task<FitnessResult> RunAsync(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return _test.Run(testName, tree, model, thresholdDepth);
            }, cancellationToken);
        }
    }

    /// <summary>
    /// Asynchronous wrapper for BigOTest that implements IAsyncFitnessTest.
    /// </summary>
    public class AsyncBigOTest : IAsyncFitnessTest
    {
        private readonly BigOTest _test;

        public AsyncBigOTest()
        {
            _test = new BigOTest();
        }

        /// <summary>
        /// Runs the Big O complexity test asynchronously.
        /// </summary>
        public async Task<FitnessResult> RunAsync(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return _test.Run(testName, tree, model, thresholdDepth);
            }, cancellationToken);
        }
    }

    /// <summary>
    /// Asynchronous wrapper for InheritanceTest that implements IAsyncFitnessTest.
    /// </summary>
    public class AsyncInheritanceTest : IAsyncFitnessTest
    {
        private readonly InheritanceTest _test;

        public AsyncInheritanceTest()
        {
            _test = new InheritanceTest();
        }

        /// <summary>
        /// Runs the inheritance depth test asynchronously.
        /// </summary>
        public async Task<FitnessResult> RunAsync(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return _test.Run(testName, tree, model, thresholdDepth);
            }, cancellationToken);
        }
    }
}