using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.MilkSales;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.MilkSales
{
    /// <summary>
    ///  Handles the query that is responsible for retrieving record, with the identifier provided
    /// </summary>
    public class GetMilkSalesByIdQueryHandler : IRequestHandler<GetMilkSalesByIdQuery, ResponseDto>
    {
        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initializes the new instance of <see cref="GetMilkSalesByIdQueryHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">The service responsible for milksale related business logic</param>
        /// 
        public GetMilkSalesByIdQueryHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles an incoming query and getting the records
        /// </summary>
        /// <param name="request">The request containing the milksale data.</param>
        /// <param name="cancellationToken">Token used to cancel request.</param>
        /// <returns>The response containing the result of the operation.</returns>
        public async Task<ResponseDto> Handle(GetMilkSalesByIdQuery request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.GetMilkSalesByIdAsync(request.Id);
        }
    }
}
