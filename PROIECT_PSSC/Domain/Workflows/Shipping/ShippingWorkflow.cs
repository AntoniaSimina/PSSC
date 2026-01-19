
using domain.commands;
using domain.models;
using repositories;
using domain.operations;
using domain.workflowEvents;

namespace domain.workflows;


public class ShippingWorkflow
{
    public ShippingWorkflow(IAwbsRepository awbsRepository)
    {
        _awbsRepository = awbsRepository;
    }

    public async Task<IAWBEvent> ExecuteAsync(GenerateAWBCommand command)
    {
        IShipping shipping = new GenerateOperation().CreateAWB(command.pendingAWB);
        if (shipping is GeneratedAWB generatedAWB)
        {
            await _awbsRepository.AddAwbAsync(generatedAWB);
        }

        return shipping.ToEvent();
    }
    private readonly IAwbsRepository _awbsRepository;
}