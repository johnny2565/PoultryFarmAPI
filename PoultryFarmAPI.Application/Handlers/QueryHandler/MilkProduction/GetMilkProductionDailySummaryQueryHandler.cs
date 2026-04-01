using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    /// <summary>
    /// Handles execution for GetMilkProductionDailySummaryQuery
    /// Responsible for retrieving milk production records based on days
    /// </summary>
    public class GetMilkProductionDailySummaryQueryHandler : IRequestHandler<GetMilkProductionDailySummaryQuery, ResponseDto>
    {
        private readonly IMilkProductionService _milkProductionService;

        /// <summary>
        /// Constructor used for dependency injection of the milkproductionservice.
        /// </summary>
        /// <param name="milkProductionService">
        /// Service responsible for handling milk production related bussiness logic
        /// </param>
        public GetMilkProductionDailySummaryQueryHandler(IMilkProductionService milkProductionService)
        {
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        /// Handles the query request and retrieves milkproduction records based for the specified day
        /// </summary>
        /// <param name="request">
        /// The query object containing day used to filter record
        /// </param>
        /// <param name="cancellationToken">
        /// Token used to cancel the request if required
        /// </param>
        /// <see cref="ResponseDto"/> Contains the filtered milk production record
        /// <returns></returns> 
        public async Task<ResponseDto> Handle(GetMilkProductionDailySummaryQuery request, CancellationToken cancellationToken)
        {
            return await _milkProductionService.GetMilkProductionDailySummaryAsync();
        }
    }
}
