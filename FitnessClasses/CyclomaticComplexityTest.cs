using FitnessTests.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTests.FitnessClasses
{
    public class CyclomaticComplexityTest : IFitnessTest
    {
        public FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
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
                TestName = "Cyclomatic Complexity",
                Passed = complexity <= thresholdDepth,
                Details = $"Total complexity: {complexity}"
            };
        }
    }

}
