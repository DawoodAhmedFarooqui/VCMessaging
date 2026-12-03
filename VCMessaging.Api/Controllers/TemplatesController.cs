using Microsoft.AspNetCore.Mvc;
using VCMessaging.Application.Models;
using VCMessaging.Application.Services;

namespace VCMessaging.Api.Controllers;

[ApiController]
[Route("api/templates")]
public class TemplatesController(TemplateService templateService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<TemplateResponseDTO>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TemplateResponseDTO>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await templateService.GetAsync(cancellationToken));
    }
}