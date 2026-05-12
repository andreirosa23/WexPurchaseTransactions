using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Interfaces;

namespace Wex.PurchaseTransactions.Api.Controllers;

[ApiController]
[Route("api/purchase-transactions")]
public sealed class PurchaseTransactionsController
    (IPurchaseTransactionService purchaseTransactionService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PurchaseTransactionDto>> Create(
        [FromBody] CreatePurchaseTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await purchaseTransactionService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PurchaseTransactionDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
        => Ok(await purchaseTransactionService.GetByIdAsync(id, cancellationToken));

    [HttpGet("{id:guid}/converted")]
    public async Task<ActionResult<ConvertedPurchaseTransactionDto>> GetConverted(
        [FromRoute] Guid id,
        [FromQuery][Required] string currency,
        CancellationToken cancellationToken)
        => Ok(await purchaseTransactionService.GetConvertedAsync(id, currency, cancellationToken));
}
