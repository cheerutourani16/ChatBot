using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    /// <summary>
    /// Service for analyzing chatbot performance and user satisfaction
    /// Objective: Task 5 - Analyze data collected to measure impact
    /// </summary>
    public interface IAnalyticsService
    {
        Task LogConversationAsync(ConversationLog log);
        Task<ChatMetrics> GetMetricsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<ChatMetrics> GetMetricsForIntentAsync(string intent, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<ConversationLog>> GetConversationsAsync(int? limit = null, int? offset = null);
        Task<List<ConversationLog>> GetConversationsByUserAsync(string userId);
        Task<double> CalculateUserSatisfactionAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<Dictionary<string, int>> GetIntentDistributionAsync();
        Task<Dictionary<string, int>> GetSentimentDistributionAsync();
    }
}
