using Api_Maquinaria.DTOs;
using Api_Maquinaria.Models;

namespace Api_Maquinaria.Interfaces
{
    public interface IChatService
    {
        Task<MensajeDto> EnviarAsync(EnviarMensajeDto request);

        Task<List<MensajeDto>> ObtenerHistorialAsync(Guid id);
    }
}