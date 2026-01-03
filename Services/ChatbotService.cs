using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly IOpenAIService _openAIService;
        private readonly ILogger<ChatbotService> _logger;

        // Static knowledge base
        private readonly List<string> _courses = new()
        {
            "Introduction to AI",
            "Web Development with ASP.NET",
            "Data Science Fundamentals",
            "Machine Learning Basics"
        };

        private readonly string _enrollmentSteps = "1. Choose a course. 2. Create an account. 3. Enroll and pay. 4. Access materials.";

        private readonly string _pricing = "Courses start from $99. Premium plans available.";

        private readonly List<string> _technicalIssues = new()
        {
            "Login issues: Reset password or contact support.",
            "Video playback: Check internet or try different browser.",
            "Access problems: Ensure enrollment is complete."
        };

        private const string SystemPrompt = "You are a helpful chatbot for an online learning platform. Answer questions related to courses, enrollment, payments, and technical issues only. If the question is unrelated, politely redirect the user back to these topics. If the question is unclear, ask for clarification.";

        public ChatbotService(IOpenAIService openAIService, ILogger<ChatbotService> logger)
        {
            _openAIService = openAIService;
            _logger = logger;
        }

        public async Task<ChatResponse> GetResponseAsync(ChatRequest request)
        {
            var message = request.Message?.ToLower() ?? "";

            _logger.LogInformation("Processing message: {Message}", message);

            // Detect intent - check for specific topics with higher priority
            if (message.Contains("technical") || message.Contains("issue") || message.Contains("problem") || message.Contains("login") || message.Contains("video") || message.Contains("access"))
            {
                // Use OpenAI for specific questions about issues
                var response = await _openAIService.GetChatResponseAsync(request.Message!, SystemPrompt);
                return new ChatResponse { Response = response };
            }
            
            // Check for enrollment + payment combined
            if ((message.Contains("enroll") || message.Contains("enrollment")) && (message.Contains("pay") || message.Contains("payment")))
            {
                return new ChatResponse { Response = "Enrollment and Payment Process:\n\n" + HandleEnrollment() + "\n\n" + HandlePayment() };
            }
            
            // Check for enrollment
            if (message.Contains("enroll") || message.Contains("enrollment") || message.Contains("start enrolling") || message.Contains("starting"))
            {
                return new ChatResponse { Response = HandleEnrollment() };
            }
            
            // Check for payment
            if (message.Contains("pay") || message.Contains("payment") || message.Contains("invoice") || message.Contains("price") || message.Contains("cost"))
            {
                return new ChatResponse { Response = HandlePayment() };
            }
            
            // Check for course-related questions
            if (ContainsCourseKeyword(message))
            {
                return new ChatResponse { Response = HandleCourseInfo(message) };
            }
            
            // Fallback to OpenAI for other queries
            var fallbackResponse = await _openAIService.GetChatResponseAsync(request.Message!, SystemPrompt);
            return new ChatResponse { Response = fallbackResponse };
        }

        private bool ContainsCourseKeyword(string message)
        {
            var courseKeywords = new[] { "course", "courses", "learning", "introduction", "development", "fundamentals", "basics", "ai", "asp.net", "data science", "machine learning" };
            return courseKeywords.Any(keyword => message.Contains(keyword));
        }

        private string HandleCourseInfo(string message)
        {
            // Check for specific course mentions
            if (message.Contains("introduction") || message.Contains("ai"))
            {
                return "Introduction to AI is available. This course covers foundational AI concepts. For enrollment details, visit our course catalog or ask about enrollment steps.";
            }
            else if (message.Contains("asp.net") || message.Contains("web development"))
            {
                return "Web Development with ASP.NET is available. This course teaches modern web development. For enrollment details, visit our course catalog or ask about enrollment steps.";
            }
            else if (message.Contains("data science"))
            {
                return "Data Science Fundamentals is available. This course covers essential data science skills. For enrollment details, visit our course catalog or ask about enrollment steps.";
            }
            else if (message.Contains("machine learning") || message.Contains("basics"))
            {
                return "Machine Learning Basics is available. This course introduces machine learning concepts and practices. For enrollment details, visit our course catalog or ask about enrollment steps.";
            }
            else
            {
                return $"Available courses: {string.Join(", ", _courses)}. For more details, visit our course catalog or ask about a specific course.";
            }
        }

        private string HandleCourseInfo()
        {
            return $"Available courses: {string.Join(", ", _courses)}. For more details, visit our course catalog.";
        }

        private string HandleEnrollment()
        {
            return $"Enrollment steps: {_enrollmentSteps}";
        }

        private string HandlePayment()
        {
            return $"Pricing: {_pricing}. For invoices, check your account dashboard.";
        }

        private string HandleTechnicalIssues()
        {
            return $"Common technical issues: {string.Join(" ", _technicalIssues)}. For help, contact support.";
        }
    }
}