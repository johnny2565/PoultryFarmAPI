using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Cattle;
using PoultryFarmAPI.Application.Services.Cattle;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Cattle
{
    /// <summary>
    /// Class responsible for processing the request for fetching a cattle record
    /// </summary>
    public class GetCattleByIdQueryHandler : IRequestHandler<GetCattleByIdQuery, ResponseDto>
    {
        /// <summary>
        /// Injects CattleService, used for communicating with the database
        /// </summary>
        private readonly ICattleService _cattleService;
        public GetCattleByIdQueryHandler(ICattleService cattleService) 
        {
            // Assigning the catservice to a private field
            _cattleService = cattleService;
        }
        /// <summary>
        ///  Method responsible for processing the fetch request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetCattleByIdQuery request, CancellationToken cancellationToken)
        {
            // Passing the payload to the main function that handled the fetch operation
            return await _cattleService.GetCattleByIdAsync(request.CattleId);
        }
    }
}
