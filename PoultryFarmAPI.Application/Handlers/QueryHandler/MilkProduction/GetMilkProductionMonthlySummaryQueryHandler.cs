using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProduction;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkProduction
{
    /// <summary>
    /// Handles execution of GetMilkProductionMonthlySummary
    /// Responsible for retrieving milk production records based on months
    /// </summary>
    public class GetMilkProductionMonthlySummaryQueryHandler : IRequestHandler<GetMilkProductionMonthlySummaryQuery, ResponseDto>
    {
        private readonly IMilkProductionService _milkProductionService;

        /// <summary>
        /// Constructor used for dependency injection of the milk production service.
        /// </summary>
        /// <param name="milkProductionService">
        /// Service responsible for handling milk production related bussiness logic.
        /// </param>
        public GetMilkProductionMonthlySummaryQueryHandler(IMilkProductionService milkProductionService)
        {
            _milkProductionService = milkProductionService;
        }

        /// <summary>
        /// Handles the query request and retrieves milk production records for the specified date.
        /// </summary>
        /// 
        /// <param name="request">
        /// The query object containing the date used to filter records
        /// </param>
        /// 
        /// <param name="cancellationToken">
        /// Token used to cancel the request if required.
        /// </param>
        /// A <see cref="ResponseDto"/> containing the filtered milk production record
        /// <returns></returns>
        public async Task<ResponseDto> Handle(GetMilkProductionMonthlySummaryQuery request, CancellationToken cancellationToken)
        {
            return await _milkProductionService.GetMilkProdutionMonthlySummaryAsync();
        }
    }
}
