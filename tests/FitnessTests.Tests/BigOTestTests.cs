using FitnessTests.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace FitnessTests.Tests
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
            var result = test.Run("Test", tree, model); // Uses default O(n) threshold

            Assert.True(result.Passed);
            Assert.Contains("Time Complexity: O(n)", result.Details);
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
            var result = test.Run("Test", tree, model);

            Assert.False(result.Passed);
            Assert.Contains("Time Complexity: O(n²)", result.Details);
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
            var result = test.Run("Test", tree, model);

            Assert.True(result.Passed);
            Assert.Contains("Time Complexity: O(n)", result.Details);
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
            var result = test.Run("Test", tree, model);

            Assert.True(result.Passed);
            Assert.Contains("Time Complexity: O(1)", result.Details);
        }

        [Fact]
        public void BigO_Should_Respect_Custom_Threshold()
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
            
            // Set threshold to O(1) - should fail for O(n) code
            var result = test.Run("Test", tree, model, (int)BigOComplexity.O1);

            Assert.False(result.Passed);
            Assert.Contains("Threshold: O(1)", result.Details);
        }

        [Fact]
        public void BigO_Should_Detect_Recursion()
        {
            var code = @"
        class Test {
            int Fibonacci(int n) {
                if (n <= 1) return n;
                return Fibonacci(n - 1) + Fibonacci(n - 2);
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run("Test", tree, model);

            Assert.False(result.Passed); // Should fail due to exponential complexity
            Assert.Contains("Has Recursion: True", result.Details);
            Assert.Contains("Time Complexity: O(2^n)", result.Details);
        }

        [Fact]
        public void BigO_Should_Detect_Triple_Nested_Loops()
        {
            var code = @"
        class Test {
            void Run() {
                for(int i=0; i<10; i++) {
                    for(int j=0; j<10; j++) {
                        for(int k=0; k<10; k++) {
                            Console.WriteLine(i + j + k);
                        }
                    }
                }
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            var result = test.Run("Test", tree, model);

            Assert.False(result.Passed);
            Assert.Contains("Time Complexity: O(n³)", result.Details);
            Assert.Contains("Max Nesting Depth: 3", result.Details);
        }

        [Fact]
        public void BigO_Should_Analyze_Space_Complexity_With_Data_Structures()
        {
            var code = @"
        class Test {
            void Run() {
                var list = new List<int>();
                for(int i=0; i<10; i++) {
                    list.Add(i);
                }
            }
        }";
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Test").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            var test = new BigOTest();
            // Use O(n) threshold since both time and space are O(n)
            var result = test.Run("Test", tree, model, (int)BigOComplexity.ON);

            Assert.True(result.Passed); // Should pass with O(n) threshold
            Assert.Contains("Space Complexity: O(n)", result.Details);
            Assert.Contains("Has Data Allocations: True", result.Details);
        }

        [Fact]
        public void BigO_Should_Pass_With_Higher_Threshold_For_Quadratic()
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
            
            // Set threshold to O(n²) - should pass for O(n²) code
            var result = test.Run("Test", tree, model, (int)BigOComplexity.ON2);

            Assert.True(result.Passed);
            Assert.Contains("Threshold: O(n²)", result.Details);
            Assert.Contains("Time Complexity: O(n²)", result.Details);
        }
    }
}