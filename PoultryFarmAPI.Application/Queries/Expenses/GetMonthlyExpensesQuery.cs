using MediatR;
using PoultryFarmAPI.Application.Dtos;

namespace PoultryFarmAPI.Application.Queries.Expenses
{
    public class GetMonthlyExpensesQuery : IRequest<ResponseDto>
    {
    }
}
