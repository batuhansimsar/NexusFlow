using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusFlow.Application.Features.Messages.Commands;
using NexusFlow.Application.Features.Messages.Queries;

namespace NexusFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MessagesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetMessages([FromQuery] GetMessagesQuery query)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        query.CurrentUserId = userId;
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromForm] SendMessageCommand command, IFormFile? file)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        command.SenderId = userId;

        if (file != null)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            command.FileData = memoryStream.ToArray();
            command.FileName = file.FileName;
            command.MimeType = file.ContentType;
        }

        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
