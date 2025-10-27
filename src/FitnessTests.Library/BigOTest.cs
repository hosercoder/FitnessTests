using FitnessTests.Library.Interfaces;
using FitnessTests.Library.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Analyzes Big O complexity by detecting nested loop structures, recursion, and space allocations.
    /// Uses BigOComplexity enum as threshold to determine acceptable complexity levels.
    /// </summary>
    public class BigOTest : IFitnessTest
    {
        /// <summary>
        /// Runs the Big O complexity test on the provided code.
        /// </summary>
        /// <param name="testName">The name to use for this test instance</param>
        /// <param name="tree">The C# syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <param name="thresholdDepth">Threshold as BigOComplexity enum value (default: O(n) = 3)</param>
        /// <returns>A FitnessResult indicating if complexity exceeds threshold</returns>
        public FitnessResult Run(string testName, SyntaxTree tree, SemanticModel model, int? thresholdDepth = null)
        {
            // Default threshold is O(n) if not specified - this maintains backward compatibility
            var maxAllowedComplexity = (BigOComplexity)(thresholdDepth ?? (int)BigOComplexity.ON);
            
            var analysisResult = AnalyzeComplexity(tree, model);
            
            // Determine if the code passes based on both time and space complexity
            var timeComplexityPassed = analysisResult.TimeComplexity <= maxAllowedComplexity;
            var spaceComplexityPassed = analysisResult.SpaceComplexity <= maxAllowedComplexity;
            var overallPassed = timeComplexityPassed && spaceComplexityPassed;

            var details = BuildDetailsString(analysisResult, maxAllowedComplexity, timeComplexityPassed, spaceComplexityPassed);

            return new FitnessResult
            {
                TestName = testName ?? "Big O Complexity Analysis",
                Passed = overallPassed,
                Details = details
            };
        }

        /// <summary>
        /// Performs comprehensive Big O complexity analysis on the syntax tree.
        /// </summary>
        /// <param name="tree">The syntax tree to analyze</param>
        /// <param name="model">The semantic model for the syntax tree</param>
        /// <returns>BigOAnalysisResult containing detailed complexity information</returns>
        private BigOAnalysisResult AnalyzeComplexity(SyntaxTree tree, SemanticModel model)
        {
            var root = tree.GetRoot();
            
            var result = new BigOAnalysisResult();
            
            // Analyze loop structures
            AnalyzeLoops(root, result);
            
            // Analyze recursion
            AnalyzeRecursion(root, model, result);
            
            // Analyze space allocations
            AnalyzeSpaceAllocations(root, model, result);
            
            // Determine complexities based on analysis
            DetermineTimeComplexity(result);
            DetermineSpaceComplexity(result);
            
            return result;
        }

        /// <summary>
        /// Analyzes loop structures to determine nesting depth and patterns.
        /// </summary>
        private void AnalyzeLoops(SyntaxNode root, BigOAnalysisResult result)
        {
            var allLoops = root.DescendantNodes().OfType<StatementSyntax>()
                .Where(IsLoopStatement).ToList();
            
            result.TotalLoops = allLoops.Count;
            
            if (allLoops.Any())
            {
                result.MaxNestingDepth = CalculateMaxNestingDepth(root);
                result.NestedLoopCount = CountNestedLoops(allLoops);
            }
        }

        /// <summary>
        /// Analyzes methods for recursive patterns.
        /// </summary>
        private void AnalyzeRecursion(SyntaxNode root, SemanticModel model, BigOAnalysisResult result)
        {
            var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();
            
            foreach (var method in methods)
            {
                var methodSymbol = model.GetDeclaredSymbol(method);
                if (methodSymbol != null && ContainsRecursiveCall(method, methodSymbol.Name))
                {
                    result.HasRecursion = true;
                    break;
                }
            }
        }

        /// <summary>
        /// Analyzes space allocations like arrays, lists, and other data structures.
        /// </summary>
        private void AnalyzeSpaceAllocations(SyntaxNode root, SemanticModel model, BigOAnalysisResult result)
        {
            var objectCreations = root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>();
            var arrayCreations = root.DescendantNodes().OfType<ArrayCreationExpressionSyntax>();
            
            result.HasDataStructureAllocations = objectCreations.Any(IsDataStructureAllocation) || 
                                               arrayCreations.Any();
        }

        /// <summary>
        /// Determines time complexity based on loop nesting and recursion patterns.
        /// </summary>
        private void DetermineTimeComplexity(BigOAnalysisResult result)
        {
            if (result.HasRecursion)
            {
                // Simple heuristic: assume exponential for recursion unless proven otherwise
                result.TimeComplexity = BigOComplexity.O2N;
            }
            else if (result.MaxNestingDepth >= 3)
            {
                result.TimeComplexity = BigOComplexity.ON3;
            }
            else if (result.MaxNestingDepth == 2 || result.NestedLoopCount > 0)
            {
                result.TimeComplexity = BigOComplexity.ON2;
            }
            else if (result.TotalLoops > 0)
            {
                result.TimeComplexity = BigOComplexity.ON;
            }
            else
            {
                result.TimeComplexity = BigOComplexity.O1;
            }
        }

        /// <summary>
        /// Determines space complexity based on data structure allocations and recursion.
        /// </summary>
        private void DetermineSpaceComplexity(BigOAnalysisResult result)
        {
            if (result.HasRecursion)
            {
                // Recursion typically uses O(n) space for call stack
                result.SpaceComplexity = BigOComplexity.ON;
            }
            else if (result.HasDataStructureAllocations)
            {
                // Assume linear space for data structure allocations
                result.SpaceComplexity = BigOComplexity.ON;
            }
            else
            {
                result.SpaceComplexity = BigOComplexity.O1;
            }
        }

        /// <summary>
        /// Calculates the maximum nesting depth of loops in the syntax tree.
        /// </summary>
        private int CalculateMaxNestingDepth(SyntaxNode root)
        {
            return CalculateNestingDepthRecursive(root, 0);
        }

        /// <summary>
        /// Recursively calculates nesting depth.
        /// </summary>
        private int CalculateNestingDepthRecursive(SyntaxNode node, int currentDepth)
        {
            var maxDepth = currentDepth;
            
            foreach (var child in node.ChildNodes())
            {
                var newDepth = IsLoopStatement(child) ? currentDepth + 1 : currentDepth;
                var childMaxDepth = CalculateNestingDepthRecursive(child, newDepth);
                maxDepth = Math.Max(maxDepth, childMaxDepth);
            }
            
            return maxDepth;
        }

        /// <summary>
        /// Counts the number of nested loop structures.
        /// </summary>
        private int CountNestedLoops(List<StatementSyntax> loops)
        {
            return loops.Count(loop => 
                loop.DescendantNodes().OfType<StatementSyntax>().Any(IsLoopStatement));
        }

        /// <summary>
        /// Checks if a statement is a loop (for, while, foreach, do-while).
        /// </summary>
        private bool IsLoopStatement(SyntaxNode statement)
        {
            return statement is ForStatementSyntax ||
                   statement is WhileStatementSyntax ||
                   statement is ForEachStatementSyntax ||
                   statement is DoStatementSyntax;
        }

        /// <summary>
        /// Checks if a method contains recursive calls to itself.
        /// </summary>
        private bool ContainsRecursiveCall(MethodDeclarationSyntax method, string methodName)
        {
            var invocations = method.DescendantNodes().OfType<InvocationExpressionSyntax>();
            return invocations.Any(invocation =>
                invocation.Expression is IdentifierNameSyntax identifier &&
                identifier.Identifier.ValueText == methodName);
        }

        /// <summary>
        /// Checks if an object creation is a data structure allocation.
        /// </summary>
        private bool IsDataStructureAllocation(ObjectCreationExpressionSyntax creation)
        {
            var typeName = creation.Type.ToString();
            return typeName.Contains("List") || typeName.Contains("Array") || 
                   typeName.Contains("Dictionary") || typeName.Contains("HashSet") ||
                   typeName.Contains("Queue") || typeName.Contains("Stack");
        }

        /// <summary>
        /// Builds a detailed string describing the analysis results.
        /// </summary>
        private string BuildDetailsString(BigOAnalysisResult result, BigOComplexity threshold, 
                                        bool timePassed, bool spacePassed)
        {
            var details = new List<string>
            {
                $"Time Complexity: {FormatComplexity(result.TimeComplexity)} ({(timePassed ? "PASS" : "FAIL")})",
                $"Space Complexity: {FormatComplexity(result.SpaceComplexity)} ({(spacePassed ? "PASS" : "FAIL")})",
                $"Threshold: {FormatComplexity(threshold)}",
                $"Max Nesting Depth: {result.MaxNestingDepth}",
                $"Total Loops: {result.TotalLoops}",
                $"Nested Loops: {result.NestedLoopCount}",
                $"Has Recursion: {result.HasRecursion}",
                $"Has Data Allocations: {result.HasDataStructureAllocations}"
            };

            return string.Join(", ", details);
        }

        /// <summary>
        /// Formats BigOComplexity enum values to readable strings.
        /// </summary>
        private string FormatComplexity(BigOComplexity complexity)
        {
            return complexity switch
            {
                BigOComplexity.O1 => "O(1)",
                BigOComplexity.OLogN => "O(log n)",
                BigOComplexity.ON => "O(n)",
                BigOComplexity.ONLogN => "O(n log n)",
                BigOComplexity.ON2 => "O(n²)",
                BigOComplexity.ON3 => "O(n³)",
                BigOComplexity.O2N => "O(2^n)",
                BigOComplexity.ONFactorial => "O(n!)",
                _ => complexity.ToString()
            };
        }
    }
}