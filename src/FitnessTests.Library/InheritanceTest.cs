using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Analyzes inheritance depth to prevent overly deep inheritance hierarchies.
    /// Default threshold is 3 levels, which follows object-oriented design best practices.
    /// </summary>
    public class InheritanceTest : IFitnessTest
    {
        /// <summary>
        /// Runs the inheritance depth test on the provided code.
        /// </summary>
        /// <param name="testName">The name to use for this test instance</param>
        /// <param name="tree">The C# syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="thresholdDepth">Optional inheritance depth threshold (default: 3)</param>
        /// <returns>A FitnessResult indicating if inheritance depth is within acceptable limits</returns>
        public FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
        {
            if (!thresholdDepth.HasValue)
            {
                thresholdDepth = 3; // Default threshold
            }

            var classes = tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>();
            int maxDepth = 0;

            foreach (var cls in classes)
            {
                var symbol = model.GetDeclaredSymbol(cls) as INamedTypeSymbol;
                int depth = 0;
                var baseType = symbol?.BaseType;
                while (baseType != null && baseType.Name != "Object")
                {
                    depth++;
                    baseType = baseType.BaseType;
                }
                maxDepth = Math.Max(maxDepth, depth);
            }

            return new FitnessResult
            {
                TestName = testName ?? "Inheritance Depth",
                Passed = maxDepth <= thresholdDepth.Value,
                Details = $"Max inheritance depth: {maxDepth}, Threshold: {thresholdDepth}"
            };
        }
    }
}