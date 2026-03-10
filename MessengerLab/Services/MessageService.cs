using MLAPI.Models;
using MLAPI.Storage;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MLAPI.Services
{
    public class MessageService
    {
        private readonly MessengerDbContext _context;

        public MessageService(MessengerDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(string name)
        {
            var user = new User { Name = name };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Message> SendMessageAsync(Guid senderId, Guid conversationId, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Message cannot be empty");

            var userExists = await _context.Users.AnyAsync(u => u.Id == senderId);
            if (!userExists) throw new Exception("User does not exist");

            var message = new Message
            {
                SenderId = senderId,
                ConversationId = conversationId,
                Text = text
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<List<Message>> GetHistoryAsync(Guid conversationId)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}