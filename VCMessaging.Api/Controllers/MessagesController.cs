using Microsoft.AspNetCore.Mvc;
using VCMessaging.Application.Models;
using VCMessaging.Application.Services;

namespace VCMessaging.Api.Controllers;

[ApiController]
[Route("api/sms")]
public class MessagesController(MessageService messageService) : ControllerBase
{
    [HttpPost("send")]
    public async Task<ActionResult<MessageDTO>> Send(SendingMessageDTO request, CancellationToken cancellationToken)
    {
        var message = await messageService.SendAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = message.Id }, message);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MessageDTO>> GetById(int id, CancellationToken cancellationToken)
    {
        return await messageService.GetByIdAsync(id, cancellationToken);
    }
}