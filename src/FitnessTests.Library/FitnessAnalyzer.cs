using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Provides a convenient way to run all fitness tests on C# code.
    /// Automatically discovers all implementations of IFitnessTest in the current assembly.
    /// </summary>
    public class FitnessAnalyzer
    {
        private readonly List<IFitnessTest> _tests;

        /// <summary>
        /// Initializes a new instance of FitnessAnalyzer with all available fitness tests.
        /// Automatically discovers all IFitnessTest implementations in the current assembly.
        /// </summary>
        public FitnessAnalyzer()
        {
            _tests = DiscoverFitnessTests();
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
                int? threshold = GetThresholdForTest(test, cyclomaticThreshold, inheritanceThreshold);
                string testName = GetTestName(test);

                results.Add(test.Run(testName, tree, model, threshold));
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

        /// <summary>
        /// Gets all discovered fitness tests.
        /// </summary>
        /// <returns>A collection of all fitness test instances</returns>
        public IEnumerable<IFitnessTest> GetAllTests()
        {
            return _tests.AsReadOnly();
        }

        /// <summary>
        /// Gets the names of all discovered fitness tests.
        /// </summary>
        /// <returns>A collection of test names</returns>
        public IEnumerable<string> GetTestNames()
        {
            return _tests.Select(GetTestName);
        }

        /// <summary>
        /// Discovers all implementations of IFitnessTest in the current assembly.
        /// </summary>
        /// <returns>A list of instantiated fitness test objects</returns>
        private static List<IFitnessTest> DiscoverFitnessTests()
        {
            var tests = new List<IFitnessTest>();
            var assembly = Assembly.GetExecutingAssembly();

            try
            {
                var fitnessTestTypes = assembly.GetTypes()
                    .Where(type => typeof(IFitnessTest).IsAssignableFrom(type) && 
                                   !type.IsInterface && 
                                   !type.IsAbstract &&
                                   type.GetConstructor(Type.EmptyTypes) != null) // Must have parameterless constructor
                    .OrderBy(type => type.Name); // Sort for consistent ordering

                foreach (var testType in fitnessTestTypes)
                {
                    try
                    {
                        var testInstance = (IFitnessTest)Activator.CreateInstance(testType)!;
                        tests.Add(testInstance);
                    }
                    catch (Exception ex)
                    {
                        // Log the error but continue with other tests
                        // In a production environment, you might want to use a proper logger
                        System.Diagnostics.Debug.WriteLine($"Failed to create instance of {testType.Name}: {ex.Message}");
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                // Handle cases where some types couldn't be loaded
                System.Diagnostics.Debug.WriteLine($"Some types couldn't be loaded: {string.Join(", ", ex.LoaderExceptions?.Select(e => e.Message) ?? Array.Empty<string>())}");
                
                // Still try to work with the types that were loaded successfully
                var loadedTypes = ex.Types.Where(t => t != null).Cast<Type>();
                var fitnessTestTypes = loadedTypes
                    .Where(type => typeof(IFitnessTest).IsAssignableFrom(type) && 
                                   !type.IsInterface && 
                                   !type.IsAbstract &&
                                   type.GetConstructor(Type.EmptyTypes) != null)
                    .OrderBy(type => type.Name);

                foreach (var testType in fitnessTestTypes)
                {
                    try
                    {
                        var testInstance = (IFitnessTest)Activator.CreateInstance(testType)!;
                        tests.Add(testInstance);
                    }
                    catch (Exception createEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to create instance of {testType.Name}: {createEx.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback to hardcoded list if reflection fails
                System.Diagnostics.Debug.WriteLine($"Reflection failed, falling back to hardcoded tests: {ex.Message}");
                return GetFallbackTests();
            }

            // If no tests were discovered, fall back to hardcoded list
            if (tests.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("No tests discovered via reflection, using fallback tests");
                return GetFallbackTests();
            }

            return tests;
        }

        /// <summary>
        /// Provides a fallback list of fitness tests in case reflection fails.
        /// </summary>
        /// <returns>A list of hardcoded fitness test instances</returns>
        private static List<IFitnessTest> GetFallbackTests()
        {
            return new List<IFitnessTest>
            {
                new CyclomaticComplexityTest(),
                new BigOTest(),
                new InheritanceTest()
            };
        }

        /// <summary>
        /// Gets the appropriate threshold for a specific test based on its type.
        /// </summary>
        /// <param name="test">The fitness test instance</param>
        /// <param name="cyclomaticThreshold">Cyclomatic complexity threshold</param>
        /// <param name="inheritanceThreshold">Inheritance depth threshold</param>
        /// <returns>The appropriate threshold for the test, or null if not applicable</returns>
        private static int? GetThresholdForTest(IFitnessTest test, int? cyclomaticThreshold, int? inheritanceThreshold)
        {
            return test switch
            {
                CyclomaticComplexityTest => cyclomaticThreshold,
                InheritanceTest => inheritanceThreshold,
                _ => null
            };
        }

        /// <summary>
        /// Gets a friendly name for a fitness test.
        /// </summary>
        /// <param name="test">The fitness test instance</param>
        /// <returns>A user-friendly test name</returns>
        private static string GetTestName(IFitnessTest test)
        {
            return test switch
            {
                CyclomaticComplexityTest => "Cyclomatic Complexity",
                BigOTest => "Big O Complexity Analysis",
                InheritanceTest => "Inheritance Depth",
                _ => FormatTestName(test.GetType().Name)
            };
        }

        /// <summary>
        /// Formats a class name into a user-friendly test name.
        /// </summary>
        /// <param name="className">The class name to format</param>
        /// <returns>A formatted test name</returns>
        private static string FormatTestName(string className)
        {
            if (string.IsNullOrEmpty(className))
            {
                return "Unknown Test";
            }

            // Remove "Test" suffix if present
            if (className.EndsWith("Test"))
            {
                className = className[..^4];
            }

            // Add spaces before capital letters (PascalCase to readable format)
            return System.Text.RegularExpressions.Regex.Replace(className, "(?<!^)([A-Z])", " $1");
        }
    }
}