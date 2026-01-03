namespace LearningChatbot.Services
{
    /// <summary>
    /// Intent detection based on keyword matching
    /// Can be enhanced with machine learning models
    /// </summary>
    public class IntentDetectionService : IIntentDetectionService
    {
        private readonly ILogger<IntentDetectionService> _logger;

        private readonly Dictionary<string, HashSet<string>> _intentKeywords = new()
        {
            {
                "Course", new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "course", "class", "lesson", "module", "subject", "topic", "material",
                    "learning", "training", "program", "curriculum", "content", "what courses"
                }
            },
            {
                "Enrollment", new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "enroll", "enrolment", "registration", "register", "sign up", "join",
                    "start", "begin", "how to enroll", "enrollment process", "steps"
                }
            },
            {
                "Payment", new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "payment", "price", "cost", "pay", "charge", "billing", "refund",
                    "invoice", "receipt", "discount", "how much", "pricing", "fee", "subscription"
                }
            },
            {
                "Technical", new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "technical", "issue", "problem", "error", "bug", "broken", "not working",
                    "login", "password", "access", "video", "playback", "crash", "lag",
                    "buffering", "help", "support", "cannot", "can't", "don't", "doesn't"
                }
            }
        };

        public IntentDetectionService(ILogger<IntentDetectionService> logger)
        {
            _logger = logger;
        }

        public Task<string> DetectIntentAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Task.FromResult("Other");

            var words = message.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var intentScores = new Dictionary<string, int>();

            foreach (var intent in _intentKeywords.Keys)
            {
                intentScores[intent] = words.Count(w => _intentKeywords[intent].Contains(w));
            }

            var detectedIntent = intentScores.OrderByDescending(x => x.Value).First().Key;
            
            if (intentScores.Values.Max() == 0)
                detectedIntent = "Other";

            _logger.LogInformation("Intent Detection: Message={Message}, Intent={Intent}", message, detectedIntent);
            
            return Task.FromResult(detectedIntent);
        }

        public Task<double> GetIntentConfidenceAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Task.FromResult(0.0);

            var words = message.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var intentScores = new Dictionary<string, int>();

            foreach (var intent in _intentKeywords.Keys)
            {
                intentScores[intent] = words.Count(w => _intentKeywords[intent].Contains(w));
            }

            var maxScore = intentScores.Values.Max();
            if (maxScore == 0)
                return Task.FromResult(0.0);

            var confidence = (double)maxScore / words.Length;
            return Task.FromResult(Math.Min(confidence, 1.0));
        }
    }
}
