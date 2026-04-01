using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Expenses
{
    /// <summary>
    /// Command used for Deleting the expenses stored in the database
    /// </summary>
    public class DeleteExpensesCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// Identifier to be used for deleting the record, stored in the database
        /// </summary>
        public int ExpensesId { get; set; }
    }
}
