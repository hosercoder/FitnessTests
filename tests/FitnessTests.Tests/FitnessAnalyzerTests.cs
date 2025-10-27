using FitnessTests.CodeAnalysis;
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
            var results = analyzer.AnalyzeCode(code).ToList();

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
            var results = analyzer.AnalyzeCode(code);
            var summary = FitnessAnalyzer.GetSummary(results);

            Assert.Contains("3/3 tests passed", summary);
            Assert.Contains("? PASS", summary);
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
            var results = analyzer.AnalyzeCode(code, cyclomaticThreshold: 20).ToList();

            // Should pass with higher threshold
            var complexityResult = results.First(r => r.TestName == "Cyclomatic Complexity");
            Assert.True(complexityResult.Passed);
        }
    }
}