using Microsoft.AspNetCore.Mvc;
using VCMessaging.Application.Models;
using VCMessaging.Application.Services;

namespace VCMessaging.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController(CustomerService customerService) : ControllerBase
{
    [HttpGet("{creditNumber}")]
    [ProducesResponseType<CustomerResponseDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponseDTO>> GetByCreditNumber(string creditNumber, 
                                                                           CancellationToken cancellationToken)
    {
        return Ok(await customerService.GetByCreditNumberAsync(creditNumber, cancellationToken));
    }
}