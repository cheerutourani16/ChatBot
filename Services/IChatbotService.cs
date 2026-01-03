using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    public interface IChatbotService
    {
        Task<ChatResponse> GetResponseAsync(ChatRequest request);
    }
}