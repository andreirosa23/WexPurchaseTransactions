using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Wex.PurchaseTransactions.Application.Dtos;
using Wex.PurchaseTransactions.Application.Interfaces;

namespace Wex.PurchaseTransactions.Api.Controllers;

[ApiController]
[Route("api/purchase-transactions")]
public sealed class PurchaseTransactionsController
    (IPurchaseTransactionService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PurchaseTransactionDto>> Create(
        [FromBody] CreatePurchaseTransactionRequest request,
        CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpGet("{id:guid}/converted")]
    public async Task<ActionResult<ConvertedPurchaseTransactionDto>> GetConverted(
        [FromRoute] Guid id,
        [FromQuery][Required] string currency,
        CancellationToken cancellationToken)
        => Ok(await service.GetConvertedAsync(id, currency, cancellationToken));
}
