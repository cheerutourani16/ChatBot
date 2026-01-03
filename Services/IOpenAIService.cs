using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    public interface IOpenAIService
    {
        Task<string> GetChatResponseAsync(string userMessage, string systemPrompt);
    }
}