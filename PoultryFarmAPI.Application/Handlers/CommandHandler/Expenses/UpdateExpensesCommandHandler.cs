using MediatR;
using PoultryFarmAPI.Application.Commands.Expenses;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Expenses
{
    public class UpdateExpensesCommandHandler : IRequestHandler<UpdateExpensesCommand, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        public UpdateExpensesCommandHandler(IExpensesService expensesService)
        {
            _expensesService = expensesService;
        }

        public async Task<ResponseDto> Handle(UpdateExpensesCommand request, CancellationToken cancellationToken)
        {
            return await _expensesService.UpdateExpensesAsync(request.ExpensesId, request.Expenses);
        }
    }
}
