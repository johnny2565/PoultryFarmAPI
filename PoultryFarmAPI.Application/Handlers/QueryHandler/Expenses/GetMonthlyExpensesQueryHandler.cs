using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Expenses;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Expenses
{
    public class GetMonthlyExpensesQueryHandler : IRequestHandler<GetMonthlyExpensesQuery, ResponseDto>
    {
        private readonly IExpensesService _expensesService;

        public GetMonthlyExpensesQueryHandler(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(GetMonthlyExpensesQuery request, CancellationToken cancellationToken)
        {
            return await _expensesService.GetExpensesByMonthAsync();
        }
    }
}
