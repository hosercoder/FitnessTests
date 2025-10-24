using FitnessTests.FitnessClasses;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTests.FitnessTests
{
    public class CyclomaticComplexityTestTests
    {
        [Fact]
        public void Complexity_Should_Pass_When_Simple()
        {
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new CyclomaticComplexityTest();
            var result = test.Run(tree, model); // No need to pass null explicitly

            Assert.True(result.Passed);
        }

        [Fact]
        public void Complexity_Should_Fail_When_Too_Complex()
        {
            var code = @"
        class Test {
            void Run() {
                if (true) {}
                for (int i = 0; i < 11; i++) {}
                while (false) {}
                switch (1) {
                    case 1: break;
                    case 2: break;
                }
                if (true && false || true) {}
                if (true && false || true) {}
            }
        }";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new CyclomaticComplexityTest();
            var result = test.Run(tree, model); // No need to pass null explicitly

            Assert.False(result.Passed);
        }

        [Fact]
        public void Complexity_Should_Pass_When_Custom_Threshold_Is_Higher()
        {
            var code = @"
        class Test {
            void Run() {
                if (true) {}
                for (int i = 0; i < 11; i++) {}
                while (false) {}
                switch (1) {
                    case 1: break;
                    case 2: break;
                }
                if (true && false || true) {}
                if (true && false || true) {}
            }
        }";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new CyclomaticComplexityTest();
            var result = test.Run(tree, model, thresholdDepth: 20); // Named parameter for clarity

            Assert.True(result.Passed);
        }

        [Fact]
        public void Complexity_Should_Fail_When_Custom_Threshold_Is_Lower()
        {
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new CyclomaticComplexityTest();
            var result = test.Run(tree, model, thresholdDepth: 0); // Named parameter for clarity

            Assert.False(result.Passed);
        }
    }
}
