using FitnessTests.FitnessClasses;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTests.FitnessTests
{
    public class InheritanceTestTests
    {
        [Fact]
        public void Inheritance_Should_Pass_When_Depth_Is_Low()
        {
            var code = @"
        class A {}
        class B : A {}
        class C : B {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, null); // Use default threshold of 3

            Assert.True(result.Passed);
        }

        [Fact]
        public void Inheritance_Should_Fail_When_Depth_Is_High()
        {
            var code = @"
        class A {}
        class B : A {}
        class C : B {}
        class D : C {}
        class E : D {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, null); // Use default threshold of 3

            Assert.False(result.Passed);
        }

        [Fact]
        public void Inheritance_Should_Pass_When_Custom_Threshold_Is_Higher()
        {
            var code = @"
        class A {}
        class B : A {}
        class C : B {}
        class D : C {}
        class E : D {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, 5); // Use higher threshold

            Assert.True(result.Passed);
        }

        [Fact]
        public void Inheritance_Should_Fail_When_Custom_Threshold_Is_Lower()
        {
            var code = @"
        class A {}
        class B : A {}
        class C : B {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, 1); // Use lower threshold

            Assert.False(result.Passed);
        }

        [Fact]
        public void Inheritance_Should_Pass_When_No_Inheritance()
        {
            var code = @"
        class A {}
        class B {}
        class C {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, null);

            Assert.True(result.Passed);
        }

        [Fact]
        public void Inheritance_Should_Pass_When_Single_Level_Inheritance()
        {
            var code = @"
        class A {}
        class B : A {}";

            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new InheritanceTest();
            var result = test.Run(tree, model, null);

            Assert.True(result.Passed);
        }
    }
}
