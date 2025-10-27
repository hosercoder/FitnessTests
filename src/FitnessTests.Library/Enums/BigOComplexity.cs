namespace FitnessTests.CodeAnalysis
{
    /// <summary>
    /// Represents common Big O complexity notations for time and space complexity analysis.
    /// </summary>
    public enum BigOComplexity
    {
        /// <summary>
        /// Constant time/space - O(1)
        /// </summary>
        O1 = 1,

        /// <summary>
        /// Logarithmic time/space - O(log n)
        /// </summary>
        OLogN = 2,

        /// <summary>
        /// Linear time/space - O(n)
        /// </summary>
        ON = 3,

        /// <summary>
        /// Linearithmic time/space - O(n log n)
        /// </summary>
        ONLogN = 4,

        /// <summary>
        /// Quadratic time/space - O(n²)
        /// </summary>
        ON2 = 5,

        /// <summary>
        /// Cubic time/space - O(n³)
        /// </summary>
        ON3 = 6,

        /// <summary>
        /// Exponential time/space - O(2^n)
        /// </summary>
        O2N = 7,

        /// <summary>
        /// Factorial time/space - O(n!)
        /// </summary>
        ONFactorial = 8
    }
}