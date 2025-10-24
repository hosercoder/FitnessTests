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
    public class InheritanceTest : IFitnessTest
    {
        public FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
        {
            if(!thresholdDepth.HasValue)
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
                TestName = "Inheritance Depth",
                Passed = maxDepth <= thresholdDepth.Value,
                Details = $"Max inheritance depth: {maxDepth}"
            };
        }
    }

}
