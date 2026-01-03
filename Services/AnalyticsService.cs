using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    /// <summary>
    /// In-memory analytics service for tracking chatbot performance
    /// Can be extended with database integration later
    /// </summary>
    public class AnalyticsService : IAnalyticsService
    {
        private readonly List<ConversationLog> _conversationLogs = new();
        private readonly ILogger<AnalyticsService> _logger;

        public AnalyticsService(ILogger<AnalyticsService> logger)
        {
            _logger = logger;
        }

        public Task LogConversationAsync(ConversationLog log)
        {
            _conversationLogs.Add(log);
            _logger.LogInformation("Logged conversation: User={UserId}, Intent={Intent}, Sentiment={Sentiment}", 
                log.UserId, log.IntentCategory, log.UserSentiment);
            return Task.CompletedTask;
        }

        public Task<ChatMetrics> GetMetricsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            var filtered = _conversationLogs
                .Where(log => log.Timestamp >= start && log.Timestamp <= end)
                .ToList();

            var metrics = new ChatMetrics
            {
                PeriodStart = start,
                PeriodEnd = end,
                TotalConversations = filtered.Count,
                AverageSatisfactionRating = filtered
                    .Where(l => l.SatisfactionRating.HasValue)
                    .DefaultIfEmpty()
                    .Average(l => l?.SatisfactionRating ?? 0),
                ResolutionRate = filtered.Count > 0 
                    ? (double)filtered.Count(l => l.IsResolved == true) / filtered.Count 
                    : 0,
                AverageResponseTimeMs = filtered.Count > 0
                    ? filtered.Average(l => l.ResponseTimeMs)
                    : 0,
                IntentDistribution = filtered
                    .GroupBy(l => l.IntentCategory)
                    .ToDictionary(g => g.Key, g => g.Count()),
                SentimentDistribution = filtered
                    .GroupBy(l => l.UserSentiment)
                    .ToDictionary(g => g.Key, g => g.Count()),
                TotalUsers = filtered.Select(l => l.UserId).Distinct().Count(),
                ReturnUsers = filtered
                    .GroupBy(l => l.UserId)
                    .Count(g => g.Count() > 1)
            };

            metrics.UserRetentionRate = metrics.TotalUsers > 0
                ? (double)metrics.ReturnUsers / metrics.TotalUsers
                : 0;

            return Task.FromResult(metrics);
        }

        public Task<ChatMetrics> GetMetricsForIntentAsync(string intent, DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            var filtered = _conversationLogs
                .Where(log => log.Timestamp >= start && log.Timestamp <= end && log.IntentCategory == intent)
                .ToList();

            var metrics = new ChatMetrics
            {
                PeriodStart = start,
                PeriodEnd = end,
                TotalConversations = filtered.Count,
                AverageSatisfactionRating = filtered
                    .Where(l => l.SatisfactionRating.HasValue)
                    .DefaultIfEmpty()
                    .Average(l => l?.SatisfactionRating ?? 0),
                ResolutionRate = filtered.Count > 0
                    ? (double)filtered.Count(l => l.IsResolved == true) / filtered.Count
                    : 0,
                AverageResponseTimeMs = filtered.Count > 0
                    ? filtered.Average(l => l.ResponseTimeMs)
                    : 0,
                TotalUsers = filtered.Select(l => l.UserId).Distinct().Count()
            };

            return Task.FromResult(metrics);
        }

        public Task<List<ConversationLog>> GetConversationsAsync(int? limit = null, int? offset = null)
        {
            IEnumerable<ConversationLog> query = _conversationLogs.OrderByDescending(l => l.Timestamp);
            
            if (offset.HasValue)
                query = query.Skip(offset.Value);
            
            if (limit.HasValue)
                query = query.Take(limit.Value);

            return Task.FromResult(query.ToList());
        }

        public Task<List<ConversationLog>> GetConversationsByUserAsync(string userId)
        {
            var result = _conversationLogs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .ToList();

            return Task.FromResult(result);
        }

        public Task<double> CalculateUserSatisfactionAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            var satisfaction = _conversationLogs
                .Where(log => log.Timestamp >= start && log.Timestamp <= end && log.SatisfactionRating.HasValue)
                .DefaultIfEmpty()
                .Average(log => log?.SatisfactionRating ?? 0);

            return Task.FromResult(satisfaction);
        }

        public Task<Dictionary<string, int>> GetIntentDistributionAsync()
        {
            var distribution = _conversationLogs
                .GroupBy(l => l.IntentCategory)
                .ToDictionary(g => g.Key, g => g.Count());

            return Task.FromResult(distribution);
        }

        public Task<Dictionary<string, int>> GetSentimentDistributionAsync()
        {
            var distribution = _conversationLogs
                .GroupBy(l => l.UserSentiment)
                .ToDictionary(g => g.Key, g => g.Count());

            return Task.FromResult(distribution);
        }
    }
}
