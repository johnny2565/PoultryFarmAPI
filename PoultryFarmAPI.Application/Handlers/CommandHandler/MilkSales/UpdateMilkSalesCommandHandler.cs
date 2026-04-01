using MediatR;
using PoultryFarmAPI.Application.Commands.MilkSales;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Application.Services.MilkSales;

namespace PoultryFarmAPI.Application.Handlers.CommandHandler.MilkSales
{
    /// <summary>
    /// Handles the command responsible for updating the milksales
    /// </summary>
    public class UpdateMilkSalesCommandHandler : IRequestHandler<UpdateMilkSalesCommand, ResponseDto>
    {
        private readonly IMilkSales _milkSalesServices;

        /// <summary>
        /// Initialize the new instance of the <see cref="UpdateMilkSalesCommandHandler"/> class.
        /// </summary>
        /// <param name="milkSalesServices">Service responsible for handdling milksales-related business</param>
        public UpdateMilkSalesCommandHandler(IMilkSales milkSalesServices) 
        {
            _milkSalesServices = milkSalesServices;
        }

        /// <summary>
        /// Handles incoming data and updates the a milksale record
        /// </summary>
        /// <param name="request">request containing milksales data.</param>
        /// <param name="cancellationToken">Token request to cancel request.</param>
        /// <returns></returns>
        public async Task<ResponseDto> Handle(UpdateMilkSalesCommand request, CancellationToken cancellationToken)
        {
            return await _milkSalesServices.UpdateMilkSalesRecordAsync(request.Id, request.MilkSales);
        }
    }
}
