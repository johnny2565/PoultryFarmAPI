using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Commands.Expenses
{
    /// <summary>
    /// Command used to insert data into the system.
    /// Command represent mutable operations and do modify data.
    /// </summary>
    public class AddExpensesCommand : IRequest<ResponseDto>
    {
        /// <summary>
        /// Records of the expenses to be written to database.
        /// </summary>
        public Application.Dtos.ExpensesDto Expenses { get; set; }
    }
}
