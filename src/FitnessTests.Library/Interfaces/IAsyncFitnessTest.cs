using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;

namespace FitnessTests.Library.Interfaces
{
    /// <summary>
    /// Asynchronous interface for fitness tests that analyze code quality metrics.
    /// </summary>
    public interface IAsyncFitnessTest
    {
        /// <summary>
        /// Runs the fitness test asynchronously on the provided syntax tree and semantic model.
        /// </summary>
        /// <param name="testName">The name to use for this test instance</param>
        /// <param name="tree">The C# syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="thresholdDepth">Optional threshold value (uses sensible default if not specified)</param>
        /// <param name="cancellationToken">Cancellation token for the operation</param>
        /// <returns>A Task containing a FitnessResult with test results</returns>
        Task<FitnessResult> RunAsync(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null, CancellationToken cancellationToken = default);
    }
}