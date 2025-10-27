using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;

namespace FitnessTests.Library.Interfaces
{
    /// <summary>
    /// Interface for fitness tests that analyze code quality metrics.
    /// </summary>
    public interface IFitnessTest
    {
        /// <summary>
        /// Runs the fitness test on the provided syntax tree and semantic model.
        /// </summary>
        /// <param name="tree">The C# syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="thresholdDepth">Optional threshold value (uses sensible default if not specified)</param>
        /// <returns>A FitnessResult containing test results</returns>
        FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null);
    }
}