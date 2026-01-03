namespace LearningChatbot.Models
{
    /// <summary>
    /// User testing feedback and results
    /// Objective: Task 4 - Conduct user testing to evaluate chatbot performance
    /// </summary>
    public class UserTestResult
    {
        public int Id { get; set; }
        public string TesterId { get; set; } = Guid.NewGuid().ToString();
        public DateTime TestDate { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Test scenario (e.g., "Course Inquiry", "Payment Issue", "Technical Support")
        /// </summary>
        public string TestScenario { get; set; } = string.Empty;
        
        /// <summary>
        /// Expected outcome of the test
        /// </summary>
        public string ExpectedOutcome { get; set; } = string.Empty;
        
        /// <summary>
        /// Actual outcome received from chatbot
        /// </summary>
        public string ActualOutcome { get; set; } = string.Empty;
        
        /// <summary>
        /// Pass or Fail
        /// </summary>
        public bool TestPassed { get; set; }
        
        /// <summary>
        /// Feedback from tester
        /// </summary>
        public string Feedback { get; set; } = string.Empty;
        
        /// <summary>
        /// Rating from 1-5
        /// </summary>
        public int Rating { get; set; }
        
        public string[] ImprovementAreas { get; set; } = Array.Empty<string>();
    }
}
