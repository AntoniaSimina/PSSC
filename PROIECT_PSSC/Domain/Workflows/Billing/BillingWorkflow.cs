using domain.commands;
using domain.workflowEvents;
using domain.models;
using domain.operations;
using repositories;
namespace domain.workflows;

public class BillingWorkflow
{
    public BillingWorkflow(IReceiptsRepository receiptsRepository)
    {
        _receiptsRepository = receiptsRepository;
    }

    public async Task<IBillingEvent> ExecuteAsync(GenerateReceiptCommand command)
    {
        IReceipt receipt = new AddTaxesOperation().Transform(command.pendingReceipt);
        receipt = new AddBillingInformationsOperation().Transform(receipt);
        if (receipt is ProcessedReceipt processedReceipt)
        {
            await _receiptsRepository.AddReceiptAsync(processedReceipt);
        }
        return receipt.ToEvent();
    }

    private readonly IReceiptsRepository _receiptsRepository;
}