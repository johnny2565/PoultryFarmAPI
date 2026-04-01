using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkSales
{
    /// <summary>
    /// Command used for updating milksales records
    /// </summary>
    public class UpdateMilkSalesCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// Identifier for targeting the records to be updated
        /// New updated records to be written to database
        /// </summary>
        public int Id { get; set; }
        public MilkSaleDto MilkSales { get; set; }
    }
}
