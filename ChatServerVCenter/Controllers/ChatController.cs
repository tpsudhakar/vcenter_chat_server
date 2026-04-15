using Microsoft.AspNetCore.Mvc;
using ChatServerVCenter.DTOs;
using System.Reflection.Metadata.Ecma335;
using ChatServerVCenter.Agensts;
using ChatServerVCenter.Services;

namespace ChatServerVCenter.Controllers
{
    [ApiController]
    [Route("api/")]
    public class ChatController : ControllerBase
    {
        private readonly ILogger<ChatController> _logger;
        private readonly ChatService _chatService;

        public ChatController(ILogger<ChatController> logger, ChatService chatService)
        {
            _logger = logger;
            _chatService = chatService;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            _chatService.StartAsync(request.Message);

            return Ok();
        }
    }
}
