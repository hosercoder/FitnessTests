using FitnessTests.FitnessClasses;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTests.FitnessTests
{
    public class BigOTestTests
    {
        [Fact]
        public void BigO_Should_Pass_When_No_Nested_Loops()
        {
            var code = @"
        class Test {
            void Run() {
                for(int i=0; i<10; i++) {
                    Console.WriteLine(i);
                }
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run(tree, model);

            Assert.True(result.Passed);
        }

    }
}
