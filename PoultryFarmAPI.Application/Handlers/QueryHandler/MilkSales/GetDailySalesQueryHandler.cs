using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkSales;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkSales
{
    /// <summary>
    /// Handles the Query that is responsible for retriving daily sales records 
    /// </summary>
    public class GetDailySalesQueryHandler : IRequestHandler<GetDailySalesQuery, ResponseDto>
    {
        private readonly IMilkSales _milkSalesServices;
        /// <summary>
        /// Initialize a new instance of the <see cref="GetDailySalesQueryHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">The service responsible for handling milksales-related business logic</param>
        public GetDailySalesQueryHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles the query that fetches the records for daily sales
        /// </summary>
        /// <param name="request">The request containing the payload for processing</param>
        /// <param name="cancellationToken">Token used to cancel request</param>
        /// <returns>A response containing the result of the operation.</returns>
        public async Task<ResponseDto> Handle(GetDailySalesQuery request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.GetMilkSalesDailyRevenueRecordsAsync();
        }
    }
}
