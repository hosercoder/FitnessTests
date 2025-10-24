using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTests.Models
{
    public interface IFitnessTest
    {
        FitnessResult Run(SyntaxTree tree, SemanticModel model, int? thresholdDepth = null);
    }
}
