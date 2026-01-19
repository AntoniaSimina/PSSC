using domain.models;
namespace repositories;

public interface IReceiptsRepository
{
    Task AddReceiptAsync(ProcessedReceipt receipt);
}