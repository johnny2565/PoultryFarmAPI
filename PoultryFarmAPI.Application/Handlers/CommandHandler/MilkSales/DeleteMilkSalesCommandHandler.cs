using MediatR;
using PoultryFarmAPI.Application.Commands.MilkSales;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkSales
{
    /// <summary>
    /// Handles the command responsible for updating the milksales record
    /// </summary>
    public class DeleteMilkSalesCommandHandler : IRequestHandler<DeleteMilkSalesCommand, ResponseDto>
    {
        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initialize the new instance of the <see cref="DeleteMilkSalesCommandHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">
        /// Service responsible for handling milksales-related business logic
        /// </param>
        public DeleteMilkSalesCommandHandler(IMilkSales milkSalesServices)
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles incoming data and deletes a milksale record
        /// </summary>
        /// <param name="request"> The request containing milksales data.</param>
        /// <param name="cancellationToken">Token used to cancel request</param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(DeleteMilkSalesCommand request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.DeleteMilkSalesRecordAsync(request.Id);
        }
    }
}
