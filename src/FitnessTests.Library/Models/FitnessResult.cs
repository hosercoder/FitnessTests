namespace FitnessTests.Library.Models
{
    /// <summary>
    /// Represents the result of a fitness test execution.
    /// </summary>
    public class FitnessResult
    {
        /// <summary>
        /// Gets or sets the name of the fitness test.
        /// </summary>
        public string TestName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether the code passed the fitness test.
        /// </summary>
        public bool Passed { get; set; }

        /// <summary>
        /// Gets or sets additional details about the test results.
        /// </summary>
        public string Details { get; set; } = string.Empty;
    }
}