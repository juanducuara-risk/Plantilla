using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Application.Registro.Commands.RegistrarContraparte;
using RiskConsulting.Application.Registro.Dtos;

namespace RiskConsulting.API.Controllers.v1;

[ApiController]
[Route("api/v1/registro")]
[AllowAnonymous]
public class RegistroController : ControllerBase
{
    private readonly ISender _sender;

    public RegistroController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<RegistroResultDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarContraparteCommand command,
        CancellationToken ct)
    {
        var result = await _sender.Send(command, ct);
        return CreatedAtAction(nameof(Registrar), ApiResponse.Ok(result));
    }
}
