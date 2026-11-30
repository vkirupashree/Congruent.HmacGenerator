
using Congruent.HmacGenerator.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Congruent.HmacGenerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HmacGeneratorController : ControllerBase
{
    private readonly HmacGeneratorService _generatorService;
    private readonly RequestPayloadValidator _payloadValidator;

    public HmacGeneratorController(
        HmacGeneratorService generatorService,
        RequestPayloadValidator payloadValidator)
    {
        _generatorService = generatorService;
        _payloadValidator = payloadValidator;
    }

    [HttpPost("generate")]
    public IActionResult Generate(
        [FromBody] HmacGeneratorRequest request)
    {
        try
        {
            if (!string.Equals(
                request.Method,
                "POST",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only POST requests are supported.");
            }

            var allowedPaths = new[]
            {
                "/api/v1/Company/CompanySync",
                "/api/v1/Contact/SaveContact"
            };

            if (!allowedPaths.Contains(
                request.Path,
                StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest("This API path is not approved.");
            }
            var bodyBytes = Convert.FromBase64String(request.BodyBase64);

            var body = Encoding.UTF8.GetString(bodyBytes);

            _payloadValidator.Validate(request.Path, body);

            var result = _generatorService.Generate(
                request.ClientId,
                request.Method,
                request.Path,
                bodyBytes);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public sealed class HmacGeneratorRequest
{
    public string ClientId { get; set; } = string.Empty;
    public string Method { get; set; } = "POST";
    public string Path { get; set; } = string.Empty;
    public string BodyBase64 { get; set; } = string.Empty;
}
