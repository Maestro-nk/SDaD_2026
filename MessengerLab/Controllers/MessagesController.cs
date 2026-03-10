using MLAPI.Models;
using MLAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace MLAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly MessageService _messageService;

        public MessagesController(MessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto request)
        {
            var user = await _messageService.CreateUserAsync(request.Name);
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto request)
        {
            try
            {
                var msg = await _messageService.SendMessageAsync(request.SenderId, request.ConversationId, request.Text);
                return Ok(msg);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{conversationId}/history")]
        public async Task<IActionResult> GetHistory(Guid conversationId)
        {
            var history = await _messageService.GetHistoryAsync(conversationId);
            return Ok(history);
        }
    }

    public class CreateUserDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class SendMessageDto
    {
        public Guid SenderId { get; set; }
        public Guid ConversationId { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}