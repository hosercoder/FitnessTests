using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Analyzes cyclomatic complexity by counting decision points in methods.
    /// Default threshold is 10, which is considered a reasonable upper limit for method complexity.
    /// </summary>
    public class CyclomaticComplexityTest : IFitnessTest
    {
        /// <summary>
        /// Runs the cyclomatic complexity test on the provided code.
        /// </summary>
        /// <param name="testName">The name to use for this test instance</param>
        /// <param name="tree">The C# syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="thresholdDepth">Optional complexity threshold (default: 10)</param>
        /// <returns>A FitnessResult indicating if complexity is within acceptable limits</returns>
        public FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
        {
            if (!thresholdDepth.HasValue)
            {
                thresholdDepth = 10; // Default threshold
            }

            var methods = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>();
            int complexity = 0;

            foreach (var method in methods)
            {
                var decisionPoints = method.DescendantNodes().Count(n =>
                    n is IfStatementSyntax || n is ForStatementSyntax ||
                    n is WhileStatementSyntax || n is CaseSwitchLabelSyntax ||
                    n is ConditionalExpressionSyntax || n is BinaryExpressionSyntax be &&
                    (be.Kind() == Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalAndExpression ||
                     be.Kind() == Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalOrExpression));

                complexity += decisionPoints + 1;
            }

            return new FitnessResult
            {
                TestName = testName ?? "Cyclomatic Complexity",
                Passed = complexity <= thresholdDepth,
                Details = $"Total complexity: {complexity}, Threshold: {thresholdDepth}"
            };
        }
    }
}