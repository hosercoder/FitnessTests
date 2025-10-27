using FitnessTests.CodeAnalysis;

namespace FitnessTests.Library.Models
{
    /// <summary>
    /// Represents the analysis result for Big O complexity including time and space complexity.
    /// </summary>
    public class BigOAnalysisResult
    {
        /// <summary>
        /// Gets or sets the detected time complexity.
        /// </summary>
        public BigOComplexity TimeComplexity { get; set; }

        /// <summary>
        /// Gets or sets the detected space complexity.
        /// </summary>
        public BigOComplexity SpaceComplexity { get; set; }

        /// <summary>
        /// Gets or sets the maximum nesting depth of loops found.
        /// </summary>
        public int MaxNestingDepth { get; set; }

        /// <summary>
        /// Gets or sets the total number of loops found.
        /// </summary>
        public int TotalLoops { get; set; }

        /// <summary>
        /// Gets or sets the number of nested loop structures found.
        /// </summary>
        public int NestedLoopCount { get; set; }

        /// <summary>
        /// Gets or sets whether recursive patterns were detected.
        /// </summary>
        public bool HasRecursion { get; set; }

        /// <summary>
        /// Gets or sets whether data structure allocations were detected.
        /// </summary>
        public bool HasDataStructureAllocations { get; set; }
    }
}