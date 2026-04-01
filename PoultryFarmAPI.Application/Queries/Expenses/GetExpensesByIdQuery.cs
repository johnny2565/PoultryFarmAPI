using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Expenses
{
    public class GetExpensesByIdQuery : IRequest<ResponseDto>
    {
        public int ExpensesId { get; set; }
    }
}
