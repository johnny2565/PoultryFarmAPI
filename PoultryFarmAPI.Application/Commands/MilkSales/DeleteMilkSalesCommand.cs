using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.MilkSales
{
    /// <summary>
    /// Command used for deleting the records from database
    /// </summary>
    public class DeleteMilkSalesCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// The identifier used to remove record
        /// </summary>
        public int Id { get; set; }
    }
}
