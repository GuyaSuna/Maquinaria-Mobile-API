using Api_Maquinaria.Interfaces;
using Api_Maquinaria.Models;
using Api_Maquinaria.Data;
using Microsoft.EntityFrameworkCore;

namespace Api_Maquinaria.Repository
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task AddPairAsync(ChatMessage user, ChatMessage assistant)
        {
            _context.ChatMessages.AddRange(user, assistant);
            await _context.SaveChangesAsync();
        }
        
        public async Task<List<ChatMessage>> GetByConversacionAsync(Guid conversacionId)
        {
            return await _context.ChatMessages.Where(m => m.ConversacionId == conversacionId)
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }
    }
}
