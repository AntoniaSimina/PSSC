using repositories;
using DTO.contexts;
namespace DTO.repositories;

public class AwbsRepository : IAwbsRepository
{
    public AwbsRepository(StoreContext storeContext)
    {
        _storeContext = storeContext;
    }

    public async Task AddAwbAsync(domain.models.GeneratedAWB awb)
    {
        _storeContext.AWBs!.Add(
            new DTO.models.AWB
            {
                OrderId = awb.OrderId,
                AwbValue = awb.AwbValue,
                ShippingProvider = "DHL",
                GeneratedDate = awb.IssuedDate
            }
        );
        await _storeContext.SaveChangesAsync();
    }

    private readonly StoreContext _storeContext;
}