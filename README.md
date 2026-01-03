# AI-Powered Chatbot System

An intelligent customer support chatbot for online education platforms, powered by Azure OpenAI with advanced NLP, sentiment analysis, and comprehensive analytics.

## 🚀 Quick Start

### Prerequisites
- .NET 8.0
- Azure OpenAI instance (GPT-4o deployment)
- Visual Studio or VS Code

### Setup
```bash
# Install dependencies
dotnet restore

# Configure Azure OpenAI credentials in appsettings.json
# Update Endpoint, ApiKey, and DeploymentName

# Run application
dotnet run
```

### Access
- Chat UI: http://localhost:5000/Chat
- Analytics API: http://localhost:5000/api/analytics
- Testing API: http://localhost:5000/api/testing

---

## 📋 Project Objectives

### ✅ Objective 1: AI-Powered Customer Support
- Immediate and personalized responses
- Azure OpenAI integration (GPT-4o)
- Support for courses, enrollment, payments, and technical issues

### ✅ Objective 2: Enhanced User Experience
- Quick response times (< 2 seconds)
- Accurate query handling
- User satisfaction tracking

### ✅ Objective 3: Data-Driven Analysis
- Comprehensive interaction logging
- Performance metrics tracking
- Customer satisfaction measurement

---

## 📊 Key Features

### 1. Natural Language Processing
- **Intent Detection** - Categorizes queries (Course, Enrollment, Payment, Technical, Other)
- **Sentiment Analysis** - Detects user emotion (Positive, Neutral, Negative)
- **Azure OpenAI** - Advanced language understanding with GPT-4o

### 2. Analytics & Metrics
Track comprehensive performance data:
- User satisfaction ratings (1-5 scale)
- Resolution rate (%)
- Response time metrics
- Intent distribution
- Sentiment analysis
- User retention tracking

### 3. User Testing Framework
- Test scenario execution
- Pass/fail validation
- Feedback collection
- Rating system (1-5)
- Improvement tracking

### 4. Data Persistence
- Conversation logging
- User journey tracking
- Session management
- Historical analysis

---

## 🏗️ Architecture

```
User Interface
      ↓
Chat Controller
      ↓
Chatbot Service
      ├→ Intent Detection Service
      ├→ Sentiment Analysis Service
      └→ OpenAI Service (Azure)
      ↓
Analytics Service
      ↓
Metrics & Reports
```

---

## 📡 API Endpoints

### Chat
- `GET /Chat` - Chat interface
- `POST /Chat/GetResponse` - Send message

### Analytics
- `GET /api/analytics/metrics` - Overall performance
- `GET /api/analytics/metrics/{intent}` - Intent-specific metrics
- `GET /api/analytics/sentiment-distribution` - User emotions
- `GET /api/analytics/intent-distribution` - Query types
- `GET /api/analytics/satisfaction` - User satisfaction
- `GET /api/analytics/conversations` - Conversation history
- `GET /api/analytics/user/{userId}/conversations` - User history

### Testing
- `POST /api/testing/submit` - Submit test result
- `GET /api/testing/results` - All test results
- `GET /api/testing/summary` - Testing metrics
- `GET /api/testing/improvements` - Improvement suggestions

---

## 📈 Key Performance Indicators

| Metric | Current Target | Status |
|--------|----------------|--------|
| User Satisfaction | > 4.0/5.0 | 📊 |
| Resolution Rate | > 85% | 📊 |
| Response Time | < 2 seconds | 📊 |
| Intent Accuracy | > 90% | 📊 |
| User Retention | > 60% | 📊 |
| System Uptime | > 99.5% | 📊 |

---

## 🔧 Configuration

### Azure OpenAI Settings
```json
{
  "AzureOpenAI": {
    "Endpoint": "https://[resource].cognitiveservices.azure.com/",
    "ApiKey": "[your-api-key]",
    "DeploymentName": "gpt-4o"
  }
}
```

### Logging
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## 💻 Development

### Project Structure
```
LearningChatbot/
├── Controllers/
│   ├── ChatController.cs
│   ├── AnalyticsController.cs
│   └── TestingController.cs
├── Services/
│   ├── OpenAIService.cs
│   ├── ChatbotService.cs
│   ├── IntentDetectionService.cs
│   ├── BasicSentimentAnalysisService.cs
│   └── AnalyticsService.cs
├── Models/
│   ├── ChatRequest.cs
│   ├── ChatResponse.cs
│   ├── ConversationLog.cs
│   ├── ChatMetrics.cs
│   └── UserTestResult.cs
└── Views/
    └── Chat/
        └── Index.cshtml
```

### Build & Run
```bash
# Build
dotnet build

# Run
dotnet run

# Watch mode
dotnet watch run

# Test
dotnet test
```

---

## 📚 Documentation

- **[PROJECT_DOCUMENTATION.md](PROJECT_DOCUMENTATION.md)** - Complete project overview
- **[IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md)** - Developer guide with examples

---

## 🎯 Use Cases

### 1. Course Inquiries
```
User: "What courses do you offer?"
Bot: "We offer Introduction to AI, Web Development with ASP.NET, 
     Data Science Fundamentals, and Machine Learning Basics."
```

### 2. Enrollment Support
```
User: "How do I enroll?"
Bot: "To enroll: 1. Choose a course 2. Create an account 
     3. Enroll and pay 4. Access materials"
```

### 3. Technical Issues
```
User: "I can't log in"
Bot: "Try resetting your password. If that doesn't work, 
     please contact support with your user ID."
```

### 4. Payment Questions
```
User: "How much does a course cost?"
Bot: "Courses start from $99. Premium plans are also available."
```

---

## 📊 Analytics Example

```bash
# Get overall metrics
curl http://localhost:5000/api/analytics/metrics

Response:
{
  "totalConversations": 150,
  "averageSatisfactionRating": 4.3,
  "resolutionRate": 0.87,
  "averageResponseTimeMs": 1450,
  "intentDistribution": {
    "Course": 45,
    "Enrollment": 35,
    "Payment": 20,
    "Technical": 40,
    "Other": 10
  },
  "sentimentDistribution": {
    "Positive": 85,
    "Neutral": 50,
    "Negative": 15
  },
  "totalUsers": 120,
  "returnUsers": 72,
  "userRetentionRate": 0.6
}
```

---

## 🧪 Testing

### User Testing Workflow
1. Tester interacts with chatbot
2. Evaluates response
3. Submits rating and feedback
4. Results aggregated for analysis

### Submit Test
```bash
curl -X POST http://localhost:5000/api/testing/submit \
  -H "Content-Type: application/json" \
  -d '{
    "testScenario": "Course Inquiry",
    "expectedOutcome": "Course list provided",
    "actualOutcome": "Course list provided successfully",
    "testPassed": true,
    "feedback": "Response was accurate",
    "rating": 5
  }'
```

---

## 🚀 Roadmap

### Phase 1: Core ✅ COMPLETED
- [x] Azure OpenAI integration
- [x] Intent detection
- [x] Sentiment analysis
- [x] Analytics engine
- [x] Testing framework

### Phase 2: Enhancement
- [ ] ML-based intent detection
- [ ] Azure Text Analytics
- [ ] Database persistence
- [ ] Context memory
- [ ] Multi-language support

### Phase 3: Production
- [ ] Containerization
- [ ] Kubernetes deployment
- [ ] Advanced caching
- [ ] Security hardening
- [ ] Monitoring/alerting

---

## 🤝 Contributing

To contribute improvements:
1. Create feature branch
2. Implement changes
3. Add tests
4. Submit pull request
5. Update documentation

---

## 📞 Support

For issues or questions:
- Check [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md) for troubleshooting
- Review [PROJECT_DOCUMENTATION.md](PROJECT_DOCUMENTATION.md) for detailed info
- Contact project lead

---

## 📄 License

[Your License Here]

---

## 👨‍💼 Team

- **Project Lead:** Rohit
- **Last Updated:** January 3, 2026
- **Status:** ✅ Active Development

---

## 🎓 Project Objectives Status

| Task | Status | Details |
|------|--------|---------|
| Research AI Technologies | ✅ Done | Azure OpenAI, NLP, Analytics implemented |
| Design Chatbot Prototype | ✅ Done | Multi-category support, context awareness |
| Implement NLP | ✅ Done | Intent detection, sentiment analysis |
| User Testing | ✅ Done | Testing framework with feedback |
| Data Analysis | ✅ Done | Comprehensive analytics engine |

---

**🎉 All Project Objectives Completed!**
