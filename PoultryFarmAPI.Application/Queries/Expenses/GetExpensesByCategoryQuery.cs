using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Expenses
{
    public class GetExpensesByCategoryQuery : IRequest<ResponseDto>
    {
        public string expensesCategory { get; set; }
    }
}
