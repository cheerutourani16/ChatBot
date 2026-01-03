# API Quick Reference Guide

## Base URL
```
http://localhost:5000
```

---

## Chat Endpoints

### 1. Get Chat Interface
```
GET /Chat

Description: Returns the chat UI page
Response: HTML page with chat interface
```

### 2. Send Message to Chatbot
```
POST /Chat/GetResponse
Content-Type: application/json

Request Body:
{
  "message": "How do I enroll in a course?"
}

Response:
{
  "response": "To enroll in a course..."
}

HTTP Status:
- 200: Success
- 400: Invalid message
- 500: Server error
```

---

## Analytics Endpoints

### 1. Get Overall Metrics
```
GET /api/analytics/metrics?startDate=2026-01-01&endDate=2026-01-31

Query Parameters:
- startDate (optional): YYYY-MM-DD format
- endDate (optional): YYYY-MM-DD format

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
  "periodStart": "2026-01-01T00:00:00Z",
  "periodEnd": "2026-01-31T23:59:59Z",
  "totalUsers": 120,
  "returnUsers": 72,
  "userRetentionRate": 0.6
}

HTTP Status:
- 200: Success
- 500: Server error
```

### 2. Get Intent-Specific Metrics
```
GET /api/analytics/metrics/{intent}?startDate=2026-01-01&endDate=2026-01-31

Path Parameters:
- intent: "Course" | "Enrollment" | "Payment" | "Technical" | "Other"

Query Parameters:
- startDate (optional): YYYY-MM-DD format
- endDate (optional): YYYY-MM-DD format

Response: ChatMetrics object for specific intent

Example:
GET /api/analytics/metrics/Technical?startDate=2026-01-01
```

### 3. Get User Satisfaction Score
```
GET /api/analytics/satisfaction?startDate=2026-01-01&endDate=2026-01-31

Query Parameters:
- startDate (optional): YYYY-MM-DD format
- endDate (optional): YYYY-MM-DD format

Response:
{
  "averageSatisfaction": 4.3
}

HTTP Status:
- 200: Success
- 500: Server error
```

### 4. Get Intent Distribution
```
GET /api/analytics/intent-distribution

Description: Get breakdown of query types across all time

Response:
{
  "Course": 150,
  "Enrollment": 120,
  "Payment": 80,
  "Technical": 110,
  "Other": 40
}

HTTP Status:
- 200: Success
- 500: Server error
```

### 5. Get Sentiment Distribution
```
GET /api/analytics/sentiment-distribution

Description: Get breakdown of user emotions across all time

Response:
{
  "Positive": 300,
  "Neutral": 250,
  "Negative": 50
}

HTTP Status:
- 200: Success
- 500: Server error
```

### 6. Get Conversation History
```
GET /api/analytics/conversations?limit=50&offset=0

Query Parameters:
- limit (optional): Number of results (default: 50)
- offset (optional): Number to skip (default: 0)

Response: Array of ConversationLog objects
[
  {
    "id": 1,
    "userId": "user-123",
    "userMessage": "How do I enroll?",
    "chatbotResponse": "To enroll...",
    "timestamp": "2026-01-03T10:30:00Z",
    "intentCategory": "Enrollment",
    "responseTimeMs": 1200,
    "satisfactionRating": 5,
    "isResolved": true,
    "userSentiment": "Positive",
    "sessionId": "session-456"
  },
  ...
]

HTTP Status:
- 200: Success
- 500: Server error
```

### 7. Get User-Specific Conversations
```
GET /api/analytics/user/{userId}/conversations

Path Parameters:
- userId: User identifier

Response: Array of ConversationLog objects for specific user

HTTP Status:
- 200: Success
- 500: Server error
```

---

## Testing Endpoints

### 1. Submit Test Result
```
POST /api/testing/submit
Content-Type: application/json

Request Body:
{
  "testScenario": "Course Inquiry",
  "expectedOutcome": "List of courses with details",
  "actualOutcome": "Received comprehensive course listing",
  "testPassed": true,
  "feedback": "Response was accurate and helpful",
  "rating": 5,
  "improvementAreas": ["Could include course duration"]
}

Response:
{
  "message": "Test result recorded successfully",
  "id": 1
}

HTTP Status:
- 200: Success
- 400: Invalid data
- 500: Server error

Required Fields:
- testScenario: string
- expectedOutcome: string
- actualOutcome: string
- testPassed: boolean
- rating: integer (1-5)

Optional Fields:
- feedback: string
- improvementAreas: array of strings
- testerId: string (auto-generated if not provided)
```

### 2. Get All Test Results
```
GET /api/testing/results

Description: Retrieve all submitted test results (most recent first)

Response: Array of UserTestResult objects
[
  {
    "id": 1,
    "testerId": "tester-123",
    "testDate": "2026-01-03T10:30:00Z",
    "testScenario": "Course Inquiry",
    "expectedOutcome": "Course list provided",
    "actualOutcome": "Course list provided successfully",
    "testPassed": true,
    "feedback": "Response was accurate",
    "rating": 5,
    "improvementAreas": []
  },
  ...
]

HTTP Status:
- 200: Success
```

### 3. Get Testing Summary
```
GET /api/testing/summary

Description: Get aggregated testing metrics and statistics

Response:
{
  "totalTests": 45,
  "passedTests": 42,
  "failedTests": 3,
  "passRate": 0.933,
  "averageRating": 4.5,
  "scenarioBreakdown": [
    {
      "scenario": "Course Inquiry",
      "count": 20,
      "passed": 19,
      "passRate": 0.95,
      "averageRating": 4.6
    },
    {
      "scenario": "Enrollment Process",
      "count": 15,
      "passed": 14,
      "passRate": 0.933,
      "averageRating": 4.4
    },
    ...
  ]
}

HTTP Status:
- 200: Success
- 200 (with message): No tests yet
```

### 4. Get Improvement Suggestions
```
GET /api/testing/improvements

Description: Get frequency-ranked improvement areas from all test feedback

Response: Array of improvement areas ordered by frequency
[
  {
    "area": "Response time improvement",
    "frequency": 8
  },
  {
    "area": "More detailed explanations",
    "frequency": 6
  },
  {
    "area": "Better handling of edge cases",
    "frequency": 4
  },
  ...
]

HTTP Status:
- 200: Success
```

---

## Common Usage Scenarios

### Scenario 1: Monitor Daily Performance
```bash
# Get today's metrics
curl "http://localhost:5000/api/analytics/metrics?startDate=2026-01-03&endDate=2026-01-03"

# Get today's sentiment
curl "http://localhost:5000/api/analytics/sentiment-distribution"

# Get today's satisfaction
curl "http://localhost:5000/api/analytics/satisfaction?startDate=2026-01-03"
```

### Scenario 2: Analyze Technical Support Performance
```bash
# Get technical support metrics
curl "http://localhost:5000/api/analytics/metrics/Technical"

# Get recent technical support conversations
curl "http://localhost:5000/api/analytics/conversations?limit=20"
```

### Scenario 3: Run User Testing
```bash
# 1. User interacts with chatbot
curl -X POST "http://localhost:5000/Chat/GetResponse" \
  -H "Content-Type: application/json" \
  -d '{"message": "How much does a course cost?"}'

# 2. Submit test result
curl -X POST "http://localhost:5000/api/testing/submit" \
  -H "Content-Type: application/json" \
  -d '{
    "testScenario": "Payment Inquiry",
    "expectedOutcome": "Pricing information provided",
    "actualOutcome": "Got pricing details",
    "testPassed": true,
    "rating": 5
  }'

# 3. View testing summary
curl "http://localhost:5000/api/testing/summary"
```

### Scenario 4: Get User-Specific Data
```bash
# Get conversations for user
curl "http://localhost:5000/api/analytics/user/user-123/conversations"
```

---

## Error Responses

### 400 - Bad Request
```json
{
  "error": "Message is required."
}
```

### 500 - Server Error
```json
{
  "error": "Error retrieving metrics"
}
```

---

## Data Models Reference

### ConversationLog
```json
{
  "id": 1,
  "userId": "user-123",
  "userMessage": "string",
  "chatbotResponse": "string",
  "timestamp": "2026-01-03T10:30:00Z",
  "intentCategory": "Course|Enrollment|Payment|Technical|Other",
  "responseTimeMs": 1200,
  "satisfactionRating": 5,  // 1-5, nullable
  "isResolved": true,       // nullable
  "userSentiment": "Positive|Neutral|Negative",
  "sessionId": "session-456"
}
```

### ChatMetrics
```json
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
  "periodStart": "2026-01-01T00:00:00Z",
  "periodEnd": "2026-01-31T23:59:59Z",
  "totalUsers": 120,
  "returnUsers": 72,
  "userRetentionRate": 0.6
}
```

### UserTestResult
```json
{
  "id": 1,
  "testerId": "tester-123",
  "testDate": "2026-01-03T10:30:00Z",
  "testScenario": "Course Inquiry",
  "expectedOutcome": "string",
  "actualOutcome": "string",
  "testPassed": true,
  "feedback": "string",
  "rating": 5,
  "improvementAreas": ["array", "of", "strings"]
}
```

---

## Rate Limiting & Throttling
Currently: No rate limiting (implement in production)

Recommended:
- 100 requests/minute per user
- 10,000 requests/minute per server

---

## Authentication
Currently: No authentication (add in production)

Recommended implementation:
- JWT tokens
- API keys
- OAuth 2.0

---

## Pagination
Supported on:
- `GET /api/analytics/conversations` - Use `limit` and `offset`

Example:
```bash
# Get first 20
?limit=20&offset=0

# Get next 20
?limit=20&offset=20
```

---

## Date Filtering
Supported on metrics endpoints:
- Format: YYYY-MM-DD
- All dates in UTC
- If not provided: defaults to last 30 days

Example:
```bash
?startDate=2026-01-01&endDate=2026-01-31
```

---

## Testing with curl

### macOS/Linux
```bash
curl -X POST http://localhost:5000/Chat/GetResponse \
  -H "Content-Type: application/json" \
  -d '{"message":"Hello"}'
```

### Windows PowerShell
```powershell
$body = @{ message = "Hello" } | ConvertTo-Json
Invoke-WebRequest -Uri "http://localhost:5000/Chat/GetResponse" `
  -Method Post -ContentType "application/json" -Body $body
```

---

## Testing with Postman

1. Create new Request
2. Set method to POST/GET
3. Set URL to endpoint
4. Set Headers:
   - Content-Type: application/json
5. Set Body (for POST):
   - Select "raw"
   - Paste JSON
6. Send request

---

**Last Updated:** January 3, 2026
