namespace LearningChatbot.Models
{
    /// <summary>
    /// Tracks all user-chatbot interactions for analysis and improvement
    /// Objective: Task 5 - Analyze data collected from user interactions
    /// </summary>
    public class ConversationLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = Guid.NewGuid().ToString();
        public string UserMessage { get; set; } = string.Empty;
        public string ChatbotResponse { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Intent category: Course, Enrollment, Payment, Technical, Other
        /// </summary>
        public string IntentCategory { get; set; } = "Other";
        
        /// <summary>
        /// Response time in milliseconds
        /// </summary>
        public long ResponseTimeMs { get; set; }
        
        /// <summary>
        /// User satisfaction rating (1-5)
        /// </summary>
        public int? SatisfactionRating { get; set; }
        
        /// <summary>
        /// Whether the response resolved the user's issue
        /// </summary>
        public bool? IsResolved { get; set; }
        
        /// <summary>
        /// Sentiment of user message: Positive, Neutral, Negative
        /// </summary>
        public string UserSentiment { get; set; } = "Neutral";
        
        /// <summary>
        /// Session ID to group related conversations
        /// </summary>
        public string SessionId { get; set; } = Guid.NewGuid().ToString();
    }
}
