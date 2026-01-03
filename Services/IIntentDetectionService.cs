namespace LearningChatbot.Services
{
    /// <summary>
    /// Service for detecting user intent from messages
    /// Objective: Task 2 & 3 - Understand user queries about courses, enrollment, payments, and technical issues
    /// </summary>
    public interface IIntentDetectionService
    {
        /// <summary>
        /// Detect the intent category from user message
        /// </summary>
        /// <param name="message">User message</param>
        /// <returns>Intent category: "Course", "Enrollment", "Payment", "Technical", or "Other"</returns>
        Task<string> DetectIntentAsync(string message);

        /// <summary>
        /// Get confidence score for intent detection
        /// </summary>
        Task<double> GetIntentConfidenceAsync(string message);
    }
}
