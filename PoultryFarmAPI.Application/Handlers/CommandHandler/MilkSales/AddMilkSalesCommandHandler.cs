using MediatR;
using PoultryFarmAPI.Application.Commands.MilkSales;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkSales
{
    /// <summary>
    /// Handles the command responsible for creating a new MilkSales record
    /// </summary>
    public class AddMilkSalesCommandHandler : IRequestHandler<AddMilkSalesCommand, ResponseDto>
    {

        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initialize a new instance of the <see cref="AddMilkSalesCommandHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">
        /// Service responsible for handling milksales-related business logic
        /// </param>
        /// 
        public AddMilkSalesCommandHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles the incoming command and creates a new milksales record.
        /// </summary>
        /// <param name="request">The request conataining milksales data.</param>
        /// <param name="cancellationToken">Token used to cancel request.</param>
        /// <returns>A response containing the result of the operation.</returns>

        public async Task<ResponseDto> Handle(AddMilkSalesCommand request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.AddNewMilkSalesRecordAsync(request.MilkSale);
        }
    }
}
