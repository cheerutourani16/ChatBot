namespace LearningChatbot.Models
{
    /// <summary>
    /// Aggregated metrics for chatbot performance analysis
    /// Objective: Task 3 & 5 - Measure impact on customer satisfaction and business outcomes
    /// </summary>
    public class ChatMetrics
    {
        public int TotalConversations { get; set; }
        public double AverageSatisfactionRating { get; set; }
        public double ResolutionRate { get; set; }
        public double AverageResponseTimeMs { get; set; }
        public Dictionary<string, int> IntentDistribution { get; set; } = new();
        public Dictionary<string, int> SentimentDistribution { get; set; } = new();
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public int TotalUsers { get; set; }
        public int ReturnUsers { get; set; }
        public double UserRetentionRate { get; set; }
    }
}
