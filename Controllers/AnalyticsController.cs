using Microsoft.AspNetCore.Mvc;
using LearningChatbot.Models;
using LearningChatbot.Services;

namespace LearningChatbot.Controllers
{
    /// <summary>
    /// Analytics controller for measuring chatbot performance and effectiveness
    /// Objective: Task 5 - Analyze data to measure impact on customer satisfaction
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IAnalyticsService analyticsService, ILogger<AnalyticsController> logger)
        {
            _analyticsService = analyticsService;
            _logger = logger;
        }

        /// <summary>
        /// Get overall chatbot metrics for a date range
        /// </summary>
        [HttpGet("metrics")]
        public async Task<ActionResult<ChatMetrics>> GetMetrics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var metrics = await _analyticsService.GetMetricsAsync(startDate, endDate);
                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving metrics");
                return StatusCode(500, "Error retrieving metrics");
            }
        }

        /// <summary>
        /// Get metrics for a specific intent category
        /// </summary>
        [HttpGet("metrics/{intent}")]
        public async Task<ActionResult<ChatMetrics>> GetMetricsForIntent(string intent, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var metrics = await _analyticsService.GetMetricsForIntentAsync(intent, startDate, endDate);
                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving metrics for intent: {Intent}", intent);
                return StatusCode(500, "Error retrieving metrics");
            }
        }

        /// <summary>
        /// Get average user satisfaction rating
        /// </summary>
        [HttpGet("satisfaction")]
        public async Task<ActionResult<double>> GetUserSatisfaction([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var satisfaction = await _analyticsService.CalculateUserSatisfactionAsync(startDate, endDate);
                return Ok(new { averageSatisfaction = satisfaction });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating satisfaction");
                return StatusCode(500, "Error calculating satisfaction");
            }
        }

        /// <summary>
        /// Get distribution of user intents
        /// </summary>
        [HttpGet("intent-distribution")]
        public async Task<ActionResult<Dictionary<string, int>>> GetIntentDistribution()
        {
            try
            {
                var distribution = await _analyticsService.GetIntentDistributionAsync();
                return Ok(distribution);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving intent distribution");
                return StatusCode(500, "Error retrieving intent distribution");
            }
        }

        /// <summary>
        /// Get distribution of user sentiments
        /// </summary>
        [HttpGet("sentiment-distribution")]
        public async Task<ActionResult<Dictionary<string, int>>> GetSentimentDistribution()
        {
            try
            {
                var distribution = await _analyticsService.GetSentimentDistributionAsync();
                return Ok(distribution);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sentiment distribution");
                return StatusCode(500, "Error retrieving sentiment distribution");
            }
        }

        /// <summary>
        /// Get recent conversations
        /// </summary>
        [HttpGet("conversations")]
        public async Task<ActionResult<List<ConversationLog>>> GetConversations([FromQuery] int? limit = 50, [FromQuery] int? offset = 0)
        {
            try
            {
                var conversations = await _analyticsService.GetConversationsAsync(limit, offset);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving conversations");
                return StatusCode(500, "Error retrieving conversations");
            }
        }

        /// <summary>
        /// Get conversation history for a specific user
        /// </summary>
        [HttpGet("user/{userId}/conversations")]
        public async Task<ActionResult<List<ConversationLog>>> GetUserConversations(string userId)
        {
            try
            {
                var conversations = await _analyticsService.GetConversationsByUserAsync(userId);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user conversations");
                return StatusCode(500, "Error retrieving user conversations");
            }
        }
    }
}
