using Api_Maquinaria.DTOs;
using Api_Maquinaria.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace Api_Maquinaria.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly IChatService _service;
    public ChatController(IChatService service) { _service = service; }

    [HttpPost("enviar")]
    public async Task<IActionResult> Enviar(EnviarMensajeDto request)
    {
        try { 
            return Ok(await _service.EnviarAsync(request)); 
        }
        catch (ArgumentException ex) {
            return BadRequest(ex.Message);
        }
        catch (HttpRequestException) { 
            return StatusCode(502, "Error de IA"); 
        }
    }

    [HttpGet("historial/{id}")]
    public async Task<IActionResult> Historial(Guid id)
    {
        return Ok(await _service.ObtenerHistorialAsync(id));
    }

}
