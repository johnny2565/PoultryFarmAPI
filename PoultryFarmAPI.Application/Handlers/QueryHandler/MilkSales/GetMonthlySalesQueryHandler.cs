using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkSales;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkSales
{
    /// <summary>
    /// Handles the query that retrieves the records of monthly sales 
    /// </summary>
    public class GetMonthlySalesQueryHandler : IRequestHandler<GetMonthlySalesQuery, ResponseDto>
    {

        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initializes the new instance of the <see cref="GetMonthlySalesQueryHandler"/> class. 
        /// </summary>
        /// <param name="milkSalesServices">
        /// This is the service that is responsible for handling, the milksales related business logic 
        /// </param>
        public GetMonthlySalesQueryHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles the incoming query for retrieving record.
        /// </summary>
        /// <param name="request">This contains the payload</param>
        /// <param name="cancellationToken">The token that is used for cancel request</param>
        /// <returns>This returns the result of the operation</returns>
        public async Task<ResponseDto> Handle(GetMonthlySalesQuery request, CancellationToken cancellationToken)
        {
           return await _milkSalesServices.GetMilkSalesMonthlyRevenueRecordsAsync();
        }
    }
}
