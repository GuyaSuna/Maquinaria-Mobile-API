using Api_Maquinaria.DTOs;
using Api_Maquinaria.Interfaces;
using Api_Maquinaria.Models;

namespace Api_Maquinaria.Service
{
    public class ChatService : IChatService
    {

        private readonly IChatRepository _repository;
        private readonly OpenRouterService _openRouter;
        public ChatService(IChatRepository repository, OpenRouterService openRouter)
        {
            _repository = repository;
            _openRouter = openRouter;
        }

        public async Task<MensajeDto> EnviarAsync(EnviarMensajeDto request)
        {
            if(request.ConversacionId == Guid.Empty) throw new ArgumentException("El ID de la conversación es inválido.");

            var historial = await _repository.GetByConversacionAsync(request.ConversacionId);
            var mensajes = new List<MensajeDto>
            {
                new MensajeDto {Rol = "system", Contenido = "Eres un programador experto."}
            };

            foreach (var m in historial.TakeLast(10)){ 
                mensajes.Add(new MensajeDto { Rol = m.Rol, Contenido = m.Contenido });
            }

            mensajes.Add(new MensajeDto { Rol = "user", Contenido = request.Mensaje });
               
            var respuesta = await _openRouter.PreguntarAsync(mensajes);

            await _repository.AddPairAsync(
            new ChatMessage
            {
                ConversacionId = request.ConversacionId,
                Rol = "user",
                Contenido = request.Mensaje
            },
            new ChatMessage
            {
                ConversacionId = request.ConversacionId,
                Rol = "assistant",
                Contenido = respuesta
            });
            return new MensajeDto { Rol = "assistant", Contenido = respuesta };
        }



        public async Task<List<MensajeDto>> ObtenerHistorialAsync(Guid id)
        {
            var historial = await _repository.GetByConversacionAsync(id);
            return historial.Select(m => new MensajeDto{ Rol = m.Rol, Contenido = m.Contenido }).ToList();
        }

    }
}
