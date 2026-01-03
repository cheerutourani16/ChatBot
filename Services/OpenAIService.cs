using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using LearningChatbot.Models;

namespace LearningChatbot.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly ChatClient _chatClient;
        private readonly ILogger<OpenAIService> _logger;

        public OpenAIService(IOptions<AzureOpenAISettings> options, ILogger<OpenAIService> logger)
        {
            var settings = options.Value;
            var client = new AzureOpenAIClient(new Uri(settings.Endpoint!), new AzureKeyCredential(settings.ApiKey!));
            _chatClient = client.GetChatClient(settings.DeploymentName!);
            _logger = logger;
        }

        public async Task<string> GetChatResponseAsync(string userMessage, string systemPrompt)
        {
            try
            {
                var messages = new List<ChatMessage>
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage(userMessage)
                };

                _logger.LogInformation("Sending request to OpenAI: {UserMessage}", userMessage);

                var response = await _chatClient.CompleteChatAsync(messages);

                var botResponse = response.Value.Content[0].Text.Trim();

                _logger.LogInformation("Received response from OpenAI: {BotResponse}", botResponse);

                return botResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenAI API");
                return "I'm sorry, I'm having trouble responding right now. Please try again later.";
            }
        }
    }
}