using Application.Invoices;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceAppService _svc;
    public InvoicesController(IInvoiceAppService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] CreateInvoiceDto dto, CancellationToken ct)
    {
        var inv = await _svc.CreateDraftAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = inv.Id }, inv);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Invoice>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        // (en demo, lo dejamos simple)
        return Ok("Consulta inv por id: para mantenerlo corto, omito repo de lectura aquí.");
    }

    [HttpPost("{id:guid}/calculate-taxes")]
    public async Task<ActionResult<Invoice>> Calculate([FromRoute] Guid id, CancellationToken ct)
    {
        var inv = await _svc.CalculateTaxesAsync(id, ct);
        return Ok(inv);
    }

    [HttpPost("{id:guid}/post")]
    public async Task<ActionResult<object>> Post([FromRoute] Guid id, CancellationToken ct)
    {
        var (invoice, journalId) = await _svc.PostAsync(id, ct);
        return Ok(new { invoiceId = invoice.Id, journalId });
    }
}
