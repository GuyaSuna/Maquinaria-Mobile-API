using Api_Maquinaria.Models;

namespace Api_Maquinaria.Interfaces
{
    public interface IChatRepository
    {
        Task<List<ChatMessage>> GetByConversacionAsync(Guid conversacionId);

        Task AddPairAsync(ChatMessage user , ChatMessage assistant);
    }
}
