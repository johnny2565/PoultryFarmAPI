
using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Expenses
{
    /// <summary>
    /// Command used for updating data, stored in the database
    /// 
    /// </summary>
    public class UpdateExpensesCommand : IRequest<ResponseDto>
    {

        /// <summary>
        /// Identifier of the record to be updated
        /// Updated records that is to be written to database
        /// </summary>
        public int ExpensesId { get; set; }
        public ExpensesDto Expenses { get; set; }
    }
}
