using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkSales
{
    /// <summary>
    /// Command used for adding new records to database
    /// </summary>
    public class AddMilkSalesCommand : IRequest<ResponseDto>
    {
        public MilkSaleDto MilkSale { get; set; }
    }
}
