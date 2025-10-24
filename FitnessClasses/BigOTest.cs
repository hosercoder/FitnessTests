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
    public class BigOTest : IFitnessTest
    {
        public FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
        {
            // thresholdDepth is not used by BigOTest, but required by interface
            var loops = tree.GetRoot().DescendantNodes().OfType<ForStatementSyntax>().Count();
            var nestedLoops = tree.GetRoot().DescendantNodes().OfType<ForStatementSyntax>()
                .Where(loop => loop.DescendantNodes().OfType<ForStatementSyntax>().Any()).Count();

            var passed = nestedLoops == 0;
            return new FitnessResult
            {
                TestName = "Big O Complexity",
                Passed = passed,
                Details = $"Found {loops} loops, {nestedLoops} nested."
            };
        }
    }

}
