using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    /// <summary>
    /// Handler used for the the operation of retrieving the queried milk-production record
    /// Interaction with service layer, was made possible, through the injection of IMilkProductionService, vai dependency injection
    /// </summary>
    public class GetMilkProductionByIdQueryHandler : IRequestHandler<GetMilkProductionByIdQuery, ResponseDto>
    {
        // Injecting dependency for operation purposes 
        private readonly IMilkProductionService _milkProductionService;

        // Defining the constructor with its required parameters
        public GetMilkProductionByIdQueryHandler(IMilkProductionService milkProductionService)
        {
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        ///  The method that processes the request for fetching a single record 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetMilkProductionByIdQuery request, CancellationToken cancellationToken)
        {
            // Passing the payloads that are needed to the appropriate method, for processing
            return await _milkProductionService.GetMilkProductionByIdAsync(request.Id);
        }
    }
}
