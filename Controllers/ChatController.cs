using Microsoft.AspNetCore.Mvc;
using LearningChatbot.Models;
using LearningChatbot.Services;

namespace LearningChatbot.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatbotService _chatbotService;

        public ChatController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetResponse([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Message))
            {
                return BadRequest("Message is required.");
            }

            var response = await _chatbotService.GetResponseAsync(request);
            return Json(response);
        }
    }
}