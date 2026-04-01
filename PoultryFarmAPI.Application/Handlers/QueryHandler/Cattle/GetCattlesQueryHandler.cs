using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Cattle;
using PoultryFarmAPI.Application.Services.Cattle;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Cattle
{
    /// <summary>
    /// Class handler that processes the collective fetch operation
    /// Injects the Cattle Service that is used for communicating with Cattle-Db
    /// </summary>
    public class GetCattlesQueryHandler : IRequestHandler<GetCattlesQuery, ResponseDto>
    {
        // Injecting the CattleService
        private readonly ICattleService _cattleService;
        public GetCattlesQueryHandler(ICattleService cattleService) 
        {
            // Assigning cattle-service to the private field
            _cattleService = cattleService;
        }

        /// <summary>
        /// Method that handles the fecth operation
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetCattlesQuery request, CancellationToken cancellationToken)
        {
            // Calling the actual method in cattle-service, that fetch the records 
            return await _cattleService.GetCattlesAsync();
        }
    }
}
