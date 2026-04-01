using MediatR;
using PoultryFarmAPI.Application.Commands.MilkProduction;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkProduction
{
    /// <summary>
    /// Handler that is used to process the addition of milkproduction records.
    /// Uses the MilKProductionService for handling operations that are directed to this service
    /// </summary>
    public class AddMilkProductionCommandHandler : IRequestHandler<AddMilkProductionCommand, ResponseDto>
    {
        /// <summary>
        /// Injecting MilKProductionService to be used for handling operations, against the database
        /// Invoking this in a constructor
        /// </summary>
        private readonly IMilkProductionService _milkProductionService;
        public AddMilkProductionCommandHandler(IMilkProductionService milkProductionService) 
        {
            // Assigning injected service to a private field
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        /// Method used for handling the Add operation
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(AddMilkProductionCommand request, CancellationToken cancellationToken)
        {
            // passing the payload, needed for creating a new milkproduction record to the appropriate record
            return await _milkProductionService.AddNewMilkProductAsync(request.MilkProduction);
        }
    }
}
