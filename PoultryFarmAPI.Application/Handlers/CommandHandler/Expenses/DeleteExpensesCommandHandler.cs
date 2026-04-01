using MediatR;
using PoultryFarmAPI.Application.Commands.Expenses;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Expenses
{
    public class DeleteExpensesCommandHandler : IRequestHandler<DeleteExpensesCommand, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        public DeleteExpensesCommandHandler(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(DeleteExpensesCommand request, CancellationToken cancellationToken)
        {
            return await _expensesService.DeleteExpensesAsync(request.ExpensesId);
        }
    }
}
