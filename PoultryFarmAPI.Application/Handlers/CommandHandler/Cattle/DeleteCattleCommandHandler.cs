using MediatR;
using PoultryFarmAPI.Application.Commands.Cattle;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Cattle;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Cattle
{
    /// <summary>
    /// Handler class that processes the Delete Operation on Cattles
    /// </summary>
    public class DeleteCattleCommandHandler : IRequestHandler<DeleteCattleCommand, ResponseDto>
    {
        /// <summary>
        /// Injects CattleService used for communication with cattle database
        /// Invoking the Service for usage
        /// </summary>
        private readonly ICattleService _cattleService;

        public DeleteCattleCommandHandler(ICattleService cattleService) 
        {
            // Assigning the service to a private field for a secured operation purpose
            _cattleService = cattleService;
        }

        /// <summary>
        /// The method that carry-out the delete operation, by calling on the service responsible
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(DeleteCattleCommand request, CancellationToken cancellationToken)
        {
            // Passing the payload to the function responsibile for deletion in cattleservice
            return await _cattleService.DeleteCattleAsync(request.CattleId);
        }
    }
}
