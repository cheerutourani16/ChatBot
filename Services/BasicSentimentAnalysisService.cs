namespace LearningChatbot.Services
{
    /// <summary>
    /// Basic sentiment analysis using keyword matching
    /// Can be extended with Azure Text Analytics or ML models
    /// </summary>
    public class BasicSentimentAnalysisService : ISentimentAnalysisService
    {
        private readonly ILogger<BasicSentimentAnalysisService> _logger;

        private readonly HashSet<string> _positiveWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "good", "great", "excellent", "wonderful", "amazing", "fantastic", "love", "happy",
            "satisfied", "thank", "thanks", "awesome", "perfect", "best", "helpful", "thanks"
        };

        private readonly HashSet<string> _negativeWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "bad", "terrible", "awful", "horrible", "hate", "angry", "frustrated", "disappointed",
            "issue", "problem", "broken", "not working", "useless", "waste", "poor", "worst"
        };

        public BasicSentimentAnalysisService(ILogger<BasicSentimentAnalysisService> logger)
        {
            _logger = logger;
        }

        public Task<string> AnalyzeSentimentAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Task.FromResult("Neutral");

            var words = message.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            
            var positiveCount = words.Count(w => _positiveWords.Contains(w));
            var negativeCount = words.Count(w => _negativeWords.Contains(w));

            string sentiment;
            if (positiveCount > negativeCount)
                sentiment = "Positive";
            else if (negativeCount > positiveCount)
                sentiment = "Negative";
            else
                sentiment = "Neutral";

            _logger.LogInformation("Sentiment Analysis: Message={Message}, Sentiment={Sentiment}", message, sentiment);
            
            return Task.FromResult(sentiment);
        }

        public Task<double> GetSentimentConfidenceAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Task.FromResult(0.5); // Neutral confidence

            var words = message.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var positiveCount = words.Count(w => _positiveWords.Contains(w));
            var negativeCount = words.Count(w => _negativeWords.Contains(w));
            var totalSentimentWords = positiveCount + negativeCount;

            if (totalSentimentWords == 0)
                return Task.FromResult(0.5); // Neutral confidence

            var confidence = (double)Math.Max(positiveCount, negativeCount) / totalSentimentWords;
            return Task.FromResult(confidence);
        }
    }
}
