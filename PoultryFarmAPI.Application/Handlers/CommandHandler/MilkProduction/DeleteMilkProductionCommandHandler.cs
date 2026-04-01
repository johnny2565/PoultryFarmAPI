using MediatR;
using PoultryFarmAPI.Application.Commands.MilkProduction;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkProduction
{
    /// <summary>
    /// The class that is responsible for handling the DeleteMilkProduction operation
    /// Injected IMilkProductionService for efficient handling of operations
    /// </summary>
    public class DeleteMilkProductionCommandHandler : IRequestHandler<DeleteMilkProductionCommand, ResponseDto>
    {
        // Injecting IMilkProductionService 
        private readonly IMilkProductionService _milkProductionService;

        // Initializing a constructor
        public DeleteMilkProductionCommandHandler(IMilkProductionService milkProductionService) 
        {
            // Assigning the service to a private field
            _milkProductionService = milkProductionService;
        }

        // method that handles the execution of the delete-operation 
        public async Task<ResponseDto> Handle(DeleteMilkProductionCommand request, CancellationToken cancellationToken)
        {
            // Passing the payloads to the corresponding MilkProductionService
            return await _milkProductionService.DeleteMilkProductionAsync(request.Id);
        }
    }
}
