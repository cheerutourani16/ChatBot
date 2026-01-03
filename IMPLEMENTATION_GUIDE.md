# Implementation Guide - AI Chatbot Project

## Quick Start

### 1. Project Setup

```bash
# Navigate to project directory
cd LearningChatbot

# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run application
dotnet run
```

### 2. Configuration

Edit `appsettings.json`:
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://[your-resource].cognitiveservices.azure.com/",
    "ApiKey": "[your-api-key]",
    "DeploymentName": "gpt-4o"
  }
}
```

### 3. Access the Application

- **Chat UI**: http://localhost:5000/Chat
- **API Docs**: Swagger (if enabled)

---

## Project Structure Explanation

### Controllers

#### ChatController
**Purpose:** Handle user chat interactions
```csharp
- GET /Chat → Returns chat UI
- POST /Chat/GetResponse → Process user message
```

#### AnalyticsController
**Purpose:** Provide analytics and metrics
```csharp
- GET /api/analytics/metrics → Overall performance
- GET /api/analytics/sentiment-distribution → User sentiment
- GET /api/analytics/intent-distribution → Query types
```

#### TestingController
**Purpose:** User testing and feedback
```csharp
- POST /api/testing/submit → Log test result
- GET /api/testing/summary → Testing metrics
- GET /api/testing/improvements → Improvement suggestions
```

### Services

#### IChatbotService
**Responsibility:** Core chatbot logic
```
Detects intent → Routes to AI → Returns response
```

#### IOpenAIService
**Responsibility:** Azure OpenAI API integration
```
Sends prompt → Receives response → Error handling
```

#### IIntentDetectionService
**Responsibility:** Categorize user queries
```
Input: "How do I enroll?"
Output: "Enrollment" (category) + confidence score
```

#### ISentimentAnalysisService
**Responsibility:** Detect user emotion
```
Input: "This is frustrating!"
Output: "Negative" + confidence score
```

#### IAnalyticsService
**Responsibility:** Track and analyze interactions
```
- Log conversations
- Calculate metrics
- Generate reports
- Track satisfaction
```

### Models

#### ConversationLog
Stores every user interaction:
- Message content
- Bot response
- Intent category
- Sentiment
- Response time
- Satisfaction rating
- Resolution status

#### ChatMetrics
Aggregated performance data:
- Total conversations
- Average satisfaction
- Resolution rate
- Response times
- Intent distribution
- Sentiment distribution

#### UserTestResult
User testing feedback:
- Test scenario
- Pass/fail status
- Tester rating
- Improvement areas

---

## How to Use the Analytics

### 1. Get Overall Performance
```bash
curl http://localhost:5000/api/analytics/metrics
```

Response includes:
- Total conversations
- Average satisfaction (1-5)
- Resolution rate (%)
- Average response time (ms)
- User retention metrics

### 2. Track Specific Intent Performance
```bash
curl http://localhost:5000/api/analytics/metrics/Technical
```

### 3. Monitor User Sentiment
```bash
curl http://localhost:5000/api/analytics/sentiment-distribution
```

### 4. View Conversation History
```bash
curl http://localhost:5000/api/analytics/conversations?limit=50&offset=0
```

### 5. Get User Journey
```bash
curl http://localhost:5000/api/analytics/user/{userId}/conversations
```

---

## How to Run User Testing

### 1. Execute Test Scenario
- User interacts with chatbot
- Tester evaluates response
- Complete test form

### 2. Submit Test Result
```bash
curl -X POST http://localhost:5000/api/testing/submit \
  -H "Content-Type: application/json" \
  -d '{
    "testScenario": "Course Inquiry",
    "expectedOutcome": "Course list provided",
    "actualOutcome": "Course list provided successfully",
    "testPassed": true,
    "feedback": "Response was accurate and helpful",
    "rating": 5,
    "improvementAreas": []
  }'
```

### 3. View Testing Summary
```bash
curl http://localhost:5000/api/testing/summary
```

### 4. Get Improvement Suggestions
```bash
curl http://localhost:5000/api/testing/improvements
```

---

## Extending the System

### Adding New Intent Category

1. **Update IntentDetectionService**
```csharp
// Add to _intentKeywords in IntentDetectionService.cs
{
    "Scholarship", new HashSet<string>
    {
        "scholarship", "financial aid", "grant", "bursary", "funding"
    }
}
```

2. **Test Detection**
```csharp
var service = new IntentDetectionService(logger);
var intent = await service.DetectIntentAsync("How do I apply for a scholarship?");
// Returns: "Scholarship"
```

### Improving Sentiment Analysis

**Option 1: Extend Keyword Dictionary**
```csharp
// Add more words to BasicSentimentAnalysisService
_positiveWords.Add("superb");
_positiveWords.Add("incredible");
_negativeWords.Add("terrible");
_negativeWords.Add("awful");
```

**Option 2: Integrate Azure Text Analytics**
```csharp
// Create new service: AzureTextAnalyticsSentimentService
public class AzureTextAnalyticsSentimentService : ISentimentAnalysisService
{
    // Implement using Azure.AI.TextAnalytics
}
```

### Adding Database Persistence

1. **Create DbContext**
```csharp
public class ChatbotDbContext : DbContext
{
    public DbSet<ConversationLog> ConversationLogs { get; set; }
    public DbSet<UserTestResult> TestResults { get; set; }
}
```

2. **Update AnalyticsService**
```csharp
public class AnalyticsService : IAnalyticsService
{
    private readonly ChatbotDbContext _dbContext;
    
    public async Task LogConversationAsync(ConversationLog log)
    {
        _dbContext.ConversationLogs.Add(log);
        await _dbContext.SaveChangesAsync();
    }
}
```

### Implementing Conversation Memory

```csharp
public class ConversationMemoryService
{
    private Dictionary<string, List<ChatMessage>> _sessionMemory = new();
    
    public void AddToMemory(string sessionId, ChatMessage message)
    {
        if (!_sessionMemory.ContainsKey(sessionId))
            _sessionMemory[sessionId] = new();
        _sessionMemory[sessionId].Add(message);
    }
    
    public List<ChatMessage> GetMemory(string sessionId)
    {
        return _sessionMemory.GetValueOrDefault(sessionId) ?? new();
    }
}
```

---

## Best Practices

### 1. Error Handling
- Always wrap OpenAI calls in try-catch
- Log errors with context
- Return user-friendly error messages

### 2. Performance
- Cache frequent queries (intent/sentiment for common phrases)
- Implement response timeout (5s max)
- Use async/await throughout

### 3. Security
- Validate all user inputs
- Sanitize messages before logging
- Don't log sensitive information (PII)
- Secure API keys in user secrets

### 4. Analytics
- Log every interaction
- Include timing information
- Track both success and failure cases
- Aggregate metrics regularly

### 5. Testing
- Unit test intent detection
- Unit test sentiment analysis
- Integration test with Azure OpenAI
- User acceptance testing before production

---

## Monitoring & Debugging

### Enable Detailed Logging
```csharp
// In Program.cs
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Services.Configure<LoggerFilterOptions>(options =>
    options.MinLevel = LogLevel.Information);
```

### Common Issues & Solutions

**Issue: Intent always detected as "Other"**
- Check keyword dictionary matches user input
- Use `.ToLower()` on messages
- Increase keyword variety

**Issue: Sentiment detection inaccurate**
- Extend keyword lists
- Consider tone (sarcasm not detected)
- Use ML model for better accuracy

**Issue: Azure OpenAI API timeout**
- Check network connectivity
- Verify API key and endpoint
- Increase timeout threshold
- Implement retry logic

**Issue: Analytics showing null metrics**
- Ensure ConversationLogs are being created
- Check date range parameters
- Verify satisfaction ratings are being set

---

## Performance Optimization

### Caching Strategy
```csharp
private static Dictionary<string, (string intent, DateTime time)> _intentCache = new();
private const int CacheExpirationMinutes = 5;

public async Task<string> DetectIntentAsync(string message)
{
    if (_intentCache.TryGetValue(message, out var cached) && 
        DateTime.Now - cached.time < TimeSpan.FromMinutes(CacheExpirationMinutes))
        return cached.intent;
    
    var intent = // ... detection logic
    _intentCache[message] = (intent, DateTime.Now);
    return intent;
}
```

### Response Time Optimization
- Use connection pooling for Azure OpenAI
- Implement response streaming
- Cache system prompts
- Parallelize I/O operations

---

## Deployment Checklist

- [ ] API keys stored in Azure Key Vault
- [ ] Logging configured for production
- [ ] Database migrations completed
- [ ] SSL/TLS certificates configured
- [ ] Rate limiting implemented
- [ ] CORS policies configured
- [ ] Health check endpoints added
- [ ] Monitoring and alerting set up
- [ ] Backup and disaster recovery planned
- [ ] Load testing completed
- [ ] Security scan passed
- [ ] Documentation updated

---

## Testing Examples

### Manual Test - Course Inquiry
```
Input: "What courses do you offer?"
Expected: List of available courses
Intent Detected: "Course"
Sentiment: "Neutral"
```

### Manual Test - Enrollment Support
```
Input: "I'm having trouble enrolling. This is frustrating!"
Expected: Step-by-step enrollment guidance
Intent Detected: "Enrollment"
Sentiment: "Negative"
```

### Manual Test - Technical Issue
```
Input: "The video won't play. Can you help?"
Expected: Troubleshooting steps
Intent Detected: "Technical"
Sentiment: "Neutral"
```

---

## Useful Commands

```bash
# Build
dotnet build

# Run
dotnet run

# Test
dotnet test

# Watch mode (auto-rebuild)
dotnet watch run

# Check for security vulnerabilities
dotnet list package --vulnerable

# View detailed project info
dotnet project-graph

# Clean build artifacts
dotnet clean
```

---

## Next Steps

1. **Complete database integration** for production data persistence
2. **Implement ML model** for improved intent detection
3. **Add Azure Text Analytics** for sophisticated sentiment analysis
4. **Create admin dashboard** for real-time metrics visualization
5. **Implement user feedback system** for continuous improvement
6. **Add conversation context** for multi-turn memory
7. **Deploy to Azure** App Service or Container Instances
8. **Set up monitoring** with Application Insights

---

**Last Updated:** January 3, 2026
