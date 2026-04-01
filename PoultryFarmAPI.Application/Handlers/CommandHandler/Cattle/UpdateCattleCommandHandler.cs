using MediatR;
using PoultryFarmAPI.Application.Commands.Cattle;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Cattle;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Cattle
{
    /// <summary>
    /// Handler for processing update operations on cattles  
    /// </summary>
    public class UpdateCattleCommandHandler : IRequestHandler<UpdateCattleCommand, ResponseDto>
    {
        /// <summary>
        /// Injects CattleService and Invokes it in the constructor
        /// </summary>
        private readonly ICattleService _cattleService;
        public UpdateCattleCommandHandler(ICattleService cattleService) 
        {
            // Assigining to a private field, to used for operation
            _cattleService = cattleService;
        }

        /// <summary>
        /// Method tha is responsible for calling on the actual service for updating processing 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(UpdateCattleCommand request, CancellationToken cancellationToken)
        {
            // passing the payload to the methods for operations
            return await _cattleService.UpdateCattleAsync(request.CattleId, request.Cattle);
        }
    }
}
