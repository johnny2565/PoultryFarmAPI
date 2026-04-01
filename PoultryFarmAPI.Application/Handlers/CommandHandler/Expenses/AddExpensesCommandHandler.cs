using MediatR;
using PoultryFarmAPI.Application.Commands.Expenses;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.Expenses;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.Expenses
{
    /// <summary>
    /// Handles execution of Add Expenses Records.
    /// Responsible for adding new expenses records. 
    /// </summary>
    public class AddExpensesCommandHandler : IRequestHandler<AddExpensesCommand, ResponseDto>
    {
        private readonly IExpensesService _expensesService;
        /// <summary>
        /// Constructor used for dependency injection of the expenses service.
        /// <param name="expensesService">
        /// servie responsible for handling expenses related bussiness logic
        /// </param>
        /// </summary>
        public AddExpensesCommandHandler(IExpensesService expensesService) 
        {
            _expensesService = expensesService;
        }

        /// <summary>
        /// Handles the command request and creates new production record for expenses
        /// </summary>
        /// <param name="request">
        /// The query object containing data of the new records to be written to database
        /// </param>
        /// <param name="cancellationToken">
        /// Token used to cancel the request if required 
        /// </param>
        /// <returns>
        /// A <see cref="ResponseDto"/> containing the execution response
        /// </returns>
        public async Task<ResponseDto> Handle(AddExpensesCommand request, CancellationToken cancellationToken)
        {
            return await _expensesService.AddNewExpensesRecordAsync(request.Expenses);
        }
    }
}
