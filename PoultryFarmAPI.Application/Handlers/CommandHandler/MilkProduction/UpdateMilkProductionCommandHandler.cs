using MediatR;
using PoultryFarmAPI.Application.Commands.MilkProduction;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkProduction
{
    /// <summary>
    /// The Class Handler that is used for processing Updating the milkproduction database
    /// IMilkProductionService is injected for handling service layer communications
    /// </summary>
    public class UpdateMilkProductionCommandHandler : IRequestHandler<UpdateMilkProductionCommand, ResponseDto>
    {
        // Inejecting the milkproductionservice 
        private readonly IMilkProductionService _milkProductionService;

        // Defining a constructor and passing the required services needed to be injected
        public UpdateMilkProductionCommandHandler(IMilkProductionService milkProductionService) 
        {
            // Assigning the service to a private field
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        /// The method that handles the update operation
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(UpdateMilkProductionCommand request, CancellationToken cancellationToken)
        {
            // passing the payload required for Updating the records
            return await _milkProductionService.UpdateMilkProductionAsync(request.Id,request.MilkProduction);
        }
    }
}
