# System Architecture & Data Flow Diagrams

## High-Level System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                     USER INTERFACE LAYER                        │
│  ┌─────────────────────────────────────────────────────────┐  │
│  │              Web Chat Interface (Razor View)            │  │
│  │              /Chat/Index.cshtml                         │  │
│  └──────────────────────────┬────────────────────────────┘  │
└─────────────────────────────┼──────────────────────────────┬──┘
                              │                              │
                    ┌─────────┘                              └──────────┐
                    │                                                   │
         ┌──────────▼─────────┐                          ┌──────────────▼──────────┐
         │   Chat Controller  │                          │ Analytics Controller   │
         │  /Chat/GetResponse │                          │  /api/analytics/*      │
         └──────────┬─────────┘                          └──────────┬─────────────┘
                    │                                                │
                    │                         ┌──────────────────────┘
                    │                         │
         ┌──────────▼─────────────────────────┼─────────────────────┐
         │          SERVICE LAYER             │                     │
         │  ┌──────────────────────────────────▼──────────────────┐ │
         │  │           Chatbot Service Layer                    │ │
         │  │                                                    │ │
         │  │  ┌─────────────────────────────────────────────┐ │ │
         │  │  │    ChatbotService                           │ │ │
         │  │  │  • Message Processing                       │ │ │
         │  │  │  • Context Management                       │ │ │
         │  │  │  • Response Orchestration                   │ │ │
         │  │  └────┬──────────────┬──────────────┬─────────┘ │ │
         │  │       │              │              │            │ │
         │  └───────┼──────────────┼──────────────┼────────────┘ │
         │          │              │              │               │
         ├──────────┼──────────────┼──────────────┼───────────────┤
         │   NLP Services          │      │                │       │
         │                         │      │                │       │
         │  ┌──────────────────┐  │      │                │       │
         │  │ Intent Detection ├──┘      │                │       │
         │  │ Service          │         │                │       │
         │  └──────────────────┘         │                │       │
         │                               │                │       │
         │  ┌──────────────────┐         │                │       │
         │  │ Sentiment        ├─────────┘                │       │
         │  │ Analysis Service │                          │       │
         │  └──────────────────┘                          │       │
         │                                                │       │
         │  ┌──────────────────────────┐                 │       │
         │  │ OpenAI Service           ├─────────────────┘       │
         │  │ (Azure OpenAI Integration)                        │
         │  └──────────────────────────┘                        │
         │                                                       │
         │  ┌──────────────────────────┐                       │
         │  │ Analytics Service        ◄───────────────────────┤
         │  │ (Data Aggregation)       │                       │
         │  └──────────────────────────┘                       │
         └────────────────────┬─────────────────────────────────┘
                              │
         ┌────────────────────┼────────────────────┐
         │                    │                    │
    ┌────▼──────────┐  ┌─────▼──────────┐  ┌─────▼────────────┐
    │   In-Memory   │  │ Testing        │  │ External APIs   │
    │   Analytics   │  │ Controller     │  │ • Azure OpenAI  │
    │   Database    │  └────────────────┘  └─────────────────┘
    └───────────────┘
```

---

## User Chat Flow

```
┌─────────────┐
│ User Input  │
│  "How do I  │
│   enroll?"  │
└──────┬──────┘
       │
       ▼
┌─────────────────────────────┐
│  Chat Controller            │
│  GetResponse(ChatRequest)   │
└──────┬──────────────────────┘
       │
       ▼
┌─────────────────────────────┐
│  Chatbot Service            │
│  GetResponseAsync()         │
└──────┬──────────────────────┘
       │
       ├─────┬──────────────┬──────────┐
       │     │              │          │
       ▼     ▼              ▼          ▼
    ┌────────────┐  ┌──────────────┐  ┌──────────────┐
    │  Intent    │  │  Sentiment   │  │  Azure       │
    │  Detection │  │  Analysis    │  │  OpenAI      │
    │            │  │              │  │              │
    │ "Enrollment"│ "Neutral"      │  │ Generate     │
    └────────┬───┘  └────────┬─────┘  │ Response    │
             │               │        │              │
             └───┬───────┬───┘        └───────┬──────┘
                 │       │                    │
                 ▼       ▼                    ▼
            ┌──────────────────────────────────────┐
            │  Create ConversationLog              │
            │  • intent: "Enrollment"              │
            │  • sentiment: "Neutral"              │
            │  • response: "To enroll..."          │
            │  • timestamp: now                    │
            │  • responseTime: 1200ms              │
            └────────────┬─────────────────────────┘
                         │
                         ▼
            ┌──────────────────────────────────────┐
            │  Analytics Service                   │
            │  LogConversationAsync()               │
            │  • Store in memory/database          │
            │  • Update metrics                    │
            └────────────┬─────────────────────────┘
                         │
                         ▼
            ┌──────────────────────────────────────┐
            │  Return ChatResponse                 │
            │  {                                   │
            │    "response": "To enroll in a..."   │
            │  }                                   │
            └────────────┬─────────────────────────┘
                         │
                         ▼
            ┌──────────────────────────────────────┐
            │  Display in UI                       │
            │  • Bot response shown                │
            │  • Rating collection ready           │
            │  • Next input prompt                 │
            └──────────────────────────────────────┘
```

---

## Intent Detection Flow

```
Input Message
    │
    ▼
┌───────────────────────────────────┐
│ Tokenize & Normalize              │
│ "How do I enroll in a course?"    │
│ → ["how", "do", "i", "enroll",   │
│     "in", "a", "course"]          │
└────────────┬──────────────────────┘
             │
             ▼
┌───────────────────────────────────┐
│ Match Against Intent Dictionaries │
│                                   │
│ "enroll" matches "Enrollment"     │
│ Keywords matched: 1               │
└────────────┬──────────────────────┘
             │
             ▼
┌───────────────────────────────────┐
│ Score Each Intent Category        │
│                                   │
│ Course:      0 keywords           │
│ Enrollment:  1 keyword ⭐ HIGHEST│
│ Payment:     0 keywords           │
│ Technical:   0 keywords           │
│ Other:       0 keywords           │
└────────────┬──────────────────────┘
             │
             ▼
┌───────────────────────────────────┐
│ Calculate Confidence              │
│                                   │
│ Confidence = 1 / 8 words = 0.125 │
│            = 12.5% confidence     │
└────────────┬──────────────────────┘
             │
             ▼
┌───────────────────────────────────┐
│ Return Result                     │
│                                   │
│ Intent: "Enrollment"              │
│ Confidence: 0.125                 │
└───────────────────────────────────┘
```

---

## Sentiment Analysis Flow

```
Input Message
    │
    ▼
┌────────────────────────────────────┐
│ Extract Words                      │
│ "This is great but slow!"          │
│ → ["this", "is", "great",         │
│     "but", "slow"]                 │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Check Against Keyword Lists        │
│                                    │
│ Positive Keywords Found:           │
│ • "great" ✓                        │
│ Count: 1                           │
│                                    │
│ Negative Keywords Found:           │
│ • "slow" ✓                         │
│ Count: 1                           │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Compare Counts                     │
│                                    │
│ Positive: 1                        │
│ Negative: 1                        │
│ Result: Equal (Neutral)            │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Calculate Confidence               │
│                                    │
│ Confidence = 1/5 = 0.2 = 20%      │
│ (Low confidence due to tie)        │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Return Result                      │
│                                    │
│ Sentiment: "Neutral"               │
│ Confidence: 0.2                    │
└────────────────────────────────────┘
```

---

## Analytics Collection Flow

```
Every User Interaction
    │
    ▼
┌────────────────────────────────────┐
│ ConversationLog Created            │
│ • UserId (session tracking)        │
│ • UserMessage                      │
│ • ChatbotResponse                  │
│ • Timestamp                        │
│ • IntentCategory                   │
│ • ResponseTimeMs                   │
│ • UserSentiment                    │
│ • SessionId                        │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Analytics Service                  │
│ LogConversationAsync()              │
│                                    │
│ Actions:                           │
│ • Add to logs list                 │
│ • Increment counters               │
│ • Update metrics                   │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ In-Memory Analytics Database       │
│                                    │
│ _conversationLogs[]                │
│ • Total records                    │
│ • Indexed by session               │
│ • Indexed by user                  │
│ • Indexed by intent                │
│ • Indexed by sentiment             │
└─────────────┬──────────────────────┘
              │
              ▼
┌────────────────────────────────────┐
│ Analytics Queries Available        │
│                                    │
│ • GetMetricsAsync()                │
│ • GetIntentDistributionAsync()     │
│ • GetSentimentDistributionAsync()  │
│ • CalculateUserSatisfactionAsync() │
│ • GetConversationsByUserAsync()    │
└────────────────────────────────────┘
```

---

## Testing Flow

```
┌──────────────────────┐
│ Manual Test Scenario │
│ (User or Tester)     │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────────────────┐
│ Interact with Chatbot            │
│ • Send test message              │
│ • Receive response               │
│ • Evaluate response              │
└──────────┬───────────────────────┘
           │
           ▼
┌──────────────────────────────────┐
│ Prepare Test Result              │
│ • Test Scenario                  │
│ • Expected Outcome               │
│ • Actual Outcome                 │
│ • Pass/Fail Status               │
│ • Rating (1-5)                   │
│ • Feedback Notes                 │
│ • Improvement Areas              │
└──────────┬───────────────────────┘
           │
           ▼
┌──────────────────────────────────┐
│ POST /api/testing/submit         │
│                                  │
│ Testing Controller               │
│ SubmitTestResult()               │
└──────────┬───────────────────────┘
           │
           ▼
┌──────────────────────────────────┐
│ Store Test Result                │
│ _testResults[] list              │
│ • Timestamp                      │
│ • Tester ID                      │
│ • All test data                  │
└──────────┬───────────────────────┘
           │
           ▼
┌──────────────────────────────────┐
│ Available Test Queries           │
│                                  │
│ • GetTestResults()               │
│ • GetTestSummary()               │
│ • GetImprovementSuggestions()    │
└──────────────────────────────────┘
```

---

## Analytics Query Flow

```
GET /api/analytics/metrics?startDate=X&endDate=Y
    │
    ▼
┌─────────────────────────────────┐
│ Analytics Controller            │
│ GetMetrics(startDate, endDate)  │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│ Analytics Service               │
│ GetMetricsAsync()               │
│                                 │
│ 1. Filter by date range         │
│ 2. Calculate totals             │
│ 3. Calculate averages           │
│ 4. Generate distributions       │
│ 5. Calculate retention          │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│ Query In-Memory Logs            │
│                                 │
│ _conversationLogs               │
│ .Where(log => date in range)    │
│ .GroupBy(...)                   │
│ .Calculate(...)                 │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│ Aggregate Results               │
│                                 │
│ ChatMetrics {                   │
│   totalConversations: 150       │
│   avgSatisfaction: 4.3          │
│   resolutionRate: 0.87          │
│   avgResponseTime: 1450         │
│   ... (all metrics)             │
│ }                               │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│ Return JSON Response            │
│ HTTP 200 - OK                   │
│                                 │
│ {                               │
│   "totalConversations": 150,    │
│   "averageSatisfactionRating":  │
│       4.3,                      │
│   ...                           │
│ }                               │
└─────────────────────────────────┘
```

---

## System Dependencies

```
┌──────────────────────────────────────────────────────────────┐
│                     LearningChatbot Project                  │
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  External Dependencies:                                      │
│  ┌─────────────────────────────────────────────────────┐    │
│  │ Azure OpenAI Service                               │    │
│  │ • GPT-4o Model                                     │    │
│  │ • Endpoint: cognitiveservices.azure.com           │    │
│  │ • Authentication: API Key                          │    │
│  └─────────────────────────────────────────────────────┘    │
│                                                               │
│  NuGet Dependencies:                                         │
│  ┌─────────────────────────────────────────────────────┐    │
│  │ • Azure.AI.OpenAI                                  │    │
│  │ • Microsoft.AspNetCore.Mvc                         │    │
│  │ • Microsoft.Extensions.*                           │    │
│  │ • OpenAI                                           │    │
│  └─────────────────────────────────────────────────────┘    │
│                                                               │
│  Internal Components:                                        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Controllers → Services → Models → Views            │   │
│  └──────────────────────────────────────────────────────┘   │
│                                                               │
└──────────────────────────────────────────────────────────────┘
```

---

## Data Storage Architecture

```
Current State (In-Memory):
┌──────────────────────────────────────┐
│  AnalyticsService                    │
│  ┌──────────────────────────────────┐│
│  │ _conversationLogs: List<ConvLog>││
│  │ • User interactions               ││
│  │ • Indexed by time               ││
│  │ • Indexed by user               ││
│  │ • Indexed by intent             ││
│  │ • Indexed by sentiment          ││
│  └──────────────────────────────────┘│
│                                      │
│  TestingController                   │
│  ┌──────────────────────────────────┐│
│  │ _testResults: List<TestResult>  ││
│  │ • Test records                   ││
│  │ • Indexed by date               ││
│  │ • Indexed by scenario           ││
│  └──────────────────────────────────┘│
└──────────────────────────────────────┘

Future State (With Database):
┌──────────────────────────────────────┐
│  SQL Server / Azure SQL              │
│  ┌──────────────────────────────────┐│
│  │ ConversationLogs Table           ││
│  │ UserTestResults Table            ││
│  │ ChatbotSettings Table            ││
│  │ UserProfiles Table               ││
│  └──────────────────────────────────┘│
│                                      │
│  Entity Framework Core               │
│  ┌──────────────────────────────────┐│
│  │ DbContext                        ││
│  │ • Migration support              ││
│  │ • Relationships                  ││
│  │ • Indexes                        ││
│  └──────────────────────────────────┘│
└──────────────────────────────────────┘
```

---

## Request/Response Cycle

```
┌────────────────────────────────────────────────────────────┐
│                    Complete Request Cycle                  │
└────────────────────────────────────────────────────────────┘

Time: T0
┌────────────────────────────┐
│ Browser sends HTTP Request │
│ POST /Chat/GetResponse     │
│ {"message": "..."}         │
└────────────────┬───────────┘
                 │
T0 → T1: Network latency (~10ms)
                 │
                 ▼
         ┌──────────────────┐
         │ Chat Controller  │
         │ HTTP Handler     │
         └────────┬─────────┘
T1: ~10ms (request receipt)
                 │
                 ▼
         ┌──────────────────────┐
         │ Intent Detection     │
         │ Sentiment Analysis   │
         └────────┬─────────────┘
T2: ~100ms (local processing)
                 │
                 ▼
         ┌──────────────────────┐
         │ Azure OpenAI API     │ ◄─── Network call
         │ Generate Response    │
         └────────┬─────────────┘
T3: ~1200-1500ms (API call + network)
                 │
                 ▼
         ┌──────────────────────┐
         │ Analytics Service    │
         │ Log Conversation     │
         └────────┬─────────────┘
T4: ~50ms (local storage)
                 │
                 ▼
         ┌──────────────────────┐
         │ Return ChatResponse  │
         │ HTTP 200 OK          │
         └────────┬─────────────┘
T4 → T5: Network latency (~10ms)
                 │
                 ▼
         ┌──────────────────────┐
         │ Browser displays     │
         │ Bot response         │
         └──────────────────────┘

Total Time: ~1370-1670ms (target < 2000ms)
```

---

## Scaling Architecture (Future)

```
Current (Single Instance):
┌─────────────────────────┐
│  Load Balancer          │
└────────────┬────────────┘
             │
             ▼
    ┌────────────────────┐
    │ ASP.NET Core App   │
    │ • In-memory state  │
    │ • Max ~100 users   │
    └────────────────────┘

Future (Scaled):
┌─────────────────────────┐
│  Load Balancer          │
└────────────┬────────────┘
     ┌───────┼───────┐
     │       │       │
     ▼       ▼       ▼
  ┌─────┐ ┌─────┐ ┌─────┐
  │App 1│ │App 2│ │App 3│
  └──┬──┘ └──┬──┘ └──┬──┘
     │       │       │
     └───────┼───────┘
             │
             ▼
    ┌────────────────────┐
    │  Redis Cache       │
    │  (Distributed)     │
    └──────────┬─────────┘
               │
               ▼
    ┌────────────────────┐
    │  SQL Server        │
    │  (Persistent)      │
    └────────────────────┘
```

---

**Diagrams Created:** January 3, 2026
