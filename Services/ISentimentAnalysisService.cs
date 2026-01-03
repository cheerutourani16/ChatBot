namespace LearningChatbot.Services
{
    /// <summary>
    /// Service for analyzing sentiment of user messages
    /// Objective: Task 3 - Implement NLP capabilities for better understanding
    /// </summary>
    public interface ISentimentAnalysisService
    {
        /// <summary>
        /// Analyze sentiment of a message
        /// </summary>
        /// <param name="message">User message to analyze</param>
        /// <returns>Sentiment: "Positive", "Neutral", or "Negative"</returns>
        Task<string> AnalyzeSentimentAsync(string message);

        /// <summary>
        /// Get confidence score for sentiment analysis
        /// </summary>
        Task<double> GetSentimentConfidenceAsync(string message);
    }
}
