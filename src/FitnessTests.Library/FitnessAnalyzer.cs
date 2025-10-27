using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Provides a convenient way to run all fitness tests on C# code.
    /// </summary>
    public class FitnessAnalyzer
    {
        private readonly List<IFitnessTest> _tests;

        /// <summary>
        /// Initializes a new instance of FitnessAnalyzer with all available fitness tests.
        /// </summary>
        public FitnessAnalyzer()
        {
            _tests = new List<IFitnessTest>
            {
                new CyclomaticComplexityTest(),
                new BigOTest(),
                new InheritanceTest()
            };
        }

        /// <summary>
        /// Initializes a new instance of FitnessAnalyzer with custom fitness tests.
        /// </summary>
        /// <param name="tests">The fitness tests to use</param>
        public FitnessAnalyzer(IEnumerable<IFitnessTest> tests)
        {
            _tests = tests.ToList();
        }

        /// <summary>
        /// Analyzes the provided C# code string using all configured fitness tests.
        /// </summary>
        /// <param name="code">The C# code to analyze</param>
        /// <param name="cyclomaticThreshold">Optional cyclomatic complexity threshold</param>
        /// <param name="inheritanceThreshold">Optional inheritance depth threshold</param>
        /// <returns>A collection of FitnessResult objects</returns>
        public IEnumerable<FitnessResult> AnalyzeCode(string code, int? cyclomaticThreshold = null, int? inheritanceThreshold = null)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Analysis").AddSyntaxTrees(tree);
            var model = compilation.GetSemanticModel(tree);

            return AnalyzeSyntaxTree(tree, model, cyclomaticThreshold, inheritanceThreshold);
        }

        /// <summary>
        /// Analyzes the provided syntax tree using all configured fitness tests.
        /// </summary>
        /// <param name="tree">The syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="cyclomaticThreshold">Optional cyclomatic complexity threshold</param>
        /// <param name="inheritanceThreshold">Optional inheritance depth threshold</param>
        /// <returns>A collection of FitnessResult objects</returns>
        public IEnumerable<FitnessResult> AnalyzeSyntaxTree(SyntaxTree tree, SemanticModel model, int? cyclomaticThreshold = null, int? inheritanceThreshold = null)
        {
            var results = new List<FitnessResult>();

            foreach (var test in _tests)
            {
                int? threshold = test switch
                {
                    CyclomaticComplexityTest => cyclomaticThreshold,
                    InheritanceTest => inheritanceThreshold,
                    _ => null
                };

                results.Add(test.Run(tree, model, threshold));
            }

            return results;
        }

        /// <summary>
        /// Gets a summary of all test results.
        /// </summary>
        /// <param name="results">The fitness test results to summarize</param>
        /// <returns>A summary string</returns>
        public static string GetSummary(IEnumerable<FitnessResult> results)
        {
            var resultList = results.ToList();
            var passed = resultList.Count(r => r.Passed);
            var total = resultList.Count;

            var summary = $"Fitness Tests Summary: {passed}/{total} tests passed\n";
            summary += new string('-', 50) + "\n";

            foreach (var result in resultList)
            {
                var status = result.Passed ? "? PASS" : "? FAIL";
                summary += $"{status} - {result.TestName}: {result.Details}\n";
            }

            return summary;
        }
    }
}