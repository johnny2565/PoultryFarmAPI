
using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.MilkSales
{
    /// <summary>
    /// Query class responsible for retrieving the milksales record by Id
    /// </summary>
    public class GetMilkSalesByIdQuery : IRequest<ResponseDto>
    {
        /// <summary>
        /// Identifier of the record to be retrieved
        /// </summary>
        public int Id { get; set; }
    }
}
