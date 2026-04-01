

using MediatR;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Queries.Expenses;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.QueryHandler.Expenses
{
    /// <summary>
    /// 
    /// </summary>
    public class GetAllExpensesQueryHandler : IRequestHandler<GetAllExpensesQuery, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        public GetAllExpensesQueryHandler(IExpensesService expensesService) 
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(GetAllExpensesQuery request, CancellationToken cancellationToken)
        {
            return await _expensesService.GetExpensesAsync();
        }
    }
}
