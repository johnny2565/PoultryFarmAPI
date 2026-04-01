using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkSales;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkSales
{
    /// <summary>
    /// Handles the query that is responsible for fetching milksales
    /// </summary>
    public class GetMilkSalesQueryHandler : IRequestHandler<GetMilkSalesQuery, ResponseDto>
    {
        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initializes the new instance of the <see cref="GetMilkSalesQueryHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">The service is responsible for handing milksales-related business logic</param>
        public GetMilkSalesQueryHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        ///  Handles the incoming query record.
        /// </summary>
        /// <param name="request">The request that is containing the payload.</param>
        /// <param name="cancellationToken">The token used to cancel request.</param>
        /// <returns>This contains the results of the request of the operation.</returns>
        public async Task<ResponseDto> Handle(GetMilkSalesQuery request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.GetAllMilkSalesAsync();
        }
    }
}
