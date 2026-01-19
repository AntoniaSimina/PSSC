using repositories;
using DTO.contexts;
namespace DTO.repositories;

public class ReceiptsRepository : IReceiptsRepository
{
    public ReceiptsRepository(StoreContext storeContext)
    {
        _storeContext = storeContext;
    }

    public async Task AddReceiptAsync(domain.models.ProcessedReceipt receipt)
    {
        _storeContext.Receipts!.Add(
            new DTO.models.Receipt
            {
                OrderId = receipt.OrderId,
                IssuedDate = receipt.IssuedDate,
                Total = receipt.TotalPrice,
            }
        );
        await _storeContext.SaveChangesAsync();
    }

    private readonly StoreContext _storeContext;
}