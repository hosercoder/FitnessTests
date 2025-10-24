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
            var result = test.Run(tree, model, null); // thresholdDepth is not used by BigOTest, but required by interface

            Assert.True(result.Passed);
        }

        [Fact]
        public void BigO_Should_Fail_When_Nested_Loops_Present()
        {
            var code = @"
        class Test {
            void Run() {
                for(int i=0; i<10; i++) {
                    for(int j=0; j<10; j++) {
                        Console.WriteLine(i + j);
                    }
                }
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run(tree, model, null);

            Assert.False(result.Passed);
        }

        [Fact]
        public void BigO_Should_Pass_When_Multiple_Independent_Loops()
        {
            var code = @"
        class Test {
            void Run() {
                for(int i=0; i<10; i++) {
                    Console.WriteLine(i);
                }
                for(int j=0; j<10; j++) {
                    Console.WriteLine(j);
                }
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run(tree, model, null);

            Assert.True(result.Passed);
        }

        [Fact]
        public void BigO_Should_Pass_When_No_Loops()
        {
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello World"");
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run(tree, model, null);

            Assert.True(result.Passed);
        }
    }
}
