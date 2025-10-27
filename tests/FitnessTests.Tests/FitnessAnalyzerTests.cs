using FitnessTests.CodeAnalysis;
using FitnessTests.Library.Interfaces;
using Microsoft.CodeAnalysis.CSharp;

namespace FitnessTests.Tests
{
    public class FitnessAnalyzerTests
    {
        [Fact]
        public void FitnessAnalyzer_Should_Run_All_Tests_On_Simple_Code()
        {
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var analyzer = new FitnessAnalyzer();
            var results = analyzer.AnalyzeCode("test", code).ToList();

            Assert.Equal(3, results.Count);
            Assert.All(results, result => Assert.True(result.Passed));
        }

        [Fact]
        public void FitnessAnalyzer_Should_Provide_Summary()
        {
            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            var analyzer = new FitnessAnalyzer();
            var results = analyzer.AnalyzeCode("test", code);
            var summary = FitnessAnalyzer.GetSummary(results);

            Assert.Contains("3/3 tests passed", summary);
            Assert.Contains("PASS", summary); // Look for PASS text (works with both ✅ and ?)
        }

        [Fact]
        public void FitnessAnalyzer_Should_Handle_Custom_Thresholds()
        {
            var code = @"
        class Test {
            void Run() {
                if (true) {}
                for (int i = 0; i < 11; i++) {}
                while (false) {}
            }
        }";

            var analyzer = new FitnessAnalyzer();
            var results = analyzer.AnalyzeCode("test", code, cyclomaticThreshold: 20).ToList();

            // Should pass with higher threshold
            var complexityResult = results.First(r => r.TestName == "test_Cyclomatic Complexity");
            Assert.True(complexityResult.Passed);
        }

        [Fact]
        public void FitnessAnalyzer_Should_Automatically_Discover_All_Fitness_Tests()
        {
            // Arrange
            var analyzer = new FitnessAnalyzer();

            // Act
            var allTests = analyzer.GetAllTests().ToList();
            var testNames = analyzer.GetTestNames().ToList();

            // Assert
            Assert.Equal(3, allTests.Count); // Should discover CyclomaticComplexityTest, BigOTest, and InheritanceTest
            Assert.Contains(testNames, name => name == "Cyclomatic Complexity");
            Assert.Contains(testNames, name => name == "Big O Complexity Analysis");
            Assert.Contains(testNames, name => name == "Inheritance Depth");

            // Verify that we have the correct types
            var testTypes = allTests.Select(t => t.GetType().Name).OrderBy(name => name).ToList();
            Assert.Contains("BigOTest", testTypes);
            Assert.Contains("CyclomaticComplexityTest", testTypes);
            Assert.Contains("InheritanceTest", testTypes);
        }

        [Fact]
        public void FitnessAnalyzer_Should_Handle_No_Tests_Gracefully()
        {
            // Arrange - Create analyzer with empty test collection
            var analyzer = new FitnessAnalyzer(new List<IFitnessTest>());

            var code = @"
        class Test {
            void Run() {
                Console.WriteLine(""Hello"");
            }
        }";

            // Act
            var results = analyzer.AnalyzeCode("test", code).ToList();

            // Assert
            Assert.Empty(results);
        }

        [Fact]
        public void FitnessAnalyzer_Should_Format_Test_Names_Correctly()
        {
            // Arrange
            var analyzer = new FitnessAnalyzer();

            // Act
            var testNames = analyzer.GetTestNames().ToList();

            // Assert
            Assert.All(testNames, name =>
            {
                Assert.False(string.IsNullOrWhiteSpace(name));
                Assert.DoesNotContain("Test", name); // Should remove "Test" suffix
                Assert.True(char.IsUpper(name[0])); // Should start with capital letter
            });
        }

        [Fact]
        public void FitnessAnalyzer_Should_Use_Reflection_Discovery_By_Default()
        {
            // Arrange & Act
            var analyzer = new FitnessAnalyzer();
            var discoveredTests = analyzer.GetAllTests().ToList();

            // Assert
            Assert.NotEmpty(discoveredTests);
            Assert.True(discoveredTests.Count >= 3); // Should find at least the 3 main tests

            // Verify all discovered tests implement IFitnessTest
            Assert.All(discoveredTests, test => 
                Assert.True(test is IFitnessTest));
        }
    }
}