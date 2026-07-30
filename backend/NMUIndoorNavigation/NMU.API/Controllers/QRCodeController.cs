using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QRCodeController : ControllerBase
{
    private readonly IQRCodeService _service;

    public QRCodeController(IQRCodeService service)
    {
        _service = service;
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> Scan(string code)
    {
        var qr = await _service.ScanAsync(code);

        if (qr == null)
            return NotFound("QR Code not found.");

        return Ok(new
        {
            qr.Code,
            qr.NavigationNodeId
        });
    }
}
