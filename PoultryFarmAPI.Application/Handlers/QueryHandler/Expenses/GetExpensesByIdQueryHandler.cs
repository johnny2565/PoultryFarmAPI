using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Expenses;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Expenses
{
    /// <summary>
    /// 
    /// </summary>
    public class GetExpensesByIdQueryHandler : IRequestHandler<GetExpensesByIdQuery, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        public GetExpensesByIdQueryHandler(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(GetExpensesByIdQuery request, CancellationToken cancellationToken)
        {
            return await _expensesService.GetExpensesByIdAsync(request.ExpensesId);
        }
    }
}
