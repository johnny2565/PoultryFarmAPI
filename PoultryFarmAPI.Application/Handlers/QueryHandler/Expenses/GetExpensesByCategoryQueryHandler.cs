using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Expenses;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Expenses
{
    public class GetExpensesByCategoryQueryHandler : IRequestHandler<GetExpensesByCategoryQuery, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        public GetExpensesByCategoryQueryHandler(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(GetExpensesByCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _expensesService.GetExpensesByCategoryAsync(request.expensesCategory);
        }
    }
}
